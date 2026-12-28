'use strict';

// ---------- Settings (tweak these to change how the game feels) ----------
const W = 480;               // world size; the canvas is scaled to fit the window
const H = 720;
const GROUND = 70;           // height of the grass strip
const GRAVITY = 1500;        // px/s^2
const FLAP = -460;           // upward speed given by one flap, px/s
const MAX_FALL = 620;
const PLAYER_X = 130;
const PLAYER_R = 20;         // collision radius, a bit smaller than the drawing
const POLE_W = 70;
const POLE_SPACING = 270;    // distance between one pair of poles and the next
const START_SPEED = 160;
const MAX_SPEED = 270;
const START_GAP = 205;
const MIN_GAP = 150;
const PEANUT_POINTS = 2;
const STEP = 1 / 120;        // fixed physics step, so speed doesn't depend on the screen

const FONT = '"Trebuchet MS", "Segoe UI", sans-serif';

// ---------- State ----------
const canvas = document.getElementById('game');
const ctx = canvas.getContext('2d');

let state = 'ready';         // ready | playing | paused | over
let player, poles, particles, score, distance, deadFor, newBest;
let best = loadNumber('dumbo-best');
let muted = loadNumber('dumbo-muted') === 1;
let clock = 0;               // drives idle animation

const clouds = Array.from({ length: 6 }, (_, i) => ({
  x: i * 100 + Math.random() * 60,
  y: 50 + Math.random() * 300,
  s: 0.6 + Math.random() * 0.8,
}));

function reset() {
  player = { y: H * 0.42, vy: 0, flap: 0 };
  poles = [];
  particles = [];
  score = 0;
  distance = 0;
  deadFor = 0;
  newBest = false;
}

// localStorage can throw (private mode, some file:// setups); the game works without it.
function loadNumber(key) {
  try { return Number(localStorage.getItem(key)) || 0; } catch { return 0; }
}
function save(key, value) {
  try { localStorage.setItem(key, value); } catch { /* not saved */ }
}

// ---------- Sound ----------
let audio = null;
function beep(from, to, length, type = 'sine', volume = 0.12) {
  if (muted) return;
  try {
    audio = audio || new (window.AudioContext || window.webkitAudioContext)();
    if (audio.state === 'suspended') audio.resume();
    const t = audio.currentTime;
    const osc = audio.createOscillator();
    const gain = audio.createGain();
    osc.type = type;
    osc.frequency.setValueAtTime(from, t);
    osc.frequency.exponentialRampToValueAtTime(to, t + length);
    gain.gain.setValueAtTime(volume, t);
    gain.gain.exponentialRampToValueAtTime(0.001, t + length);
    osc.connect(gain).connect(audio.destination);
    osc.start(t);
    osc.stop(t + length);
  } catch { /* no audio available */ }
}
const sound = {
  flap: () => beep(300, 480, 0.1),
  pass: () => beep(620, 700, 0.09, 'triangle'),
  peanut: () => beep(700, 1300, 0.16, 'triangle'),
  crash: () => beep(260, 60, 0.45, 'sawtooth'),
};

// ---------- Input ----------
function press() {
  if (state === 'paused') { state = 'playing'; return; }
  if (state === 'over') {
    if (deadFor < 0.6) return;   // stops a panic tap from skipping the score
    reset();
    state = 'ready';
    return;
  }
  if (state === 'ready') state = 'playing';
  player.vy = FLAP;
  player.flap = 1;
  sound.flap();
}

function togglePause() {
  if (state === 'playing') state = 'paused';
  else if (state === 'paused') state = 'playing';
}

function toggleMute() {
  muted = !muted;
  save('dumbo-muted', muted ? 1 : 0);
}

