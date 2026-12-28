# CLAUDE.md

Shared context for developers and Claude Code.

## Start here

This repo holds one big idea that is not built yet (a farming MMO) and several small games. **The work is happening in `garage-to-giant/` right now.**

| Folder | What it is | State |
| --- | --- | --- |
| `garage-to-giant/` | Single-player startup game in C# | In progress, the current focus |
| `fishing-village/` | Single-player fishing game in C# | Playable first version. Not in the repo |
| `shadow-harvest-demo/` | An experiment | Rejected. Not in the repo |
| `index.html`, `game.js` | Dumbo, the flying elephant browser game | Works, see `README.md` |
| (nothing yet) | The farming MMO described below | Idea only |

New to the project? Play `garage-to-giant/GarageToGiant.exe` for 15 minutes, read `garage-to-giant/README.md`, then the "Garage to Giant" section below before you change anything.

Each small game has its own decisions. They apply only to that game's folder, never to the MMO or to each other.

## What we're building (the MMO, not started)

A 2D open-world farming MMORPG. Players grind, mostly by farming, to get items, then sell them or trade them with other players using in-game currency.

Core loop: **farm → collect items → sell or trade for currency → grow further**

- **Farming** is the main activity.
- **The world** is open, shared and 2D.
- **The economy** is player-driven: items need to be worth grinding for and worth trading.

When a feature idea is unclear, prefer the version that strengthens this loop.

## Current state

None of the MMO exists yet. The repo holds a separate small game: a single-player, flappy-style flying elephant (see `README.md`). It has no server, accounts, inventory or farming.

- `index.html`: page, styles and canvas
- `game.js`: the whole game in plain JavaScript on Canvas 2D. Settings are at the top; `update(dt)` runs on a fixed 1/120 s step, and `draw()` renders separately.

To run it, open `index.html` in a browser. There is no install, build, linter or test suite.

The three C# projects are listed under "Start here".

## Fishing village

A single-player 2D game. You arrive at a run-down harbour with an old rod and a boat full of holes, and end up running the whole place. How it relates to the MMO is not decided: its choices below apply only to `fishing-village/` and don't settle anything under "Undecided".

Core loop: **fish → sell or smoke → upgrade → repair the village → reach deeper water → catch bigger fish**

Decided for this game:

- 2D, seen from above at an angle. You walk around as a character.
- C#, built with the compiler that comes with Windows, so nothing needs installing.
- A grinding game: there should always be a next thing to earn.
- Mostly familiar gameplay with one new part: each repaired building changes how you fish, so the village is the upgrade tree.
- A realistic theme. Abstract or strange themes (shadows, dreams) were rejected.
- Get the reeling fun before adding content. The player does it hundreds of times.

First version: a village and pier, the reeling fight, 10 fish, a market, rod, line and bag upgrades, a boat to repair that opens the bay, a smokehouse to restore, day and night, and automatic saving.

Not started: lighthouse (night fishing far out), radio tower (storm warnings), reef, open sea and deep trench, hired fishermen, cooking, villager stories, music.

Code:

- `Data.cs`: fish, prices, upgrades and other numbers to balance
- `Game.cs`: rules, movement, fishing, menus and saving. No drawing or window code.
- `Draw.cs`: all drawing (the other half of the `Game` class)
- `Sound.cs`: sound effects, generated in code
- `Program.cs`: window, keyboard and mouse
- `tests/PlayTest.cs`: checks the rules, plays with a bot and saves screenshots

Build with `fishing-village\build.bat`. Test with `fishing-village\tests\test.bat`.

- **C# 5 only**, because of the built-in compiler: no `$"..."`, `?.`, `=>` members, `out var` or `nameof`.
- Saves go to `%APPDATA%\FishingVillage\save.txt`. Tests must never touch the player's save.
- After changing numbers in `Data.cs`, run the tests and check the bot's catch rates. After changing drawing, look at the screenshots they save.

## Garage to Giant

A single-player 2D pixel-art game. You start a software company in a garage with an old laptop and grow it into a real office. Like the fishing game, its choices apply only to its own folder and don't settle anything under "Undecided".

