# Garage to Giant

Shared context for developers and Claude Code.

New here? Run `garage-to-giant/build.bat`, play `GarageToGiant.exe` for 15 minutes, read `garage-to-giant/README.md`, then read this file before you change anything.

## The game

A single-player 2D pixel-art game. You start a software company in a garage with an old laptop and grow it into a real office.

Core loop: **plan an app → code it → launch → earn from its users → buy gear, hire people, rent AI agents → make bigger apps**

## Decisions

Talk to the team before changing one of these, and update this list when a decision changes.

### Look and screen

- Pixel art with its own look: a modern city, dark glass panels with neon edges, blossom trees. It must not look like Stardew Valley: no wooden frames, no energy bar down the side, no flowery meadows. People wear hoodies and sneakers, rooms have LED strips and white desks. Every sprite, name and sound is our own.
- A calm screen: two or three small groups at the edges, under about 9% of the picture in a quiet moment (a test checks this in town). Date, money, focus and the phone button always show. The goal stays for the first three days, and comes back when it changes or a player seems stuck. The full bank card and money notes show when they change; the project and bugs show indoors; warnings stay until solved. Never put a small map back on the screen: M opens a big one. Players who want everything visible can choose that in the pause menu. Cut words before shrinking the font. The research is in `garage-to-giant/reports/`.
- The computer is a desktop with icons and windows, and apps are written in a code editor with a live phone preview.
- It is set in today's world: real dates, realistic prices, app store fees, cloud bills, news and AI agents. Brands are always invented.

### How it plays

- The new part: bugs are real insects in the room. They cost stars, users and money until someone squashes them. Rushing a launch makes more of them.
- Focus, not energy: a brain wave that runs down while you code, runs down half as fast on a good streak, and comes back when you take a break (faster outdoors). Empty means burnt out: you work badly, but you are never blocked. Late at night only sleep, coffee and food help.
- AI agents come in three tiers. The cheap one is a gamble (half its code is wrong, and it can delete work, run up bills or leak data), the best one is expensive and safe. You check their code yourself. The better tiers must save more time than they cost.
- Careful play must beat rushing, and being in debt never ends the game.
- Coding quietly gets easier after mistakes. The launch page says what would have helped most. A normal day lasts about 4 minutes; players choose the speed in the pause menu.
- New companies see one thing at a time: computer icons, phone pages and places in town open when they become useful, and each is explained once in one sentence. A closed place says what opens it. An arrow points to the next goal when there is something to do there. In the office everything is open, and companies from before the guide keep everything.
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

## What exists and what doesn't

So far: garage, office and town (computer shop, cafe, bank and town hall to walk around in, taco truck, park, beach, seven ideas to find every day, five town projects), six kinds of app in three sizes with features and ways to earn, three AI agents, four people to hire, ten townspeople to befriend, eight shop items and a scooter, ad campaigns, investors, bills every Friday, user goals up to 25 million, decorating your home with six first items, music, and automatic saving.

Ready for, but not made: a third home (one entry in `Homes.cs` and a picture), more people, items that help you earn (set `Earn` or `Rest` in `Items.cs`; none does yet).

Not started: stories and events with friends, playing online. What we do next is in `BACKLOG.md`.

## Code

How it fits together: nearly all of the game is one class, `Game`, split over many files. `Program.cs` collects the keys and mouse, `Game.Update` changes the state, and `Game.Draw` paints one 480 x 270 picture that the window enlarges. Drawing never changes the rules. A menu is a `case` in `Menus.cs` (or the file it belongs to) that lists its choices.