window.addEventListener('keydown', (e) => {
  if (['Space', 'ArrowUp', 'KeyW'].includes(e.code)) {
    e.preventDefault();
    if (!e.repeat) press();
  } else if (e.repeat) {
    return;
  } else if (e.code === 'KeyP' || e.code === 'Escape') {
    togglePause();
  } else if (e.code === 'KeyM') {
    toggleMute();
  }
});
window.addEventListener('pointerdown', (e) => {
  e.preventDefault();
  press();
});
function pauseIfPlaying() {
  if (state === 'playing') state = 'paused';
}
window.addEventListener('blur', pauseIfPlaying);
document.addEventListener('visibilitychange', () => {
  if (document.hidden) pauseIfPlaying();
});

// ---------- Game rules ----------
// Difficulty depends on distance flown, so collecting peanuts never makes it harder.
function difficulty() {
  return Math.min(1, distance / (POLE_SPACING * 30));
}
function speed() {
  return START_SPEED + (MAX_SPEED - START_SPEED) * difficulty();
}

function addPoles(x) {
  const gap = START_GAP - (START_GAP - MIN_GAP) * difficulty();
  const margin = 70;
  const lowest = H - GROUND - margin - gap / 2;
  const highest = margin + gap / 2;
  let y = highest + Math.random() * (lowest - highest);
  // Keep consecutive gaps close enough that every one can be reached.
  const last = poles[poles.length - 1];
  if (last) y = Math.max(last.y - 160, Math.min(last.y + 160, y));
  poles.push({
    x, y, gap,
    passed: false,
    peanut: Math.random() < 0.6
      ? { dx: POLE_W / 2 + (Math.random() < 0.5 ? 0 : POLE_SPACING / 2 - POLE_W / 2),
          dy: (Math.random() - 0.5) * (gap - 90) }
      : null,
  });
}

function hitsRect(cx, cy, r, x, y, w, h) {
  const dx = cx - Math.max(x, Math.min(cx, x + w));
  const dy = cy - Math.max(y, Math.min(cy, y + h));
  return dx * dx + dy * dy < r * r;
}

function burst(x, y, color, count) {
  for (let i = 0; i < count; i++) {
    const a = Math.random() * Math.PI * 2;
    const v = 60 + Math.random() * 180;
    particles.push({ x, y, vx: Math.cos(a) * v, vy: Math.sin(a) * v, life: 0.6, color });
  }
}

function crash() {
  state = 'over';
  deadFor = 0;
  player.vy = Math.min(player.vy, -250);
  burst(PLAYER_X, player.y, '#ffffff', 16);
  sound.crash();
  if (score > best) {
    best = score;
    newBest = true;
    save('dumbo-best', best);
  }
}

function fall(dt) {
  player.vy = Math.min(MAX_FALL, player.vy + GRAVITY * dt);
  player.y += player.vy * dt;
}

function update(dt) {
  if (state === 'paused') return;
  clock += dt;
  player.flap = Math.max(0, player.flap - dt * 4);

  for (const p of particles) {
    p.vy += 500 * dt;
    p.x += p.vx * dt;
    p.y += p.vy * dt;
    p.life -= dt;
  }
  particles = particles.filter((p) => p.life > 0);

  if (state !== 'over') {
    for (const c of clouds) {
      c.x -= 18 * c.s * dt;
      if (c.x < -90) { c.x = W + 90; c.y = 50 + Math.random() * 300; }
    }
  }

  if (state === 'ready') {
    player.y = H * 0.42 + Math.sin(clock * 3) * 10;
    return;
  }

  const floor = H - GROUND - PLAYER_R;

  if (state === 'over') {
    deadFor += dt;
    fall(dt);
    if (player.y > floor) { player.y = floor; player.vy = 0; }
    return;
  }

  fall(dt);
  if (player.y < PLAYER_R) { player.y = PLAYER_R; player.vy = 0; }

  const move = speed() * dt;
  distance += move;
  for (const p of poles) p.x -= move;
  if (poles.length && poles[0].x < -POLE_W - POLE_SPACING) poles.shift();
  if (!poles.length) addPoles(W + 60);
  while (poles[poles.length - 1].x < W) addPoles(poles[poles.length - 1].x + POLE_SPACING);

  for (const p of poles) {
    if (!p.passed && p.x + POLE_W < PLAYER_X) {
      p.passed = true;
      score += 1;
      sound.pass();
    }
    if (p.peanut) {
      const px = p.x + p.peanut.dx;
      const py = p.y + p.peanut.dy;
      if (Math.hypot(px - PLAYER_X, py - player.y) < PLAYER_R + 18) {
        p.peanut = null;
        score += PEANUT_POINTS;
        burst(px, py, '#f2c879', 10);
        sound.peanut();
      }
    }
    const top = p.y - p.gap / 2;
    const bottom = p.y + p.gap / 2;
    if (hitsRect(PLAYER_X, player.y, PLAYER_R, p.x, -200, POLE_W, top + 200) ||
        hitsRect(PLAYER_X, player.y, PLAYER_R, p.x, bottom, POLE_W, H - bottom)) {
      crash();
      return;
    }
  }

  if (player.y > floor) {
    player.y = floor;
    crash();
  }
}