Core loop: **plan an app → code it → launch → earn from its users → buy gear, hire people, rent AI agents → make bigger apps**

Decided for this game. Talk to the team before changing one of these, and update this list when a decision changes.

### Look and screen

- Pixel art with its own look: a modern city, dark glass panels with neon edges, blossom trees. It must not look like Stardew Valley: no wooden frames, no energy bar down the side, no flowery meadows. People wear hoodies and sneakers, rooms have LED strips and white desks. Every sprite, name and sound is our own.
- A calm screen: two or three small groups at the edges, under about 9% of the picture in a quiet moment (a test checks this in town). Date, money, focus and the phone button always show. The goal, the full bank card and money notes show when they change; the project and bugs show indoors; warnings stay until solved. Never put a small map back on the screen: M opens a big one. Players who want everything visible can choose that in the pause menu. Cut words before shrinking the font. The research is in `garage-to-giant/reports/`.
- The computer is a desktop with icons and windows, and apps are written in a code editor with a live phone preview.
- It is set in today's world: real dates, realistic prices, app store fees, cloud bills, news and AI agents. Brands are always invented.

### How it plays

- The new part: bugs are real insects in the room. They cost stars, users and money until someone squashes them. Rushing a launch makes more of them.
- Focus, not energy: a brain wave that runs down while you code, runs down half as fast on a good streak, and comes back when you take a break (faster outdoors). Empty means burnt out: you work badly, but you are never blocked. Late at night only sleep, coffee and food help.
- AI agents come in three tiers. The cheap one is a gamble (half its code is wrong, and it can delete work, run up bills or leak data), the best one is expensive and safe. You check their code yourself. The better tiers must save more time than they cost.
- Careful play must beat rushing, and being in debt never ends the game.
- Coding quietly gets easier after mistakes. The launch page says what would have helped most. A normal day lasts about 4 minutes; players choose the speed in the pause menu.
- You walk around your workplace and an open town. Computer, bed, shops and people are things you go up to.

### Money

- Money is a bank card. The app store holds what you earn and pays every morning, or right away for a 5% fee. The first launch also brings a welcome bonus, so the start is not slow. The card shows how long the money will last and gets better as the company earns more.
- If it is ever sold: one fair price, looks-only extras later. Never paid skips, game money, better AI agents or random boxes. Not decided whether or when to sell. The research is in `garage-to-giant/reports/`.

### People and town

- Everybody is somebody: each person has their own face (a large portrait when they talk, the same features when small), job and way of talking. Talking on different days builds friendship, shown as phone signal, never hearts. It grows faster if you have a good app of the kind they like. Friends help once a day in their own way. These are small bonuses: the game must work without them.
- From the office on there is a rival, Blip, whose boss Dex makes you decide something every Tuesday. Every answer must be a real choice.
- A mystery to be curious about: seven old notes in town, each with a clue to the next.

### Keeping it fun and fair

- Hard to put down, but fair: always something nearly finished. Three small tasks a day, requests from townspeople, a collection of twelve bugs, a big idea for finding all seven ideas, and an evening screen that shows what is nearly done. Nothing punishes stopping: unfinished tasks wait, requests have no deadline, no streaks to lose, and the evening screen is a good place to quit.
- Rewards change how you play, not only the numbers: ten goals each let you choose one of three new abilities. Late money goes into town projects that change the town and the rules.

### Technology

- C#, built with the compiler that comes with Windows.

### What exists and what doesn't

So far: garage, office and town (shops, bank, town hall, park, beach, seven ideas to find every day, five town projects), six kinds of app in three sizes with features and ways to earn, three AI agents, four people to hire, ten townspeople to befriend, eight shop items and a scooter, ad campaigns, investors, bills every Friday, user goals up to 25 million, music, and automatic saving.

Not started: a third place after the office, more people, going inside the shops, stories and events with friends, decorating.

### Code

How it fits together: nearly all of the game is one class, `Game`, split over many files. `Program.cs` collects the keys and mouse, `Game.Update` changes the state, and `Game.Draw` paints one 480 x 270 picture that the window enlarges. Drawing never changes the rules. A menu is a `case` in `Menus.cs` (or the file it belongs to) that lists its choices.

