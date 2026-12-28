# What Stardew Valley and comparable games keep on the main screen, where, and how big

**How sizes were obtained.** No publisher states HUD sizes, so every size below marked **[measured]** is a bounding box read by eye off a full-resolution screenshot (error roughly +/-3 px, area shares rounded). Official Steam store screenshots were used where they show the HUD. Stardew's store screenshots hide it, so public Steam Community player screenshots were used instead. "480x270 px" columns convert the share of the screen to our canvas. A bounding box overstates round or irregular elements. **[observed]** means seen in those screenshots, not stated by the developer. Store screenshots are marketing: a missing HUD there does not prove it is missing in play.

**Access limits.** stardewvalleywiki.com, gameuidatabase.com, the Nexus Mods category page and uxdesign.cc refused automated fetching. Wiki and Nexus facts below come from text returned by the search tool, not from reading the full pages.

## Stardew Valley: what is on screen, what is conditional, what is in menus, and which options and complaints exist?

### Takeaway
Only three things are permanently on screen: a clock/date/weather/money box (top right), a 12-slot toolbar (bottom centre) and an energy bar (bottom right). Together they cover about 4-8% of the screen, all touching an edge, with the centre and whole left side empty. Health, quest alert and buffs appear only when relevant; map, friendships, skills, collections and quests sit behind one menu key or the journal key.

### Cited Findings

**Always visible**

| Element | Position | Contents | Size on a 1920x1080 screen at default scale [measured, converted] | Same in 480x270 px |
|---|---|---|---|---|
| Day/time/money box | Top right | Sun-moon dial with a hand; day and date; weather icon and season icon; time; gold on a separate strip hanging below | 281 x 233 px = 14.6% x 21.6% = about 3.2% of area | about 70 x 58 |
| Toolbar | Bottom centre | 12 slots, selected slot outlined | 796 x 94 px = 41.5% x 8.7% = about 3.6% | about 199 x 24 |
| Energy bar | Bottom right, vertical | "E" cap plus fill, no number | 44 x 222 px at starting length = 2.3% x 20.6% = about 0.5% | about 11 x 56 |
| **Total** | | | **about 7%** | |