// ---------- Drawing ----------
function ellipse(x, y, rx, ry, color, angle = 0) {
  ctx.fillStyle = color;
  ctx.beginPath();
  ctx.ellipse(x, y, rx, ry, angle, 0, Math.PI * 2);
  ctx.fill();
}

function text(str, x, y, size, color = '#ffffff', outline = '#27355e') {
  ctx.font = `bold ${size}px ${FONT}`;
  ctx.textAlign = 'center';
  ctx.textBaseline = 'middle';
  if (outline) {
    ctx.lineJoin = 'round';
    ctx.lineWidth = Math.max(4, size / 6);
    ctx.strokeStyle = outline;
    ctx.strokeText(str, x, y);
  }
  ctx.fillStyle = color;
  ctx.fillText(str, x, y);
}

function drawBackground() {
  const sky = ctx.createLinearGradient(0, 0, 0, H);
  sky.addColorStop(0, '#5db4ea');
  sky.addColorStop(1, '#fbe3c0');
  ctx.fillStyle = sky;
  ctx.fillRect(0, 0, W, H);

  for (const c of clouds) {
    ctx.globalAlpha = 0.8;
    ellipse(c.x, c.y, 42 * c.s, 18 * c.s, '#ffffff');
    ellipse(c.x - 18 * c.s, c.y - 10 * c.s, 20 * c.s, 17 * c.s, '#ffffff');
    ellipse(c.x + 12 * c.s, c.y - 14 * c.s, 24 * c.s, 21 * c.s, '#ffffff');
    ctx.globalAlpha = 1;
  }

  // Hills scroll slower than the poles to give some depth.
  ctx.fillStyle = '#9ccb86';
  ctx.beginPath();
  ctx.moveTo(0, H);
  for (let x = 0; x <= W; x += 8) {
    const wx = x + distance * 0.25;
    ctx.lineTo(x, H - GROUND - 55 - Math.sin(wx / 70) * 22 - Math.sin(wx / 31) * 8);
  }
  ctx.lineTo(W, H);
  ctx.fill();
}

function drawPole(x, y, h, capAtBottom) {
  if (h <= 0) return;
  ctx.save();
  ctx.beginPath();
  ctx.rect(x, y, POLE_W, h);
  ctx.clip();
  ctx.fillStyle = '#fff6e6';
  ctx.fillRect(x, y, POLE_W, h);
  ctx.fillStyle = '#e4504f';
  // Stripes are measured from the gap, so they stay still while the pole moves.
  const from = capAtBottom ? y + h : y;
  const dir = capAtBottom ? -1 : 1;
  for (let d = 0; d < h + 60; d += 56) {
    const sy = from + dir * d;
    ctx.beginPath();
    ctx.moveTo(x, sy);
    ctx.lineTo(x + POLE_W, sy - 26);
    ctx.lineTo(x + POLE_W, sy + 2);
    ctx.lineTo(x, sy + 28);
    ctx.fill();
  }
  ctx.fillStyle = 'rgba(60, 20, 40, 0.13)';
  ctx.fillRect(x + POLE_W * 0.68, y, POLE_W * 0.32, h);
  ctx.restore();

  const capY = capAtBottom ? y + h - 20 : y;
  ctx.fillStyle = '#f4b942';
  ctx.fillRect(x - 4, capY, POLE_W + 8, 20);
  ctx.fillStyle = 'rgba(120, 60, 0, 0.25)';
  ctx.fillRect(x - 4, capY + 14, POLE_W + 8, 6);
}