- `Data.cs`: apps, people, prices, goals and other numbers to balance
- `Game.cs`: rules, time, coding, launching, bugs and team
- `Making.cs`: planning an app, AI agents, checking their code, news and events
- `State.cs`: everything a save remembers, split into the player, their company and the world, so it can go online later. The rest of the game uses short names for it, such as `Cash`
- `Save.cs`, `OldSaves.cs`: saving and loading, and reading saves from versions 1 and 2
- `Homes.cs`: what differs between the garage and the office, and moving. Ask `Home`, never `Place == 1`
- `Items.cs`: things for your home, your bag, and putting them where you like
- `Guide.cs`: what opens when, what is explained, and the arrow to the next goal. A new icon or place asks `IsOpen`
- `Testing.cs`: the test menu
- `World.cs`: your home: where you can walk, what E does
- `Town.cs`: the same for the town, with its people, cars and shops
- `Menus.cs`: menus and naming the company
- `Pixels.cs`: the 480 x 270 picture everything is drawn into, and the font
- `Art.cs`, `TownArt.cs`: sprites, rooms and the town, drawn in code. There are no image files.
- `Computer.cs`: draws the desktop, windows, code editor and phone previews
- `Draw.cs`: puts each frame together: light, people, menus and screens
- `Hud.cs`: what is on screen while you play, and when it shows
- `Faces.cs`: how every person looks, portraits and the talk card
- `People.cs`: the townspeople, their lines, friendship and contacts
- `Daily.cs`: tasks, requests, the bug collection and what the evening screen shows
- `Phone.cs`: draws the phone (Q) and the evening screen
- `Rooms.cs`: everything the walk-in places in town share: doors, walking, the person at the counter, guests, closing time. `Out` stays true in there, and `Inside` is the room
- `Volt.cs`, `Cafe.cs`, `Hall.cs`, `Bank.cs`: one room each: its look, its people and what E does. A new room also goes in `Rooms` in `Rooms.cs`
- `Map.cs`: the big town map (M)
- `Growth.cs`, `GrowthArt.cs`: goals and abilities, town projects, the old notes
- `Rival.cs`: the rival company and its Tuesday decisions
- `Sound.cs`: effects and music, generated in code
- `Program.cs`: window, keyboard and mouse
- `tests/PlayTest.cs`: checks the rules, plays whole games with bots and saves screenshots
- `tests/CafeTest.cs`, `HallTest.cs`, `BankTest.cs`: the same for one room each
- `tests/BaseTest.cs`: saves, homes, people, items and the test menu, also with a made-up home and person
- `tests/GuideTest.cs`: what a new player sees. Everywhere else `New()` makes a company with everything open

## Building, testing and pitfalls

Build with `garage-to-giant\build.bat`. Test with `garage-to-giant\tests\test.bat`. `PlayTest.exe <folder> <part>` runs one part: `rules`, `base`, `sound`, `window`, `shots`, `rooms` or `bots`. The parts can run at the same time and most take seconds. `checks` is all of them except the bots.

To try something quickly, start `garage-to-giant\test-mode.bat` and press F1: money, days, homes, rooms, friends and more. It has its own save (`test-save.txt`), so your company is safe.

- **C# 5 only**, because of the built-in compiler: no `$"..."`, `?.`, `=>` members, `out var` or `nameof`.
- A new `.cs` file must be added to both `build.bat` and `tests\test.bat`, or the build or the tests break.
- A static field must not use a static field from another file when it is created. The order depends on the order of the files. Fill it on first use, as `Named` does in `Map.cs`.
- Something new to save: a field and one line in `Keep`, both in `State.cs`. Older saves get its starting value. Things in lists are saved by id, so never rename an `Id`, a townsperson, a collection bug or an AI agent without converting old saves.
- New people, homes and items go at the end of their list or anywhere else, but no code may count on their number.
- Close the game before building, or Windows won't let the file be replaced.
- `GarageToGiant.exe` is not in git, so build again after every pull.
- Saves go to `%APPDATA%\GarageToGiant\save.txt`. Tests must never touch the player's save. Saves from versions 1 and 2 are converted when loaded, and the original is kept as `save.txt.version1` or `.version2`.
- Only enlarge the picture by whole numbers, or the pixels turn uneven.
- After changing numbers in `Data.cs`, run the tests and compare the bots' times. One bot can be 10 minutes faster or slower by luck, so compare averages of about 12 seeds. After changing drawing, look at the screenshots.

## Team news

`.github/workflows/telegram.yml` posts pushes to `main` and pull requests to the team's Telegram group. The bot token and chat id are GitHub repository secrets (`TELEGRAM_BOT_TOKEN`, `TELEGRAM_CHAT_ID`), never in the code.

## Undecided

Don't pick an answer as a side effect of other work. Ask the team, then record the decision here.

- Whether the game will be sold, and when
- Going online. One of us wants it eventually, as co-op or an MMORPG; the other hasn't confirmed. Until then it is single-player, but `State.cs` is ready for it.
- Also proposed by one of us: players collect money, bugs and new items that help them earn more, and there is no ending for now

## Originality

Use only original or properly licensed art, audio, names, maps and text. Record the source and license of any third-party asset.

## Keeping this file useful

Update it in the same change that makes it out of date: when a decision is made, a run or test command is added, or the folder structure changes. Leave out anything obvious from reading the code.