- Positions and contents of all three [observed] — [player screenshot, 2560x1440](https://images.steamusercontent.com/ugc/10455229252271022097/6E3F616833CD38F48671F43652D36F5D0D14858A/); [second, 2560x1440](https://images.steamusercontent.com/ugc/17602118276321793487/B7DDF6EBA52215915119FFB51791F797C14B097C/)
- On those 2560x1440 screens the same pixel sizes cover only about 4.3% of the screen: UI size is fixed in pixels, so a larger monitor feels emptier [measured] — [player screenshot](https://images.steamusercontent.com/ugc/17602118276321793487/B7DDF6EBA52215915119FFB51791F797C14B097C/)
- On a small 1366x768 screen (UI apparently at about 75% scale) the three cover about 8%: box 15.3% x 22.5%, toolbar 43.8% x 9.1%, energy 2.6% x 25.7% [measured] — [player screenshot](https://images.steamusercontent.com/ugc/17159085795461573466/C43F78EC22FF0E6BB287D10FEC319B3915C11537/)
- A guide confirms clock upper right and green energy bar lower right — [TheGamer](https://www.thegamer.com/stardew-valley-getting-started-guide/) (via search text)
- The energy bar is colour coded (green when full, orange when low) and gets longer as maximum energy grows [observed] — [low energy](https://images.steamusercontent.com/ugc/10455229252271022097/6E3F616833CD38F48671F43652D36F5D0D14858A/), [long bar](https://images.steamusercontent.com/ugc/17602118276321793487/B7DDF6EBA52215915119FFB51791F797C14B097C/). It "shakes and sweats" below 20 energy — [Stardew Valley Wiki, Energy](https://stardewvalleywiki.com/Energy_Bar)

**Visible only when relevant**
- Health bar: next to the energy bar, hidden in most places; shown only in the Mines, Skull Cavern and other listed danger areas, or whenever health is not full — [Stardew Valley Wiki, Health](https://stardewvalleywiki.com/health)
- Journal "!" icon: a tiny tag (about 45 px wide at 2560x1440) hanging under the money strip. Present in some screenshots, absent in others [observed] — [with](https://images.steamusercontent.com/ugc/10455229252271022097/6E3F616833CD38F48671F43652D36F5D0D14858A/), [without](https://images.steamusercontent.com/ugc/17602118276321793487/B7DDF6EBA52215915119FFB51791F797C14B097C/). No quest text is kept on the main screen in any screenshot checked [observed]
- Buff icons: small squares to the left of the clock box while a buff is active [observed] — [player screenshot](https://images.steamusercontent.com/ugc/14176477964687350/46113D4CC946D7D46127FC8B7027DA02E3F6B1B9/). They pulse subtly when about to expire — [Version History](https://stardewvalleywiki.com/Version_History)
- Zoom "- / +" buttons: under the money strip on some screens [observed] — [player screenshot](https://images.steamusercontent.com/ugc/17602118276321793487/B7DDF6EBA52215915119FFB51791F797C14B097C/)
- Dialogue: a large box over the lower part of the screen (text left, portrait and name right). The rest of the HUD is gone during it in the store shots [observed] — [Steam store page](https://store.steampowered.com/app/413150/)
- The toolbar and other HUD elements are hidden at times such as when the game is paused, per the 1.6.9 notes: "Fixed able to interact with HUD elements like the toolbar when they're hidden (e.g. when the game is paused)" — [1.6.9 patch notes](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/6146943657174036265)

**Only in menus**
- One menu (E or Esc) with tabs: Inventory, Skills, Social (friendship hearts, gifts this week, talked today), Map, Crafting, Animals, Special Items & Powers, Collections, Options, Exit — [Player Menu, wiki](https://stardewvalleywiki.com/Player_Menu)
- Quests are in the Journal, own key (F by default) — [Getting Started, wiki](https://www.stardewvalleywiki.com:443/Getting_Started)
- There is therefore no permanent minimap, goal list, friendship display or skill/XP bar on the main screen [observed in all HUD screenshots checked]

**Options**
- UI Scale: 5% steps, default 100%, range 75-150%. It is separate from Zoom Level, which scales the world — [Options, wiki](https://stardewvalleywiki.com/Options); the separation is explained in a [Steam discussion](https://steamcommunity.com/app/413150/discussions/0/4766584664411190869)
- Toolbar gets out of the way: it moves to the top when the player nears the bottom edge of a map. "Lock Toolbar" keeps it at the bottom and makes it lose opacity instead — [Options, wiki](https://stardewvalleywiki.com/Options)
- Menu background: Standard, Graphical or None (since 1.6) — [Version History](https://stardewvalleywiki.com/Version_History)
- F4 hides the whole HUD, F4 again brings it back. There is no automatic "hide until needed" mode — [Steam thread 2016, moderator answer](https://steamcommunity.com/app/413150/discussions/0/405692758712515035/), [Steam thread 2020](https://steamcommunity.com/app/413150/discussions/0/2844543519791761634/)

**What players complain about or mod**
- Two opposite wishes:
  - *Less on screen.* A player asked for the HUD to be "invisible when it isn't required" (worried about OLED burn-in) — [Steam thread](https://steamcommunity.com/app/413150/discussions/0/2844543519791761634/). HUD Customizer toggles the date/money box, toolbar, bars and buffs separately; OLED-Dynamic-HUD hides everything by default and fades it in on hover, a held key, damage or tool use — [OLED-Dynamic-HUD, Nexus](https://www.nexusmods.com/stardewvalley/mods/53496) (both via search text)
  - *More information.* UI Info Suite 2 adds small icons for luck, tomorrow's weather, tool upgrade progress and animals to pet, plus an experience bar that changes with the held tool, crop days-to-harvest on hover and villager locations on the map — [UI Info Suite 2, GitHub](https://github.com/tqdv/UIInfoSuite2). It appears in the community's recommended starter list, where each feature can be toggled — [Stardew Modding Wiki](https://stardewmodding.wiki.gg/wiki/Recommendation:_Utility_Starter_Mods_(1.6))
- "Giant HUD" reports occur after moving saves between devices, and toolbar size resets on mobile — [Steam thread](https://steamcommunity.com/app/413150/discussions/0/8059829384741507393/), [official forum, mobile issues](https://forums.stardewvalley.net/threads/report-1-5-mobile-issues-here-updated-feb-20.14953/page-62) (via search text)

### Inferences
- Stardew draws its UI at 4x on the measured screens (a 16 px slot is 64 px), so a 1920x1080 screen is effectively a 480x270 canvas. The last column of the table is therefore a direct like-for-like comparison with a 480x270 game, not just a ratio.
- The most requested *additions* are answers to "what should I do or know today?", delivered as roughly 10-12 px icons or on hover, not as text panels.
- Stardew groups four facts (date, weather, time, money) into one object, so the eye has one place to check.

### Gaps
- I could not confirm the exact rule for the journal "!" (new quest only, or any unread update), or its animation.
- Position and duration of item-pickup and message pop-ups: not found in a source I could read.
- No survey or count of how many players find the HUD too big. The complaints are individual threads.

## Other cosy life sims and adventure-farming games: what do they show?

### Takeaway
They show less than Stardew: usually 1-6% of the screen, split into two to four small corner clusters. They remove or fade the HUD when it is not needed (building, fishing, talking, walking peacefully) and swap in only what that activity needs.

### Cited Findings

**Graveyard Keeper** (all [observed]/[measured] from the 1920x1080 shots on the [Steam store page](https://store.steampowered.com/app/599140/))

| Element | Position | Size | 480x270 px |
|---|---|---|---|
| Day/weekday dial with energy bar and a second bar beside it | Top left | 405 x 205 px bounding = 4.0% (about 2.2% really covered) | about 101 x 51 |
| Place name | Top right | 360 x 36 px = 0.6% | about 90 x 9 |
| 4 quick slots, near-transparent when empty | Bottom centre | 296 x 68 px = 1.0% | about 74 x 17 |

- Total about 4-6%. No money and no quest list on the main screen; money is in the inventory/trade window.
- The second (purple) bar is absent in some shots; a small person card (portrait plus relationship bar) or graveyard quality card appears under the place name only when relevant.
- Build mode and fishing remove the normal HUD completely and show only a mode title at top centre plus the controls for that mode at the bottom.
- Action progress is a tiny bar with a key prompt over the character, not in the HUD.
- Characters, technologies, known people and map are tabs of one menu.
- The developer added visual alerts for a specific important event later: "Now you will see visual notifications when a new corpse arrives" — [Version 1.200 notes](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/2504491307418509774)

**Moonlighter** ([Steam store page](https://store.steampowered.com/app/606150/), [observed]/[measured])
- Top left: health bar with coins directly below, about 270 x 110 px = 1.4% (about 68 x 28 on our canvas).
- Top right: weapon and item buttons, about 255 x 190 px = 2.3%. Bag icon in a corner, about 0.4%.
- Bottom centre: a half-disc day clock with date, about 260 x 108 px = 1.4%, cut off by the screen edge. Present in some town and shop shots, absent in the dungeon, house and other town shots.
- Minimap (bottom left) only in dungeons.
- In the shop, item prices and customers' reactions (faces) float over the objects and people themselves.
- Total about 4-5.5%.

**Eastward** ([Steam store page](https://store.steampowered.com/app/977880/), [observed]/[measured])
- Peaceful areas: small row of hearts bottom left (about 0.9%) and one money counter top right (about 0.25%). Both are pale and semi-transparent. Total about 1.1%.
- Combat areas: hearts turn red and gain a character portrait and ammunition counts in the same corner.
- Story scenes: no HUD, black bars; speech appears in a bubble beside the speaker.

**Spiritfarer** ([Steam store page](https://store.steampowered.com/app/972660/), [observed])
- Sailing, walking and character shots show no HUD at all. Pickups slide in as short lines at the lower left edge ("2020 glims", "Comet Rock x8"). At a shop a single "Buy" prompt appears.
- Build mode opens one panel (about a quarter of the screen width) at the left and leaves the ship visible.
- A reviewer notes that it favours playful mechanics "instead of burying you in menus" — [NME](https://www.nme.com/reviews/spiritfarer-review-a-beautiful-management-game-about-dying-too-mired-in-frustrating-busywork-2732038)

**Coral Island** (store screenshots hide the HUD, so sizes unknown)
- Added after player feedback in 2022: an "option to rescale HUD elements like Gameplay HUD and Hotbar", plus a UI toggle key (T) in the bird's-eye view — [Feedback Update](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/4980448574110482539)
- Added heart event tracking to the HUD in 2024 — [Quality of Life update](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/1783238125388496)
- Update 1.4 "Redesigned the HUD, dialogue, inventory, crafting, shops, relationships, and settings for gamepad play across handheld, TV, and desktop"; it also puts icons above villagers to show who can be talked to or given a gift, and hides speech bubbles while someone is talking to you — [1.4 notes](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/1851095567588247)

**Sun Haven**
- Store screenshots hide the HUD — [Steam store page](https://store.steampowered.com/app/1432860/) [observed]. It has UI scaling, and shipped fixes for the UI becoming oversized after reloading — [Micropatch 3.1.3b](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/1840944183777945)

**Animal Crossing: New Horizons**
- Players liked a HUD-free view so much that a glitch hiding the UI became popular; after Nintendo removed it, update 1.4.0 made it an official camera feature (press the right stick) — [GameSpot](https://www.gamespot.com/articles/animal-crossing-new-horizons-summer-update-2-turns/1100-6480338/), [Prima Games](https://primagames.com/news/animal-crossing-new-horizons-hud-free-camera-added-official-feature) (via search text)

### Inferences
- "Mode swap" is the common answer to crowding: the HUD is not one fixed set but a small set per activity.
- Attaching information to the thing it describes (price over the item, icon over the villager, progress bar over the worker) replaces side panels.
- Graveyard Keeper and Moonlighter both use a picture (dial, half-disc) for time of day, which needs little or no text.

### Gaps
- Animal Crossing's normal HUD (where the clock sits, when it hides) could not be confirmed in any readable source, so it is left out rather than stated from memory.
- Coral Island, Sun Haven and Spiritfarer: no measurable normal-play HUD screenshots from official pages.

## Management and tycoon games: how do they show cash, date, project progress and alerts without crowding?

### Takeaway
Cash and date share one small box or strip. Only the *current* project gets a dedicated widget, and it empties, fades or changes when no project runs. The calmest example, Game Dev Tycoon, uses about 4% of the screen; the busiest ones (Startup Company, Mad Games Tycoon 2) use about 9% plus labels over every worker or room. Alerts are the least settled part: two developers rebuilt theirs.

### Cited Findings

**Game Dev Tycoon** ([Steam store page](https://store.steampowered.com/app/239820/), [observed]/[measured], 1920x1080)
- Status box, top right: two lines only: "93.7K Fans Y10 M2 W1" and "Cash: 4.3M". 228 x 64 px = 0.7% (about 57 x 16 on our canvas). Money is rounded (4.3M) and coloured green.
- Project widget, top centre: game name, genre, one progress bar labelled with the current stage, and four coloured number bubbles (Bugs, Design, Technology, Research), with a Hype tag below. 552 x 117 px = 3.1% (about 138 x 29).
- With no project the widget reads "No Project" and turns nearly transparent; research stays visible.
- Extra lines appear only when true, such as "Popular genre: Simulation" under the status box. A budget slider appears bottom right only in the R&D lab (about 1.4%).
- Points earned are shown as small bubbles rising from the workers towards the counters.
- Everything else is a centred window (about a third of the width) with the room dimmed behind it.
- Total in normal play: about 4%. No permanent button bar is visible.

**Game Dev Story, Kairosoft** ([Steam store page](https://store.steampowered.com/app/1847240/), [observed]/[measured], 1280x720)
- Top strip: only date (Y21 M2 W3) and cash. About 65 px = 9% of the height.
- Bottom strip, about 118 px = 16% of the height: one *swappable* panel between a Save and a Menu button. During a project it shows percent done, four quality scores, Hype, Fame and bugs; without one it shows yearly sales and profit plus "No Project". It has a scroll bar for further pages.
- Points pop up over workers ("+10"); small speech bubbles show mood.
- Total about 25% of the screen, but as two solid bands, so the room between them stays clean.

**Startup Company** ([Steam store page](https://store.steampowered.com/app/606800/), [observed]/[measured], 1920x1080)
- Top centre bar: day, new messages, years to retirement, pause and speed, time, research points, cash with an up/down arrow. 800 x 110 px = 4.2%.
- Right: one card per product (rank, five small percentages, next milestone). About 220 x 275 px = 2.9%.
- Bottom centre: 8 round menu buttons, about 510 x 55 px = 1.4%. Small round buttons in the corners.
- Total about 9%, plus name, role and status tags over every employee, which make the office shots the busiest looked at.
- Alerts: the developer wrote "The problem with notifications is that they are easy to ignore and impossible to restore" and planned a permanent activity log box at top left — [Devlog #5](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/2284879949510548827). It shipped in Beta 14: "Instead of hiding your notifications, you now get a static overview of all activity" — [Beta 14 notes](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/2363697377454242972), and the player "is no longer required to close notifications" — [Devlog #8](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/2356940080946365775). In the current store screenshots the top-left box is no longer there, only a "?" button [observed].
- UI scaling replaced an older "Big UI" switch — [Devlog #57](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/2592316573862384858)

**Mad Games Tycoon 2** ([Steam store page](https://store.steampowered.com/app/1342330/), [observed]/[measured], 1920x1080)
- Bottom bar, full width but only about 38 px tall = 3.5%: company name, money, fans, menu icons, then date with week progress, speed controls and view filters.
- Top centre: trend and mood strip with company stars, about 1.4%. News feed below it, up to three one-line items with a close button, about 2.4%.
- Top right: a small sales card with mini chart for a game on sale, about 1.5%, with a minimise button.
- Project progress floats over the room doing the work (name, bar, five scores), about 165 x 75 px = 0.6% each.
- Total about 9% plus room labels.

**Two Point Hospital**
- Bottom left: main panel (rooms, items, hire; overview tabs). Bottom right: money, reputation, hospital level, speed and calendar; hovering over money shows income, expenses and profit. Row above the money: incoming messages, with a tray icon for old ones. Top right: objectives and challenges tabs — [Magic Game World guide, 2018](https://www.magicgameworld.com/two-point-hospital-ui-and-reading-your-menus/)
- "The UI deliberately keeps it nice and simple" despite many simulated parts — [PC Gamer hands-on](https://www.pcgamer.com/uk/two-point-hospital-hands-on-theme-hospital-fans-are-getting-the-exact-game-they-want-with-a-few-twists/) (via search text)
- Store screenshots hide the HUD, so no size — [Steam store page](https://store.steampowered.com/app/535930/) [observed]

**Software Inc.** (the cautionary example)
- Top centre: cash, clock, month, reputation, speed controls, about 640 x 76 px = 2.4%. Top left: a collapsible "Issues" list that groups repeats (one line with a red "3"), an eye button and a mute button. Bottom left: build and tool icons [observed]/[measured] — [Steam store page](https://store.steampowered.com/app/362620/)
- The screenshot with five overlapping windows shows the problem [observed] — same page. A player: the windows "can layer over the top of each other and make themselves pretty unusable" — [Steam thread](https://steamcommunity.com/app/362620/discussions/0/591812820713099018/); another says it sometimes gives "too many information you will never need in certain window" — [Steam thread](https://steamcommunity.com/app/362620/discussions/0/1743355067111562083/) (quotes via search text)
- Opinions are split: others in the first thread defend it because most data is one click away and they oppose hidden submenus — [Steam thread](https://steamcommunity.com/app/362620/discussions/0/591812820713099018/)
- The developer later split the contract window into two tabs "for less visual clutter" — [2024 update](https://steamstore-a.akamaihd.net/news/externalpost/steam_community_announcements/6339469370193392197)

### Inferences
- Progress belongs either in one central widget (one project at a time) or over the room (many projects). None of the games checked does both prominently for the same project except as small rising points.
- Good alert design from these cases: group repeats, never force closing, keep a place to look up missed ones, and show at most about three lines at once.
- Hover or click for detail on money (Two Point) removes the need to show income, costs and runway permanently.

### Gaps
- No developer from this group published measured HUD sizes or tests of clutter that I found.
- Why Startup Company's top-left log is missing from later screenshots is unknown.

## How much of the screen do they use, and what patterns do they share?

### Takeaway
Free-roaming games stay around 1-7% of the screen in normal play and simulation games around 4-9% (Kairosoft's solid bands are the exception at 25%). For 480x270, copying the *amount* would mean roughly 1,300-9,000 of 129,600 pixels for everything together.

### Cited Findings

| Game | Permanent clusters | Approx. share of screen [measured] | Positions |
|---|---|---|---|
| [Eastward](https://store.steampowered.com/app/977880/) (peaceful) | 2 | 1% | bottom left, top right |
| [Game Dev Tycoon](https://store.steampowered.com/app/239820/) | 2 | 4% | top centre, top right |
| [Graveyard Keeper](https://store.steampowered.com/app/599140/) | 3 | 4-6% | top left, top right, bottom centre |
| [Moonlighter](https://store.steampowered.com/app/606150/) | 3-4 | 4-5.5% | top left, top right, bottom |
| [Stardew Valley, 2560x1440](https://images.steamusercontent.com/ugc/17602118276321793487/B7DDF6EBA52215915119FFB51791F797C14B097C/) | 3 | 4% | top right, bottom centre, bottom right |
| Stardew Valley, 1920x1080 (converted from the same shot) | 3 | 7% | same |
| [Startup Company](https://store.steampowered.com/app/606800/) | 3 + corner buttons | 9% + worker tags | top centre, right, bottom centre |
| [Mad Games Tycoon 2](https://store.steampowered.com/app/1342330/) | 4 | 9% + room labels | bottom bar, top centre, top right |
| [Game Dev Story](https://store.steampowered.com/app/1847240/) | 2 bands | 25% | full top and bottom strips |

### Inferences
Patterns shared by most of the games above (synthesis of the cited findings):
1. **Two to four clusters, all touching an edge.** The centre and at least one full side stay empty. Nothing floats mid-screen except short-lived items.
2. **One home for date, time and money**, or two at most. Never the same fact twice.
3. **One line per fact, rounded numbers, no labels where an icon does it** ("4.3M", dial, sun icon).
4. **At most one bar for the body or mood**, wordless and colour coded. A second bar only appears when in use (Stardew health, Graveyard Keeper's purple bar).
5. **Goals and quests are not listed on screen** in Stardew, Graveyard Keeper, Moonlighter, Eastward or Game Dev Tycoon. A small "!" says something is waiting. Two Point and Startup Company do show objectives, in a tab or card.
6. **One project, one widget**, which fades or changes when idle.
7. **Mode swap:** talking, building, fishing and planning hide the normal HUD and show only that activity's controls.
8. **Information lives on the object:** prices, progress, moods and "you can talk to me" icons over things and people.
9. **Map, relationships, collections, skills, finances and settings sit behind one key** with tabs.
10. **Fallbacks for taste:** UI scale (Stardew, Coral Island, Sun Haven, Startup Company), a hide-all key (Stardew), see-through or moving elements when they cover the player (Stardew toolbar, Eastward, Game Dev Tycoon).

What this suggests for a 480x270 startup game (my suggestion, not a source claim):
- Budget about 5% (roughly 6,500 px) for normal walking around and at most about 8% while a project runs.
- Example that fits: date/time/money box 70 x 30 (2,100 px) in one top corner, project strip 130 x 20 (2,600 px) shown only while a project runs, one 11 x 50 focus bar (550 px), one 12 x 12 "!" icon. Total about 5,400 px = 4.2%.
- Move daily tasks, goals, requests, friends and collections to the phone and show only a count or "!" outside it.
- Show at most one message at a time, let it fade, and keep a list of past messages on the phone.
- Offer a hide-all key and, since pixel art can only scale by whole numbers, a "small HUD" switch instead of a percentage slider.

### Gaps
- Sizes come from one or two screenshots per game, so they do not cover every game state or platform.
- I found no study linking a specific share of the screen to players feeling crowded. The 5-8% budget is inferred from these examples only.