function drawPeanut(x, y) {
  ctx.save();
  ctx.translate(x, y + Math.sin(clock * 4 + x / 90) * 3);
  ctx.rotate(0.5);
  ellipse(0, -8, 10, 11, '#a86f35');
  ellipse(0, 8, 11, 12, '#a86f35');
  ellipse(0, -8, 8, 9, '#e2ad66');
  ellipse(0, 8, 9, 10, '#e2ad66');
  ctx.fillStyle = '#a86f35';
  for (const [dx, dy] of [[-3, -10], [3, -6], [-4, 7], [3, 5], [0, 12]]) {
    ctx.fillRect(dx - 1, dy - 1, 2, 2);
  }
  ctx.restore();
}

function drawElephant() {
  const tilt = state === 'ready' ? 0 : Math.max(-0.4, Math.min(0.9, player.vy / 700));
  // Ears swing down on a flap, then drift back up.
  const ear = player.flap > 0
    ? Math.sin(player.flap * Math.PI) * 0.9
    : Math.sin(clock * 6) * 0.12;
  const skin = '#8f9bb8';
  const dark = '#7683a3';

  ctx.save();
  ctx.translate(PLAYER_X, player.y);
  ctx.rotate(tilt);

  // Tail
  ctx.strokeStyle = dark;
  ctx.lineWidth = 3;
  ctx.lineCap = 'round';
  ctx.beginPath();
  ctx.moveTo(-26, -2);
  ctx.quadraticCurveTo(-36, -4, -35, 7);
  ctx.stroke();

  // Legs and body
  ellipse(-14, 17, 6, 8, dark);
  ellipse(4, 18, 6, 8, dark);
  ellipse(-6, 3, 24, 18, skin);

  // Trunk
  ctx.strokeStyle = skin;
  ctx.lineWidth = 9;
  ctx.beginPath();
  ctx.moveTo(29, 0);
  ctx.quadraticCurveTo(40, 14, 45, 2);
  ctx.stroke();

  // Head
  ellipse(18, -6, 17, 16, skin);

  // Ear
  ctx.save();
  ctx.translate(9, -10);
  ctx.rotate(-ear);
  ellipse(-13, 0, 19, 16, dark, -0.2);
  ellipse(-13, 1, 13, 10, '#e9a9b8', -0.2);
  ctx.restore();

  // Face
  if (state === 'over') {
    ctx.strokeStyle = '#27304a';
    ctx.lineWidth = 2.5;
    ctx.beginPath();
    ctx.moveTo(20, -13); ctx.lineTo(27, -6);
    ctx.moveTo(27, -13); ctx.lineTo(20, -6);
    ctx.stroke();
  } else {
    ellipse(23, -10, 5, 6, '#ffffff');
    ellipse(24.5, -9, 2.6, 3.4, '#27304a');
  }
  ctx.globalAlpha = 0.7;
  ellipse(20, 1, 4, 2.5, '#e9a9b8');
  ctx.globalAlpha = 1;

  // Party hat
  ctx.fillStyle = '#f4b942';
  ctx.beginPath();
  ctx.moveTo(9, -20);
  ctx.lineTo(27, -20);
  ctx.lineTo(18, -39);
  ctx.fill();
  ellipse(18, -39, 4, 4, '#e4504f');

  ctx.restore();
}