- `Data.cs`: apps, people, prices, goals and other numbers to balance
- `Game.cs`: rules, time, coding, launching, bugs and team
- `Making.cs`: planning an app, AI agents, checking their code, news and events
- `World.cs`: the garage and office: where things stand, where you can walk, what E does
- `Town.cs`: the same for the town, with its people, cars and shops
- `Menus.cs`: menus, naming the company and saving
- `Pixels.cs`: the 480 x 270 picture everything is drawn into, and the font
- `Art.cs`, `TownArt.cs`: sprites, rooms and the town, drawn in code. There are no image files.
- `Computer.cs`: draws the desktop, windows, code editor and phone previews
- `Draw.cs`: puts each frame together: light, people, menus and screens
- `Hud.cs`: what is on screen while you play, and when it shows
- `Faces.cs`: how every person looks, portraits and the talk card
- `People.cs`: the townspeople, their lines, friendship and contacts
- `Daily.cs`: tasks, requests, the bug collection and what the evening screen shows
- `Phone.cs`: draws the phone (Q) and the evening screen
- `Map.cs`: the big town map (M)
- `Growth.cs`, `GrowthArt.cs`: goals and abilities, town projects, the old notes
- `Rival.cs`: the rival company and its Tuesday decisions
- `Sound.cs`: effects and music, generated in code
- `Program.cs`: window, keyboard and mouse
- `tests/PlayTest.cs`: checks the rules, plays whole games with bots and saves screenshots

### Building, testing and pitfalls

Build with `garage-to-giant\build.bat`. Test with `garage-to-giant\tests\test.bat`. `PlayTest.exe <folder> checks` and `PlayTest.exe <folder> bots` run half each and can run at the same time.

- **C# 5 only**, because of the built-in compiler: no `$"..."`, `?.`, `=>` members, `out var` or `nameof`.
- A new `.cs` file must be added to both `build.bat` and `tests\test.bat`, or the build or the tests break.
- A static field must not use a static field from another file when it is created. The order depends on the order of the files. Fill it on first use, as `Named` does in `Map.cs`.
- Something new to save needs its own optional key in `Menus.cs`, so older saves still load.
- Close the game before building, or Windows won't let the file be replaced.
- Saves go to `%APPDATA%\GarageToGiant\save.txt`. Tests must never touch the player's save. Saves from version 1 are converted when loaded, and the original is kept as `save.txt.version1`.
- Only enlarge the picture by whole numbers, or the pixels turn uneven.
- After changing numbers in `Data.cs`, run the tests and compare the bots' times. After changing drawing, look at the screenshots.

## Undecided

Don't assume answers to these or pick one as a side effect of other work. Ask the team, then record the decision here.

- Whether Garage to Giant or Fishing village becomes the main project, or the MMO still does
- Whether the MMO builds on the existing code or starts fresh, and what happens to the elephant game
- Client engine or framework, and target platforms (browser, desktop, mobile)
- Server language, networking and database
- Camera view: top-down or side-on
- World structure: one continuous map or many smaller worlds, and whether players own land
- Trading: direct player-to-player, shops, a market, or a mix
- Where currency enters and leaves the economy
- What grinding includes beyond farming
- Game name and art style

## Rules for multiplayer and economy code

Proposed defaults, because duplicated items or currency can ruin a trading game:

- The server decides the outcome. Clients send intentions ("harvest this tile"), never results ("I now have 10 wheat").
- Trades and sales are atomic: both sides complete or nothing changes. Retrying a request must not apply it twice.
- Store currency as integers, never floats.
- Crop growth and cooldowns use server time, not the player's clock.
- Log every creation, removal and transfer of items or currency, so exploits can be traced.
- Keep prices, growth times and drop rates in data or config, not scattered through the code.

## Originality

Use only original or properly licensed art, audio, names, maps and text. Record the source and license of any third-party asset.

## Keeping this file useful

Update it in the same change that makes it out of date: when a decision is made, a run or test command is added, or the folder structure changes. Leave out anything obvious from reading the code.
