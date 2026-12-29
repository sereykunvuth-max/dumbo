# Garage to Giant

A single-player 2D pixel-art game about building a software company. You start in a garage with an old laptop and $2,500. You make apps, hire people, move into a real office and try to reach 25 million users.

**Working on the game?** Play it for 15 minutes first, then read [Before you change anything](#before-you-change-anything).

## Play it

Double-click `build.bat` to make the game, then `GarageToGiant.exe` to play. It runs on Windows and needs no installing.

The exe is not in git, so run `build.bat` again after every pull. Close the game first.

| Key | What it does |
| --- | --- |
| WASD or arrows | Walk, and move in menus |
| E or Enter | Use, talk, choose |
| Space | Code in time with the falling bits of code |
| Q or Tab | Phone: tasks, requests, bugs, goals, notes |
| M | Town map |
| N | Sound on or off |
| Esc | Pause and settings, or back |
| F11 | Full screen |

The mouse works in menus too. The game saves by itself.

To decorate, press Esc at home and choose Decorate. Buy things, put them where you like, and move what is already there.

## How the game works

**Plan an app → code it → launch → earn from its users → buy gear, hire people, rent AI → make bigger apps**

New companies start small: more icons, phone pages and places in town open as you go, and a yellow arrow shows where to go next.

1. **Plan.** At your computer, choose a kind of app, its size, its features and how it earns money. There are six kinds. You start with games, and more open up as you launch.
2. **Code.** Press Space when a bit of code reaches the line. Good timing builds a streak. Leave the red ones alone, because they are bugs.
3. **Launch.** You can launch from 60%, but polishing further gives better reviews. More stars bring more users.
4. **Earn.** Your apps earn money every day. The app store pays you the next morning. Rent, wages and cloud bills are due every Friday.
5. **Grow.** Buy better gear, hire up to four people, rent AI agents, and move to an office for $50,000.

### The main ideas

| Idea | What it means |
| --- | --- |
| **Bugs are real insects** | They crawl around the room and cost you stars, users and money. Walk into them to squash them. Rushing a launch makes more. |
| **Focus** | The wave at the bottom right. Coding uses it up and breaks bring it back, faster outdoors. At zero you are burnt out: you work badly, but you can still play. |
| **Three AI agents** | The cheap one gets half its code wrong and can do real harm. The best one is safe but expensive. You check their work yourself. |
| **The town** | Shops, a bank, a town hall, a park and a beach, with seven ideas to find every day. Walk into the computer shop, the cafe, the bank and the town hall, and talk to the people there. |
| **The people** | Ten townspeople, each with their own face, job and way of talking. Become friends and they help you in small ways. |
| **The rival** | Once you have an office, a company called Blip makes you decide something every Tuesday. |
| **Later in the game** | Ten goals that unlock abilities, five projects that change the town, and an old mystery told through seven notes. |

## Before you change anything

These choices were made on purpose. Please talk about it first if you want to change one.

- **It must not look like Stardew Valley.** We like that kind of game, but this one has its own look: a modern city, dark glass panels, neon edges, a phone and a bank card. No wooden frames, no energy bar down the side.
- **Keep the screen calm.** Only the date, money, focus and phone button are always there. Other things appear when they matter. Don't put a small map back on the screen.
- **Be fair to the player.** Nothing punishes you for stopping. No daily streaks to lose, no random boxes to buy, no paying to skip.
- **Careful play must beat rushing**, and debt must never end the game.
- **Everything is our own.** All art and sound is made in code. Don't add real brands, or pictures and music from other games.

The full list of decisions is in [CLAUDE.md](../CLAUDE.md). Update it when a decision changes. The research behind many of them is in [reports](reports/).

### Rules for the code

- **Use C# 5 only.** The game is built with the old compiler that comes with Windows, so newer features such as `$"..."`, `?.` and `out var` don't work.
- **New `.cs` files must be added to both** `build.bat` and `tests\test.bat`.
- **Run the tests after every change:** `tests\test.bat`. They check the rules, let bots play whole games, and save screenshots. The folder is printed at the end.
- **Changed a number in `Data.cs`?** Compare how long the bots take before and after.
- **Changed how something looks?** Look at the screenshots.
- **Want to try something quickly?** Start `test-mode.bat` and press F1 for money, days, homes, friends and more. It has its own save.
- **Tests must never touch a player's save.** Saves are in `%APPDATA%\GarageToGiant\`.

### Where to find things

| You want to change | Look in |
| --- | --- |
| Prices, wages, apps, staff and other numbers | `Data.cs` |
| Coding, launching, money, time | `Game.cs` |
| Planning apps, AI agents, news | `Making.cs` |
| Menus | `Menus.cs` |
| What is saved, and how | `State.cs`, `Save.cs` |
| Homes, their rent and size | `Homes.cs` |
| Things to decorate with | `Items.cs` |
| What new players see, and when | `Guide.cs` |
| The test menu | `Testing.cs` |
| What is on screen while you play | `Hud.cs` |
| The phone and the evening screen | `Phone.cs` |
| The town map | `Map.cs` |
| The town itself | `Town.cs`, `TownArt.cs` |
| Inside the computer shop, cafe, town hall and bank | `Rooms.cs`, and `Volt.cs`, `Cafe.cs`, `Hall.cs`, `Bank.cs` |
| Townspeople and friendship | `People.cs`, `Faces.cs` |
| Daily tasks, requests and the bug collection | `Daily.cs` |
| Goals, abilities, town projects, the mystery | `Growth.cs` |
| The rival | `Rival.cs` |
| The garage and office | `World.cs`, `Art.cs` |
| Sounds and music | `Sound.cs` |

## What isn't made yet

- A third place after the office
- Stories and events with friends
- More townspeople
- Items that help you earn more
- Playing online (not decided yet)

Nobody has decided yet whether the game will be sold, or when.
