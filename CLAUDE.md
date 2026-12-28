# CLAUDE.md

Shared context for developers and Claude Code. Draft: the game is at the idea stage.

## What we're building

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

## Undecided

Don't assume answers to these or pick one as a side effect of other work. Ask the team, then record the decision here.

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
