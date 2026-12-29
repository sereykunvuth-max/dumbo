# Try co-op before building an MMO

We looked at what it would take to turn Garage to Giant into an online game in the style of Growtopia, where players build, visit and trade in each other's worlds. The suggestion is **not to convert the current game**. Keep single-player, build the online part around what is already ours (bugs, apps and your own office), and test it as small co-op first.

*Nothing here is decided or built. `CLAUDE.md` says the game is single-player, so changing that needs both of us to agree. How to read this: **From our code** means we read it in the source in December 2026. Everything else is an idea or an opinion. The game was not run for this, no players were asked, and what we say about Growtopia is from general knowledge, not research.*

## What the current code means for going online

*From our code.*

| Now | Online it would need |
|---|---|
| One class, `Game`, holds the player, the company, the town and the menus | Separate player, company and world |
| The player's PC decides money, luck and rewards | A server that decides, or people will cheat |
| The save is a plain text file anyone can edit | Accounts and a database |
| Menus pause time, and sleeping skips the rest of the day | One shared clock that never stops |
| Walls and buildings are fixed in code | Worlds made of tiles that players can edit |
| Money comes from simulated users and is balanced for one player | Limits on trading and things to spend money on, or prices spiral |

**What we could keep:** the art, the faces, the coding minigame, the bug collection and the town projects. `Rooms.cs` already describes each room as data, which is a good start for places made by players.

## Feature ideas

### The five that fit our game best

1. **Your own building.** Claim a floor by name, decorate it and let anyone visit.
2. **Apps as real places.** A launched app becomes a machine in your world. Visitors who use it bring you income.
3. **Bugs as materials.** Catch bugs to get code parts, then combine two parts to discover new items. This would be our own answer to Growtopia's seed mixing.
4. **Coding together.** Friends share one streak while others catch the bugs it creates.
5. **Bug outbreaks.** A swarm hits the town and everybody fights it together.

### Playing with others

- **Companies as guilds:** roles, a shared office and shared goals.
- **Keycards:** choose who can enter, build or take things.
- **Player jobs:** hire real players as coders, designers or testers.
- **Town projects:** the whole server pays for the bus line or the night market.
- **Rival companies:** weekly contests between player teams, with Blip as the computer opponent.

### Economy

- **Safe trading:** both sides confirm, and a warning appears if the offer changes.
- **Player shops:** they keep selling while the owner is offline.
- **Real trends:** which kind of app is hot depends on what players make.
- **Things to spend on:** rent, decorations, trading fees and town projects.

## What players would grind: bugs

Growtopia players break blocks and grow trees for gems and seeds. Stardew players farm, fish and mine for a better farm. In our game, players grind **apps**: code, launch, earn, buy better gear, make a bigger app.

*From our code:* money is the only thing players really pile up. Bugs could be a second grind, but after the first catch of each kind, another one gives only a little XP. Only the rare Golden Bug pays every time.

**The idea:** make bugs our version of Growtopia's trees.

1. **Launch apps**, which attract bugs.
2. **Catch bugs**, which drop code parts. Rarer bugs drop rarer parts.
3. **Combine parts** into furniture, machines, gadgets and app features.
4. **Build up your office** with them, or trade them.
5. **Get more visitors**, who use your apps, so you earn more and can launch bigger ones.

| What you collect | What it is for |
|---|---|
| Money | Rent, staff and basic items |
| Code parts | Crafting and trading. This is the main grind |
| Rare finds | Showing off, such as a golden bug in a glass case |

**Why it suits us:** bugs are the most original part of the game, friends can hunt them together, and different bugs already appear at different times and in different situations.

**The danger:** if bugs are valuable, players may make bad apps on purpose to farm them. So good apps should attract the *rare* bugs, and rushed ones only common bugs. That keeps our rule that careful play beats rushing.

**A cheap test:** this works in single-player too, without trading. We can find out whether the grind is fun before building anything online.

## What to avoid, and what it costs

- **No gambling, random boxes or pay-to-win.** We already ruled out paid skips, game money and random boxes in `CLAUDE.md`.
- **No copying.** Names, art, items and maps must be our own, as they are now.
- **Safety from day one.** Chat and trading need reporting, blocking and filters, especially if children play.
- **Costs that never stop.** Servers, moderation, support and fixing cheats go on for as long as the game is online.

## A possible order, with a place to stop

1. **Decorating on a tile grid.** Already on our "not started" list, and it improves the single-player game even if we never go online.
2. **Visiting a friend's office.**
3. **Co-op for 2 to 4 players.** If this isn't fun, stop here.
4. **Accounts, trading and permanent worlds.**
5. **Guilds, events and larger servers.**

## Questions for us to decide

1. Do we want to go online at all, or finish the single-player game first?
2. Should it be a co-op mode in Garage to Giant or a separate game? *Suggestion: start with co-op, because it tests the idea with much less work.*
3. Which of the five main ideas would we most want to play ourselves?
4. How should time work when several people share a world, since nobody can pause it?
5. Who would run the servers and handle reports, and who would pay for them?
6. Would children play? That changes how chat and trading have to work.

If we agree on something, record it in `CLAUDE.md`.