function drawGround() {
  const y = H - GROUND;
  ctx.fillStyle = '#62a854';
  ctx.fillRect(0, y, W, GROUND);
  ctx.fillStyle = '#74bd63';
  const offset = distance % 48;
  for (let x = -offset; x < W + 48; x += 48) ctx.fillRect(x, y, 24, 16);
  ctx.fillStyle = '#4b8a41';
  ctx.fillRect(0, y + 16, W, 4);
}

function drawPanel(y, h) {
  ctx.fillStyle = 'rgba(29, 43, 79, 0.82)';
  ctx.beginPath();
  // Rounded rectangle by hand: roundRect() is missing in some older browsers.
  const x = 60, w = W - 120, r = 18;
  ctx.moveTo(x + r, y);
  ctx.arcTo(x + w, y, x + w, y + h, r);
  ctx.arcTo(x + w, y + h, x, y + h, r);
  ctx.arcTo(x, y + h, x, y, r);
  ctx.arcTo(x, y, x + w, y, r);
  ctx.fill();
}

function drawInterface() {
  if (state === 'ready') {
    text('DUMBO', W / 2, 120, 68, '#ffd166');
    text('The flying elephant', W / 2, 172, 22);
    drawPanel(405, 150);
    text('Space, click or tap to flap', W / 2, 437, 20, '#ffffff', null);
    text(`Peanuts are worth ${PEANUT_POINTS} points`, W / 2, 472, 18, '#f2c879', null);
    text('P pause    M mute', W / 2, 505, 16, '#b9c6e8', null);
    text(`Best: ${best}`, W / 2, 534, 16, '#b9c6e8', null);
  } else if (state === 'over') {
    drawPanel(220, 230);
    text('Game over', W / 2, 262, 36, '#ffd166', null);
    text(String(score), W / 2, 322, 60, '#ffffff', null);
    text(newBest ? 'New best!' : `Best: ${best}`, W / 2, 374, 20,
      newBest ? '#8fe388' : '#b9c6e8', null);
    if (deadFor >= 0.6) text('Press to play again', W / 2, 418, 19, '#ffffff', null);
  } else {
    text(String(score), W / 2, 70, 56);
    if (state === 'paused') {
      drawPanel(270, 130);
      text('Paused', W / 2, 315, 36, '#ffd166', null);
      text('Press to continue', W / 2, 362, 19, '#ffffff', null);
    }
  }
  if (muted) text('Muted', W - 42, 24, 15);
}

function draw() {
  // Match the backing store to the displayed size so it stays sharp when resized.
  const dpr = window.devicePixelRatio || 1;
  const pw = Math.max(1, Math.round(canvas.clientWidth * dpr));
  const ph = Math.max(1, Math.round(canvas.clientHeight * dpr));
  if (canvas.width !== pw || canvas.height !== ph) {
    canvas.width = pw;
    canvas.height = ph;
  }
  ctx.setTransform(pw / W, 0, 0, ph / H, 0, 0);

  drawBackground();
  for (const p of poles) {
    const top = p.y - p.gap / 2;
    const bottom = p.y + p.gap / 2;
    drawPole(p.x, 0, top, true);
    drawPole(p.x, bottom, H - GROUND - bottom, false);
    if (p.peanut) drawPeanut(p.x + p.peanut.dx, p.y + p.peanut.dy);
  }
  drawGround();
  drawElephant();
  for (const p of particles) {
    ctx.globalAlpha = Math.max(0, p.life / 0.6);
    ellipse(p.x, p.y, 4, 4, p.color);
  }
  ctx.globalAlpha = 1;
  drawInterface();
}

// ---------- Main loop ----------
let previous = 0;
let leftover = 0;
function frame(now) {
  // Cap the elapsed time so a stall can't make the game jump ahead.
  leftover += Math.min(0.1, Math.max(0, (now - previous) / 1000));
  previous = now;
  while (leftover >= STEP) {
    update(STEP);
    leftover -= STEP;
  }
  draw();
  requestAnimationFrame(frame);
}

reset();
requestAnimationFrame(frame);
