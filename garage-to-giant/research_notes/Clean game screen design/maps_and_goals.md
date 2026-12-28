# Maps, minimaps, goals and notifications in small 2D open worlds

Evidence labels used below:
- **[read]**: the page or paper itself was opened.
- **[snippet]**: only a search summary of the page was seen (the page refused automated access or was not opened). Treat as weaker.
- **[calc]**: our own arithmetic for a 480x270 picture (129,600 pixels).

## 1. Which games use a minimap and which a full map on demand, and why?

### Takeaway
Stardew Valley, Graveyard Keeper and Hollow Knight, the closest 2D comparisons, put the map on a key. Games that do keep a minimap (Animal Crossing: New Horizons, Terraria, Breath of the Wild) let the player hide it. Developers who limit the map say they want discovery and attention on the world. Some Stardew players do add a minimap by mod, but mostly to find moving people or navigate big farms.

### Comparison

| Game | Default approach | Can it be hidden or changed? | Evidence |
|---|---|---|---|
| Stardew Valley | Full map on M; a minimap comes only from mods | Mods add it | [Steam thread](https://steamcommunity.com/app/413150/discussions/0/1735469327937530961) [read] |
| Graveyard Keeper | Full map on M; N lists known people | Not found | [Keyboard shortcuts](https://www.magicgameworld.com/?p=23308) [snippet] |
| Hollow Knight | No minimap in sources seen; buy simple maps, fill them in, and buy a compass to see yourself | Knowing where you are is something you earn | [Game Informer](https://www.gameinformer.com/2018/10/16/the-making-of-hollow-knight) [read]; [Super Jump](https://www.superjumpmagazine.com/getting-lost-by-design-in-hollow-knight/) [snippet] |
| Animal Crossing: New Horizons | Corner minimap plus a Map app on the in-game phone | On, always off, or off while moving (X in the Map app) | [GameRevolution](https://www.gamerevolution.com/guides/640548-how-to-hide-the-minimap-in-animal-crossing-new-horizons-nintendo-switch); [Attack of the Fanboy](https://attackofthefanboy.com/guides/animal-crossing-new-horizons-how-to-view-map/) [snippet; which guide gives which wording was not checked] |
| Terraria | Framed minimap, top right | One key cycles framed, see-through overlay and hidden; another opens the full map; zoom and transparency keys | [Terraria Wiki](https://terraria.wiki.gg/wiki/Minimap) [read] |
| Zelda: Breath of the Wild | Minimap in Normal HUD | "Pro" HUD removes minimap and gauges, leaving hearts | [Wccftech](https://wccftech.com/zelda-breath-of-the-wild-pro-hud/) [snippet] |

### Cited Findings
**Developers**
- Hollow Knight's Ari Gibson: "We wanted players to feel like an explorer entering uncharted lands." Of the map: "It couldn't know the shape of the landscape before the player did." — [Game Informer, 2018](https://www.gameinformer.com/2018/10/16/the-making-of-hollow-knight) [read]
- Gibson: "Instead of focusing on ways to direct players, we focused on giving them interesting things to stumble on." — [Game Informer, 2018](https://www.gameinformer.com/2018/10/16/the-making-of-hollow-knight) [read]
- Team Cherry called keeping discovery alive while still giving a useful map the biggest design challenge of development. — [Game Informer, 2018](https://www.gameinformer.com/2018/10/16/the-making-of-hollow-knight) [snippet]
- Breath of the Wild's team chose to "only display minimal UI elements so players wouldn't feel guided by the hand." The Pro HUD came about because Nintendo of America and Europe asked for even fewer elements. — [Fan translation of Nintendo's CEDEC 2017 talks](https://gist.github.com/idbrii/e39fe96279aa1670319bfa521d907399) [read; unofficial translation]
- The same talks describe using large structures as landmarks that "serve as visual markers", with structures of different visibility pulling players in different directions. — [CEDEC 2017 translation](https://gist.github.com/idbrii/e39fe96279aa1670319bfa521d907399) [read]

**Players and Stardew Valley mods**
- NPC Map Locations shows people on the map, with the minimap as an *optional* extra. — [Nexus Mods](https://www.nexusmods.com/stardewvalley/mods/239) [snippet]
- Realtime Minimap, a dedicated minimap mod, has about 31,600 CurseForge downloads. It sits top left, toggles with Ctrl+M, and says it is mainly meant for large farm maps. — [CurseForge](https://www.curseforge.com/stardewvalley/mods/realtime-minimap) [read; CurseForge only, seen December 2026]
- An article recommending NPC Map Locations says the default map is of little use once you have memorised the layout. — [HP, 2021](https://www.hp.com/us-en/tech-takes/gaming/best/best-stardew-valley-mods.html) [snippet]
- One player complained that the mod's minimap kept appearing when they pressed Tab for the inventory. — [Steam thread](https://steamcommunity.com/app/413150/discussions/0/1735469327937530961) [read; a single small thread]

### Inferences
- What mod users add is mostly *who is where*, not the shape of the town. A full map that shows people, today's goal and open or closed shops would cover that need.
- Animal Crossing puts its map in the in-game phone. That fits a game that already has a phone on a key. Use original art and layout.
- Hollow Knight's reasons concern a large unknown world. A three-screen town is learned quickly, so the case for a permanent map is weaker still, but so is the case for making the player earn one.

### Gaps
- No statement was found from Stardew Valley's developer on why it has no minimap.
- The Nexus total for NPC Map Locations could not be read (page returned 403). Mirror sites show about 20,000 to 25,000 downloads, which are not Nexus totals and should not be quoted as popularity.
- Nothing usable was found on Coral Island, Sun Haven or Eastward. Do not state what they do from these notes.
- No survey was found on how many cosy-game players want a minimap.

## 2. Do minimaps pull attention from the world, and do they help or hurt learning the place?

### Takeaway
Minimaps get players to a target more directly. One controlled study found that people who used a route-highlighting minimap learned the place worse than people given landmark directions; another found no lasting harm from navigation help. The attention cost is well argued by designers but thinly measured.

### Cited Findings
**Khan and Rahman (34 people, 17 per group, virtual city)** — [paper](https://cs.brown.edu/~nkhan6/docs/khan_rahman_ijhci17.pdf) [read]. It compared a top-right minimap with a highlighted route against text such as "There is a [destination] roughly to the [direction] of the [source]", plus a compass at the top centre.

| Measure | Minimap | Landmark directions | p |
|---|---|---|---|
| Distance walked while the aid was on | 5,368 | 14,991 (about 2.8 times as far) | < 0.01 |
| Distance walked later with no aid | 4,775 (about 3 times as far) | 1,605 | < 0.01 |
| Features drawn in a sketch map | 6.9 | 10.6 | 0.02 |
| Landmarks listed, out of 14 | 7.5 | 10.1 | 0.01 |
| Views recognised | 66% | 78% | 0.04 |

- Both groups put more than 70% of landmarks in the wrong order, so neither learned the layout well. — [same paper](https://cs.brown.edu/~nkhan6/docs/khan_rahman_ijhci17.pdf) [read]
- The authors say the help should "allow itself to become redundant", and that landmark directions suit places with few dead ends. — [same paper](https://cs.brown.edu/~nkhan6/docs/khan_rahman_ijhci17.pdf) [read]

**Contrary evidence**
- Johanson, Gutwin and Mandryk (2017, two online studies) found that help improved performance during training and found no harmful effect once it was removed, even with glowing trails to follow. — [abstract](https://www.aminer.org/pub/5a260c4c17c44a4ba8a27b67/the-effects-of-navigation-assistance-on-spatial-learning-and-performance-in-a) [snippet; abstract only]

**Attention**
- Ubisoft designer Andrii Honcharuk argues that looking at corner displays breaks immersion, and says playtest eye tracking shows the gaze bouncing between minimap and ammo counter. He suggests putting vital information near the centre or in the world, but says this is "not a silver bullet", and that static corner items can be tuned out. — [Game Developer, 2017](https://www.gamedeveloper.com/design/my-personal-crusade-against-mini-maps-and-other-corner-based-hud-elements-in-immersive-games-) [read; opinion]
- An eye-tracking study of indoor evacuation reports that minimap users had to keep moving their gaze up to the map and back, which contributed to longer times. — [ICA abstract, 2026](https://ica-abs.copernicus.org/articles/12/156/2026/ica-abs-12-156-2026.pdf) [snippet]
- Some players like watching the minimap because it makes them feel more aware and efficient. — [Path of Exile forum](https://fr.pathofexile.com/forum/view-thread/3909480) [snippet; attribution not checked, one poster]

### Inferences
- The benefit of a minimap (shorter walks to unknown targets) is small in a town three screens wide, where a wrong turn costs seconds. The cost (space, attention) is paid all the time.
- Directions in words fit this game: "Bank: two doors right of the park". They are cheap to write and teach the town.
- The Khan and Rahman minimap highlighted a route. A plain map without a route may affect learning less, so do not overstate the result.

### Gaps
- No study was found on 2D side-on or top-down pixel games, or on towns this small. All the evidence is from 3D spaces.
- The full Johanson paper and its 2023 follow-up were not read.

## 3. Typical minimap size and place, and how to toggle, resize or hide it

### Takeaway
The player is right: 100x72 is about 5.6% of the screen, larger than at least 95 of 100 popular PC games measured in one study. Most take 1 to 3%. There is no settled corner. The common practice is to let players hide it.

### Cited Findings
**Zagata and Medyńska-Gulij, 2023: 100 popular PC games that have a minimap** — [ISPRS IJGI 12(2), 58](https://www.mdpi.com/2220-9964/12/2/58) [read]

| Share of screen area | Games | Same area at 480x270 [calc] | As a square [calc] |
|---|---|---|---|
| 0–1% | 2% | up to 1,296 px | up to 36x36 |
| 1.1–2% | 35% | 1,426–2,592 px | 38x38 to 51x51 |
| **2.1–3%** | **36%** | 2,722–3,888 px | 52x52 to 62x62 |
| 3.1–4% | 18% | 4,018–5,184 px | 63x63 to 72x72 |
| 4.1–5% | 4% | 5,314–6,480 px | 73x73 to 80x80 |
| **5.1–6%** (100x72 = 7,200 px = 5.6%) | **1%** | 6,610–7,776 px | 81x81 to 88x88 |
| 6.1–10% | 4% | 7,906–12,960 px | 89x89 to 114x114 |

- So 73% of those games use 3% or less, and 95% use 5% or less (sums of the paper's figures). — [same paper](https://www.mdpi.com/2220-9964/12/2/58)
- Place: bottom left 36%, top right 31%, bottom centre 1%; left side 50%, right side 49%. Shape: circle 45%, rectangle 17%, square 16%. The player is at the centre in 80%. — [same paper](https://www.mdpi.com/2220-9964/12/2/58) [read]
- An older look at 66 games found that habits depend on genre: MMORPGs on the right and mostly at the top, strategy mostly bottom left, shooters mainly left. It advises not covering important play areas unless the map can be toggled. — [Game Developer, 2013](https://www.gamedeveloper.com/disciplines/-where-should-we-place-the-mini-map-) [read]

**Ways to hide or change it**
- Terraria: one key cycles framed, overlay and hidden; a separate key opens the full map, and the same key closes it; there are keys for transparency and zoom. — [Terraria Wiki](https://terraria.wiki.gg/wiki/Minimap) [read]
- Animal Crossing: the "off while moving" setting shows the minimap only when you stand still. — [GameRevolution](https://www.gamerevolution.com/guides/640548-how-to-hide-the-minimap-in-animal-crossing-new-horizons-nintendo-switch) [snippet]

### Inferences
- The study covers games *with* minimaps, mostly at much higher resolution. A 50x50 map in a 480x270 picture has too few pixels for readable names, so shrinking the map alone would make it small *and* hard to read. That favours a full-screen map on a key over a mini version.
- If a permanent map is offered as an option, a thin strip suits a wide, low town better than a box. For example 96x12 px is 0.9% of the screen [calc]: a line with coloured dots for the player and the goal, no text. This is our design idea, not taken from a source.

### Gaps
- No measured minimap sizes were found for the cosy games named. The table is for popular PC games in general.
- The paper does not name the games above 5%.

## 4. How to show goals, progress and news briefly

### Takeaway
Keep the list behind an icon or key, show a line only when something changes, and never let a timed message be the only place a fact appears. No standard duration for game messages was found. Interface guides centre on about 5 to 8 seconds, and Xbox asks that players be able to change it.

### Cited Findings
**Behind an icon**
- Stardew Valley: goals live in a journal opened by an exclamation-mark icon under the clock, or with F. Progress on a quest appears under that icon as items are collected. — [Stardew Valley Wiki: Quests](https://stardewvalleywiki.com/Quests) [snippet]
- Stardew Valley marks a new request in the world: a yellow exclamation mark floats over the notice board. — [Stardew Valley Wiki: Help Wanted](https://stardewvalleywiki.com/Help_Wanted) [snippet]
- A Stardew mod exists to pin quests to the screen, so at least some players want a goal always visible. — [Nexus Mods 46966](https://www.nexusmods.com/stardewvalley/mods/46966) [snippet]

**How long messages stay**

| Source | Time | Note |
|---|---|---|
| [Canva app guidelines](https://www.canva.dev/docs/apps/design-guidelines/toasts/) | 5 s default, 10 s maximum | Apps, not games [snippet] |
| [Sainsbury's design system](https://design-systems.sainsburys.co.uk/components/toast/) | 5 s default | Web shop [snippet] |
| [Red Hat](https://ux.redhat.com/patterns/alert/accessibility/) | about 8 s | Keep it on screen if there are controls to use [snippet] |
| [Halo Infinite, in Xbox guideline 116](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/116) | player picks 5–120 s | Text chat [read] |
| [Gears 5, same guideline](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/116) | up to 60 s | Text chat [read] |
| [The Outer Worlds, same guideline](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/116) | a "Notification Duration" slider | Range not stated [read] |

- Xbox guideline 116: players should be able to extend timed messages to at least ten times the default, or turn the limit off and dismiss them with a button. — [Microsoft](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/116) [read; archived page, now kept at [docs.xbox.com](https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-116-time-limits)]
- GitHub's Primer design system advises against pop-up toasts for accessibility reasons. — [Primer](https://primer.style/accessibility/toasts/) [snippet]

### Inferences
- At 200 words a minute, one word takes 0.3 s [calc]. An eight-word line needs about 2.4 s to read, plus time to notice it, so 4 to 5 s is a sensible default for one line.
- A day in this game lasts about 4 minutes, so a 5 s message is about 2% of the day. Several in a row would feel constant. Queue them, show one at a time, and merge similar ones.

### Gaps
- Stardew Valley's exact message time and journal-icon animation could not be confirmed from a readable source.
- No source was found that measures end-of-day summaries. Recommending one rests on the game already having an evening screen, not on evidence.

## 5. Recommendation for a small town (three screens wide, 480x270)

### Takeaway
Remove the permanent map. Put a full map on a key, make the town itself easy to read, and show goals and news only when they change. This is our judgement from the findings above, not something a source prescribes.

### Options compared

| Option | Screen space all the time | Finding a new place | Learning the town | Verdict here |
|---|---|---|---|---|
| Current 100x72 map | 5.6% [calc] | Best | At risk | Too big, as the player says |
| Smaller box, about 60x45 | 2.1% [calc] | Good, but hard to read at this resolution | At risk | A normal size, but still a permanent box |
| Thin strip, about 96x12 | 0.9% [calc] | Fair | Little evidence | Good as a setting, off by default |
| **Full map on a key** | **0%** | Good | Better | **Recommended default** |
| Signs and landmarks only | 0% | Weakest for newcomers | Best | Use together with the full map |

### Inferences
**Map**
1. Full map on M, nearly full screen, with names, the player, people, shops open or closed, and today's goals. The same key closes it. Stop the clock while it is open.
2. A setting "Small map: off / when standing still / always", off by default, using the thin strip.
3. Make each part of town recognisable from its skyline and colour, and put signposts at the edges ("Beach →").
4. When a goal is outside the picture, show a small arrow with an icon at the screen edge for about 3 s after the goal is set or when the player asks. Then hide it.
5. Show the place name briefly (about 2 s) on entering a new part of town.

**Goals and news**
1. One small icon for the phone or journal with a dot or number for unread items. Let it pulse two or three times on something new, then stay still.
2. When a task moves on, show one line such as "Squash bugs 2/3" for about 3 s. When it is finished, about 4 to 5 s with a sound.
3. One message at a time, in one fixed place away from the character, with no large box behind it.
4. Keep every message in the phone afterwards, so nothing is lost by missing it.
5. Leave totals and "nearly done" for the evening screen.
6. A setting for how long messages stay: normal, long, until dismissed.
7. Optionally let the player pin one goal as a single line of text. Off by default.

All the seconds and pulse counts in this section are starting values to test with the player, not documented standards.

### Gaps
- None of this has been tested on the game's own town. A quick check: ask someone new to find the bank and the beach with the map off, and see whether they get lost.
