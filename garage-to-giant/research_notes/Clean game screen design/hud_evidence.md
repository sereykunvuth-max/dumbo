# HUD clutter and clean game screens: evidence versus opinion

Strength labels used on every finding:

- **[Study]** controlled or qualitative research, read in full text or on the author's own page
- **[Study, abstract]** only the abstract or summary was readable, so sample sizes and effect sizes are unknown
- **[Guideline]** platform or accessibility guideline
- **[Expert]** opinion or advice from a named professional or a UX research firm
- **[Weak]** blog, forum, mod page or journalist

Most studies used shooters. Where that matters, it is said.

## What do studies say about HUD amount, minimal or diegetic HUDs, immersion, performance, novices versus experts?

### Takeaway
No study found shows that "less HUD" is better in general. What matters is whether the information is relevant to the task and precise enough; players accept overlays that tell them what they need. Removing the HUD has shown a benefit for expert players only, in a shooter. No controlled study of a cosy or management game was found.

### Cited Findings
- **[Study]** Four experiments (Peacocke et al., 2018, *Entertainment Computing* 26, 41-58) compared HUDs with in-world displays in a custom first-person shooter. "No one display type" was best for everything: in-world displays won for ammunition, HUDs won for health, and a HUD icon *plus* the in-world object won for the current weapon. — [Peacocke et al. 2018](https://www.yorku.ca/mack/ec2018.pdf)
- **[Study]** Health experiment (24 participants, 5,760 trials): players had to escape once health fell to 20% or lower. Best was a plain number (76% success); bars were worst (46-47%). Number-on-HUD beat every other display except in-world icons. Yet players *preferred* the bar. — [Peacocke et al. 2018](https://www.yorku.ca/mack/ec2018.pdf)
- **[Study]** In the same experiment, where the health HUD sat (top, bottom, left) mattered less than how it was drawn. Results clustered by form (number, icons, bar), not by position. — [Peacocke et al. 2018](https://www.yorku.ca/mack/ec2018.pdf)
- **[Study]** The authors say their results "do not support existing recommendations to use alternative displays whenever possible". Their method: first identify the information most important to success, then the best form, then the best place. Stated limitation: each display was tested alone, not as part of a full screen. — [Peacocke et al. 2018](https://www.yorku.ca/mack/ec2018.pdf)
- **[Study]** Ammunition experiment (20 regular gamers): a number placed on the gun, close to where players look, led to 0.68 wasted shots versus just over 1 for HUD versions. 70% preferred it. The authors credit reduced glancing. — [MacKenzie et al., GEM 2015](https://www.yorku.ca/mack/ieee_gem2015.html)
- **[Study, abstract]** Removing non-diegetic elements, including the HUD, from a commercial first-person shooter raised cognitive involvement and sense of control for *expert* players. The authors tell designers to consider player expertise. — [Iacovides et al., CHI PLAY 2015](https://eprints.whiterose.ac.uk/id/eprint/130581/)
- **[Study, abstract]** Four experiments with commercial action games (Caroux et al., 2023). Changing *what* the HUD said affected performance and experience, but only when it was relevant to the main task, and most for experienced players. Changing size or colour, or less relevant information, had no significant effect. — [Caroux et al. 2023](https://econpapers.repec.org/RePEc:taf:tbitxx:v:42:y:2023:i:10:p:1466-1486)
- **[Study, abstract]** An eye-tracking and interview study of shooters and real-time strategy games (Caroux and Isbister, 2016) reports that HUD *composition* and *spatial organisation* influenced experience most. Read only through a search summary of the abstract; the paper itself could not be opened. — [Caroux & Isbister 2016](https://hal.archives-ouvertes.fr/hal-01455547/file/Caroux&Isbister-IJHCS-InPress-PrePrint.pdf)
- **[Study]** Qualitative work (22 player studies plus a focus group of five) covering Diablo II, The Sims 2, Crysis and Command & Conquer 3. Most players accepted either overlays or integrated interfaces as long as the necessary information came at the right moment. The author concludes designers need not fear that overlays break immersion, but novices need clear information. **This is the closest match to a management game, because it includes The Sims 2 and a strategy game.** — [Jørgensen 2011](https://www.gamedeveloper.com/design/the-user-interface-continuum-a-study-of-player-preference)
- **[Study, second-hand]** Peacocke's literature review reports: no significant immersion difference between two games with in-world displays and two with HUDs (Babu); vague in-world health feedback in Battlefield 3 disrupted players (Fragoso); players liked the look of in-world displays but preferred clear communication, and were annoyed by *excessive* HUD information (Llanos and Jørgensen). — [Peacocke et al. 2018, related work](https://www.yorku.ca/mack/ec2018.pdf)
- **[Study, second-hand]** The same review cites advice that people take in about five items at a glance, so icon rows suit small counts. Bars and numbers are commonly paired: the bar for a glance, the number for detail. — [Peacocke et al. 2018, section 3](https://www.yorku.ca/mack/ec2018.pdf)

### Inferences
- Judge each element by "does this change what the player does in the next minute?", not by a target number of elements. This follows from Caroux 2023 and Peacocke 2018.
- If an exact value drives a decision (money, days left), show a number. A bar alone is fine for a feeling such as focus, with the number or a clear low state when precision matters.
- Expect players to say they like a sleek bar even where a number works better. Test by what they do, not only by what they say.
- **Carry-over:** ammunition results depend on fast glancing under threat and transfer weakly. "Precise beats vague" and "players accept overlays" transfer better. Immersion gains for shooter experts should not justify hiding a new player's money.
- Showing something both in the world and on the HUD can be useful, not wasteful, when it is important (the weapon-icon result). For low-value information, let the world carry it alone.

### Gaps
- No experiment was found on HUD amount in management, farming or cosy games.
- Iacovides 2015 and both Caroux papers were not readable in full, so no sample sizes or statistics are given for them.
- Search results also surfaced a virtual-reality shooter study (Marre et al.) said to find in-world interfaces helped *novices*, and a 10-person role-playing study said to find more immersion without a HUD. Neither was opened. If right, the first conflicts with Iacovides on who benefits. Do not rely on either.
- A 2023 paper on HUDs and immersion in Fortnite is only a proposed protocol with no results ([Malaspina et al.](https://arxiv.org/pdf/2310.16431.pdf)).

## How do professionals decide what is permanent, contextual or menu-only?

### Takeaway
The shared principle is progressive disclosure: show what the current task needs, reveal the rest by situation or on request. Shipped games support it, but exact timings are rarely published. The only figure found, about 5 seconds, comes from a mod page.

### Cited Findings
- **[Expert]** Nielsen Norman Group, applying its heuristics to games: "only display information that is relevant to the task at hand", because extra content competes with what matters. Red Dead Redemption 2 shows horse controls only near a horse; Mario Kart 8 Deluxe keeps race position and map in the corners. — [NN/g](https://www.nngroup.com/articles/usability-heuristics-applied-video-games/)
- **[Expert]** The same article stresses status feedback: Breath of the Wild's hearts stay in the top-left and update almost immediately, which helps players decide whether to avoid a fight. — [NN/g](https://www.nngroup.com/articles/usability-heuristics-applied-video-games/)
- **[Expert]** For on-demand: David Candland, UI design lead at Bungie, praises Half-Life 2 because "the concise on-demand chunks of data made the cognitive load very light". — [Game Developer](https://gamedeveloper.com/audio/6-examples-of-ui-design-that-every-game-developer-should-study)
- **[Expert]** For permanent: Oliver Janoschek, senior UI artist at Massive, says of an Overwatch element that "its permanent presence makes it so much easier to react", and values putting information where the player already looks. This is a fast shooter. — [Game Developer](https://gamedeveloper.com/audio/6-examples-of-ui-design-that-every-game-developer-should-study)
- **[Weak, describes a shipped game]** Horizon Forbidden West's default "Dynamic" HUD has three layers. Always: selected gadget, compass, subtitles. By situation: health, full d-pad menu and ammunition once a fight starts. On request: a touchpad swipe shows everything, including quest and level, then it disappears "after a few seconds". — [Gamepressure guide](https://www.gamepressure.com/horizon-forbidden-west/hud/z6f628)
- **[Weak]** The Long Dark keeps only its health zone, with five status indicators, permanent. Location names, wind, inventory messages and new afflictions are contextual. — [Featured blog, Game Developer](https://gamedeveloper.com/design/long-dark-survival-game-hud-ui)
- **[Weak, search snippet only]** A Palworld mod listing says the game's contextual widgets fade after about 5 seconds, and offers 3 seconds, 10 seconds or always on. The page could not be opened. — [CurseForge](https://www.curseforge.com/palworld/lua-code-mods/faster-or-slower-hud-fadeout)
- **[Expert]** The remake of the pixel-art game Windy Meadow hides most quick-menu buttons until the player hovers over the settings button. — [Game Developer deep dive](https://gamedeveloper.com/design/deep-dive-windy-meadow)
- **[Expert]** The developer of a small strategy simulation spent much of playtesting finding which information was missing *and* which was not helpful. Playtesters suggested the daily report and graphs. — [Balance This Game postmortem](https://joshaaronmiller.itch.io/balance-this-game/devlog/309732/postmortem-balance-this-game)

### Inferences
A usable sorting test, built from the findings above. The numbers are starting points to playtest, **not** published standards.

| Question | Where it goes |
|---|---|
| Does it affect most decisions, and is it not visible in the world? | Permanent |
| Does it matter only in one place or activity? | Appears with that activity (for example focus while coding) |
| Does it matter only when it changes? | Appears on change, then fades |
| Does it matter only when it is bad? | Appears at a threshold and **stays** until solved |
| Is it for planning or review? | Phone, computer or evening screen |

- Suggested first timings: fade in quickly (about 0.15-0.25 s); hold about 4-5 s after the last change; fade out more slowly (about 0.5 s). Restart the hold if the value changes again, so it does not flicker. Only the 5 s hold has any support, and it is weak.
- Never fade while the state is still bad, while the pointer is on the element, or while the game is paused.
- Keep a fading element's place reserved. Nothing else should jump when it comes or goes.
- Give one key that shows everything. It makes hiding safe.
- A management game can move more to a review moment (evening screen) than an action game can, since few decisions need split-second reactions.

### Gaps
- No designer-published fade timings were found.
- Specific claims about Breath of the Wild's Pro HUD, Ghost of Tsushima or God of War's HUD-on-demand were not verified and are left out.
- The Dead Space GDC 2013 interface talk exists ([summary](https://gamedeveloper.com/design/video-designing-i-dead-space-i-s-immersive-user-interface)) but was not watched; the summary gives no testing data.

## What makes a HUD look professional: placement, hierarchy, margins, grouping, consistency, colour, contrast?

### Takeaway
Few sizes, few colours, tight grouping by meaning, one margin used everywhere, and a solid or outlined backing behind text. Contrast has firm numbers from guidelines; the "few colours and sizes" limits are expert rules made for websites, not tested on games.

### Cited Findings
- **[Expert]** At most 3 type sizes, at most 2 large elements, about 2 primary and 2 secondary colours, and at most 3 contrast variations in complex designs. Written for general interfaces. — [NN/g visual hierarchy](https://www.nngroup.com/articles/visual-hierarchy-ux-definition/)
- **[Expert]** Group first with empty space. Use borders or backgrounds only when space is not enough, and sparingly. — [NN/g visual hierarchy](https://www.nngroup.com/articles/visual-hierarchy-ux-definition/)
- **[Expert]** Squint test: blur a screenshot (5-10 pixel radius in their example) and check that what still stands out is what should. — [NN/g visual hierarchy](https://www.nngroup.com/articles/visual-hierarchy-ux-definition/)
- **[Expert]** Nearness can overpower similarity of colour or shape in showing what belongs together, and unrelated things grouped together may be overlooked. (Read in search summary.) — [NN/g proximity](https://www.nngroup.com/articles/gestalt-proximity/)
- **[Guideline]** Contrast, Xbox guideline 102: 4.5:1 for normal text and important visual elements, 3:1 for large ones, 3:1 for text on inactive elements, 7:1 for all UI in a high-contrast mode. "Large" on PC means 36 px or more at 1080p, on console 52 px. — [XAG 102](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/102)
- **[Guideline]** Over a non-solid background, measure against the *lowest-contrast* part of the background. — [XAG 102](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/102)
- **[Guideline]** Fixes for busy backgrounds: a solid or adjustable-opacity panel behind text, or borders. A white outline protects a symbol on dark scenes and a black one on light scenes; For Honor uses both. — [XAG 102](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/102)
- **[Guideline]** Do not rely on colour alone. — [XAG 102](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/102); same rule at Basic level in [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/full-list/)
- **[Guideline]** Keep all important text and UI inside the title-safe area, the inner 90% of the screen (at 4K: 3456 x 1944 of 3840 x 2160). At 1080p the page gives 96 px left and right and 40 px top and bottom, though its own figures do not quite add up. This is for televisions that cut off edges. — [Xbox screen areas](https://docs.xbox.com/build/core-features/graphics/overviews/screen-areas)
- **[Guideline]** Avoid putting essential *temporary* information outside the player's eye-line (Intermediate). — [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/full-list/)
- **[Weak]** Corner use: a critique of The Long Dark calls the top-left corner "wasted on location names", which are also on the map, while serious injuries lack a lasting icon. — [Featured blog, Game Developer](https://gamedeveloper.com/design/long-dark-survival-game-hud-ui)
- **[Expert]** Windy Meadow's developer criticises the original's "terrible, 'decorated' brown boxes", with choices placed away from the text and notifications off in a corner. The remake uses a minimal dialogue box with text close to it. — [Game Developer deep dive](https://gamedeveloper.com/design/deep-dive-windy-meadow)

### Inferences
- A checklist for a 480 x 270 screen (design proposals, not standards):
  - One outer margin for every edge element. 8 px is 32 real pixels at x4. A television-safe version needs about 24 px at the sides and 14 px top and bottom (5% per side).
  - All spacing in steps of 4 px. Inside a group 2-4 px; between groups 8 px or more.
  - At most three or four resting groups, each tied to a corner, and the middle free.
  - Two text sizes on the play screen. One bright accent for "act now"; everything else neutral.
  - One panel style: same corner shape, edge, opacity and padding everywhere.
  - Same information, same place, same icon, always.
- Neon edges on every panel cancel each other out. If all panels glow, none stands out. Save the bright edge for the active or urgent one.
- See-through dark glass over a bright daytime street is the main contrast risk. Test it over the lightest thing it can cover, or make it more opaque there.
- Since health-HUD position mattered little in Peacocke 2018, exact corner choice is less important than keeping it consistent.

### Gaps
- No study was found that measured what makes a game HUD look "professional", or tested a maximum number of HUD elements or colours in games.

## Text and icon sizes, and how they apply to pixel art at 480 x 270

### Takeaway
Measured top of "h" to bottom of "g", text should be at least 18 px on PC and 26 px on console at 1080p; another common floor is 28 px. A 9-pixel-tall pixel font enlarged four times is 36 px, so it passes all three at 1080p. Smaller window sizes and tiny secondary fonts are the risk.

### Cited Findings
- **[Guideline]** Xbox guideline 101 minimum default body height (ascender + x-height + descender): **PC/VR 18 px at 1080p, 36 px at 4K; console 26 px at 1080p, 52 px at 4K**. Checked on both the archived and the current page. — [XAG 101 current](https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-101-text-display); [XAG 101 archive](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/101)
- **[Guideline]** Handheld and streaming scale with screen density: 18 px at 100 DPI, 36 at 200, 72 at 400. — [XAG 101](https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-101-text-display)
- **[Guideline]** Players should be able to enlarge text to 200% of the *minimum* without losing content. The 200% is of the minimum, not of the game's own size. — [XAG 101](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/101)
- **[Guideline]** Text inside icons and button prompts must meet the same minimum, and icons should scale with text. — [XAG 101](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/101)
- **[Guideline]** Blocks of more than two lines: at most 80 characters per line, line spacing at least 1.5, left-aligned, sentence case. One- or two-word labels may be capitals. Offer a plain font if the main one is stylised. — [XAG 101](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/101)
- **[Guideline]** Game Accessibility Guidelines: 28 px minimum at 1080p, taken from Amazon's TV guidance, "as a minimum rather than a target". — [GAG font size](https://gameaccessibilityguidelines.com/use-an-easily-readable-default-font-size/). **Conflict:** higher than Xbox's 26 px (console) and 18 px (PC), because it assumes a television across the room.
- **[Expert]** The Windy Meadow remake uses a more readable pixel font and lets players switch to a regular font. — [Game Developer deep dive](https://gamedeveloper.com/design/deep-dive-windy-meadow)

### Inferences
Arithmetic from the guidelines (art pixels x enlargement = real pixels). The game's own font was checked in `Pixels.cs`: capitals are 7 px, "h" to "g" is 9 px, line height is 11 px.

| Window or screen | Enlargement | 5 px text | 7 px text | 9 px text (current font) |
|---|---|---|---|---|
| 960 x 540 window | x2 | 10 | 14 | 18 |
| 1440 x 810 window | x3 | 15 | 21 | 27 |
| 1920 x 1080 | x4 | 20 | 28 | 36 |
| 2560 x 1440 | x5 | 25 | 35 | 45 |
| 3840 x 2160 | x8 | 40 | 56 | 72 |

- At full-screen 1080p the current font is twice the PC minimum, already equal to the 200% target. It just reaches "large text" on PC, so the strict contrast floor is 3:1. Aim for 4.5:1 anyway, since thin one-pixel strokes and smaller windows make text harder to read.
- Do not add a smaller font to save space. A 5 px font passes the PC number only narrowly at x4, fails the console one, and has too few pixels for distinct letters. Cut words instead.
- Line spacing for longer text is 11/9 = about 1.2, below the recommended 1.5. Use 13-14 px line height for paragraphs (dialogue, reports). Short labels are fine.
- 80 characters is not a risk at 480 px wide with this font (about 5 px per letter), except in full-width text.
- Because everything grows in whole steps, a smooth "HUD scale" slider does not suit this picture. A text-size choice of x1 or x2 art pixels, or a larger second font, keeps pixels even. It needs layouts with room to grow.
- Icons: 8 x 8 art pixels is 32 real pixels at x4, 16 x 16 is 64. Prefer 12-16 px for anything that must be recognised, with a label the first times. This is judgement; the guidelines give no minimum for icons without text.

### Gaps
- No official guidance on pixel-art fonts or 480 x 270 specifically was found.
- The guidelines define sizes per full screen; for smaller windows the table simply applies the 1080p PC figure.

## What goes wrong when a HUD is too minimal, and which options are recommended?

### Takeaway
The documented failures are vague signals, important states that fade while still active, and text too small to read. The remedy is thresholds that keep bad states visible, plus simple options, with "always show" as important as "hide".

### Cited Findings
- **[Study]** Vague health signals failed: Peacocke et al. say blood splatter as a health display "should be avoided, as it hampers players much more than aesthetic considerations can justify". Shooter setting. — [Peacocke et al. 2018](https://www.yorku.ca/mack/ec2018.pdf)
- **[Study, second-hand]** Battlefield 3 players found the lack of meaningful feedback disruptive because the displays were vague (Fragoso). — [Peacocke et al. 2018, related work](https://www.yorku.ca/mack/ec2018.pdf)
- **[Weak]** In The Long Dark, affliction messages vanish regardless of severity, so a serious injury can go unnoticed. The critic wants severe ones to stay as icons while active. — [Featured blog, Game Developer](https://gamedeveloper.com/design/long-dark-survival-game-hud-ui)
- **[Weak]** Palworld players asked to switch off the auto-hiding interface; one said it is "very annoying" because they forget things. Another wanted the opposite: a button to hide everything for an OLED screen. A few forum posts, not a survey. — [Steam thread, 2024-2025](https://steamcommunity.com/app/1623730/discussions/0/4203615946837500454)
- **[Weak]** God of War (2018) shipped text one reviewer could not read from the sofa. A patch days later added a size slider, which he found still not enough. — [Kotaku](https://kotaku.com/god-of-war-patch-increases-the-text-size-but-its-still-1825451101)
- **[Weak]** A guide advises against turning Horizon Forbidden West's HUD off completely, because location markers and health bars are lost. — [Gamepressure](https://www.gamepressure.com/horizon-forbidden-west/hud/z6f628)
- **[Expert]** The opposite failure: a factory game's developer calls his own interface "too small, confusing and cluttered". New players could not tell what was clickable, and he sees tutorials as only a partial fix. — [Industrial Evolution devlog](https://ministumpy.itch.io/indevo/devlog/1104065/industrial-evolution-ui-nightmare)
- **[Guideline]** Recommended options: interfaces can be resized and rearranged (Intermediate); choice of text colour and contrast (Intermediate); hide background movement (Intermediate); adjustable font size and hide all non-interactive elements (Advanced). — [Game Accessibility Guidelines](https://gameaccessibilityguidelines.com/full-list/)
- **[Guideline]** Let players put a solid background behind on-screen text or adjust its opacity. — [XAG 102](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/102)

### Inferences
- A small useful set of options: HUD **Always show / Automatic / Hidden**; panel background **Glass / Solid**; larger text; reduced background movement. Automatic as default.
- "Hidden" should still let through warnings that cost the player something, or say clearly that it will not.
- During a new player's first days, show more and hide less, then let elements begin to fade once they have been used. This follows from the novice and expert findings but was not tested in any source found.
- Test for "too minimal": pause at random and ask a new player how much money they have, what they should do next, and whether anything is wrong. If they cannot answer within a few seconds from the screen or one key press, something was hidden too far.

### Gaps
- No study was found that counts how often players miss information after HUD elements are hidden or faded.
- No usage data on how many players change HUD options was found.
