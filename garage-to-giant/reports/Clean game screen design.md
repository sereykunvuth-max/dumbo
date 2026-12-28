# Keep three things, hide the rest

Keep only three things on screen all the time: **the date and time, your money, and a small phone button**. Show the project, focus, bugs and "E: ..." hints only when they matter. Move the daily goal and tasks into the phone, and replace the corner map with a big map on a key. The player is right about both complaints. In our own test pictures, panels cover **about 23% of the screen in town**, while the similar games we measured mostly use 1 to 9%. Our map alone takes 5.6%, more than the maps in at least 95 of 100 popular PC games ([Zagata 2023](https://www.mdpi.com/2220-9964/12/2/58)). The new layout covers about 3% while walking and 5 to 6% while working on an app. One caution: no study shows that a barer screen is always better. Hide what the player doesn't need right now, but never hide a problem.

*How to read this. **Studied** means a research paper. **Measured** means sizes read from screenshots or our own code; sizes for other games were read by eye and are approximate. **Our choice** means a design decision to test. A † means the researchers saw only a summary or search extract, so check it before quoting it.*

## Our screen shows nine boxes at once

*Measured, from our code and the test screenshots of 29 December 2026.* The whole picture is 480 x 270, or 129,600 pixels.

| On screen now, in town | Size | Share of screen |
|---|---|---|
| Map | 100 x 72 | 5.6% |
| Bank card | 118 x 54 | 4.9% |
| Hint, such as "Look for ideas..." | up to 283 x 17 | 3.7% |
| Project | 118 x 32 or wider | 2.9% |
| Focus wave | 118 x 32 | 2.9% |
| Date and time | 100 x 32 | 2.5% |
| Goal bar | 120 x 24 or wider | 2.2% |
| "Today 0/3" button | 70 x 17 | 0.9% |
| "Making a profit" label | 84 x 14 | 0.9% |
| **Total** | | **about 23%, or 27% with a long hint** |

The office has no map, but still reaches about 17%. Some facts also appear twice: before the first launch, the goal says "Finish coding Gossip Nest" while another box shows Gossip Nest at 71%. Most big panels have the same glowing edge, so nothing stands out as important.

## Similar games use 1 to 9% and hide the rest

*Measured from one or two screenshots per game.*

| Game | Always on screen | Share |
|---|---|---|
| [Eastward](https://store.steampowered.com/app/977880/), peaceful areas | Hearts, money | about 1% |
| [Game Dev Tycoon](https://store.steampowered.com/app/239820/) | Date, fans and cash; current project | about 4% |
| [Graveyard Keeper](https://store.steampowered.com/app/599140/) | Day dial with energy, place name, four slots | 4 to 6% |
| [Stardew Valley](https://images.steamusercontent.com/ugc/17602118276321793487/B7DDF6EBA52215915119FFB51791F797C14B097C/) | Date and money box, toolbar, energy | 4 to 8%, depending on the screen |
| [Startup Company](https://store.steampowered.com/app/606800/) | Top bar, product cards, menu buttons | about 9% |

[Game Dev Story](https://store.steampowered.com/app/1847240/) is the exception at about 25%, but it uses two solid bands and leaves the room between them clean.

Three habits are worth copying. **Everything touches an edge**, so the middle stays free. **Extra things appear only when needed**: Stardew shows health only in dangerous places or when you are hurt ([Stardew Wiki†](https://stardewvalleywiki.com/health)), and Game Dev Tycoon's project box turns almost see-through when there is no project. **Lists live behind a key**: Stardew keeps quests in a journal ([Stardew Wiki†](https://stardewvalleywiki.com/Quests)) and its map in a menu ([Stardew Wiki†](https://stardewvalleywiki.com/Player_Menu)).

Players do not all agree. One asked for Stardew's display to be [invisible when not needed](https://steamcommunity.com/app/413150/discussions/0/2844543519791761634/), while a well-known mod [adds more small icons](https://github.com/tqdv/UIInfoSuite2). So the automatic setting needs an "always show" choice beside it.

## Studies support useful information, not emptiness

| Finding | How sure? | What it means for us |
|---|---|---|
| Changing what the display said mattered only when it helped the main task. Changing size or colour had no clear effect ([Caroux 2023†](https://econpapers.repec.org/RePEc:taf:tbitxx:v:42:y:2023:i:10:p:1466-1486)). | Studied, in action games | Remove what isn't needed. Shrinking everything is not enough. |
| Players accepted on-screen panels if the right information came at the right moment ([Jørgensen 2011](https://www.gamedeveloper.com/design/the-user-interface-continuum-a-study-of-player-preference)). | Studied, through interviews; included The Sims 2 | Timing matters most. |
| Players escaped danger in time 76% of the time when health was a number and 46 to 47% when it was a bar, yet liked the bar more ([Peacocke 2018](https://www.yorku.ca/mack/ec2018.pdf)). | Studied, 24 people, a shooter | Show money and project progress as numbers. |
| People who followed a corner map later walked about three times as far without it as people given landmark directions ([Khan and Rahman](https://cs.brown.edu/~nkhan6/docs/khan_rahman_ijhci17.pdf)). | Studied, 34 people, a 3D city, a map with a marked route | Teach the town with signs and landmarks. |
| Other experiments found no lasting harm from navigation help ([Johanson 2017†](https://www.aminer.org/pub/5a260c4c17c44a4ba8a27b67/the-effects-of-navigation-assistance-on-spatial-learning-and-performance-in-a)). | Studied | A map isn't bad. Ours is just too big to keep open. |

**No experiment on cosy or business games was found**, and none that gives a "correct" amount of screen to cover. Our target of about 5% comes from the games above, not from science.

## The new layout: quiet corners and a phone that speaks up

*Everything in this section is our choice, based on the evidence above.*

```
+--------------------------------------------------+
|                 (goal line,          [ Mon 28    |
|                  only on change)      11:00 am   |
|                                       $40,000 ]  |
|                                                  |
|                   THE WORLD                      |
|                                                  |
|                                                  |
| [Project 71%]     [E talk to Bea]  [Focus] [Q]   |
+--------------------------------------------------+
```

| Part | Decision | Size and rule |
|---|---|---|
| Date, time, money | **Always.** Join them in one slimmer bank card. | Top right, about 104 x 32. Money is the only large text. Keep the weekday, because Fridays bring bills. The company name and "tomorrow" amount move to the phone. |
| Phone button | **Always.** A small icon with a dot for news. | Bottom right, 18 x 18. It replaces "Today 0/3". |
| Money outlook | **Only when it is bad.** | Under the card: "$300 short on Friday" or "Money for 2 weeks". It stays until fixed. "Making a profit" moves to the phone. |
| Project | **Only at work**, while an app is being made. | Bottom left, about 118 x 18: name, percent and a thin bar. In town, show one message when it is ready. |
| Focus | **While coding or resting, or when below half.** | A wave of about 60 x 14 beside the phone. Add the word "Tired" or "Burnt out" when low. |
| Goal | **On change, for about 5 seconds.** | One line at the top centre, then only in the phone. Exception: it stays until the first launch, so new players are not lost. |
| Bugs | **Only when there are some.** | A small count above the project. Red from six, as now. |
| Hints | **Only beside something you can use.** | Keep "E: talk to Bea". Show teaching hints only during the first days. |
| Map | **Off the main screen.** | Opens with a key, nearly full screen. |

By our sums, that is **2.8% while walking, 5.1% with a project and focus showing, and about 6% with a hint as well**.

**The map.** The town is 1440 x 1000. At a quarter of its real size it becomes 360 x 250, which fits our screen neatly and is four times larger each way than today's map. Show place names, people, open shops, today's goal and the "ideas found" count, and stop the clock while it is open. M is the natural key, but **M mutes the sound today**. Leave mute in the pause menu, which already has it. For players who miss the corner map, add a setting for a 60 x 42 version (1.9%), off by default. That size is normal: 73% of the games in the map study used 3% or less ([Zagata 2023](https://www.mdpi.com/2220-9964/12/2/58)). It is too small for names, which is why it shouldn't be the main map.

**Messages.** Let the phone button do the talking. One short line slides out beside it, stays about 5 seconds, then waits in the phone. Show one at a time and join similar ones. Web and app guides use about 5 to 8 seconds ([Canva†](https://www.canva.dev/docs/apps/design-guidelines/toasts/), [Red Hat†](https://ux.redhat.com/patterns/alert/accessibility/)), but no standard for games was found. Xbox advises letting players [make timed messages last longer](https://learn.microsoft.com/en-us/gaming/accessibility/xbox-accessibility-guidelines/116).

**A professional look.** Use the same 8-pixel gap from every edge (it is 5 now), one plain dark panel style, and two text sizes. Save the neon edge for the one thing that needs action. This follows expert advice to use [few sizes and few colours](https://www.nngroup.com/articles/visual-hierarchy-ux-definition/), which was written for websites rather than games. Don't use a smaller font. Ours is 9 pixels tall, or 36 on a full 1080p screen, twice the [Xbox minimum for PC](https://docs.xbox.com/build/game-principles/accessibility/xag-deep-dives/xag-101-text-display). In our smallest window it only just passes. Use fewer words instead.

**Our own look.** Stardew has a wooden box, a toolbar and an energy bar. We have a bank card, a phone and a brain wave. A smaller screen makes those three easier to notice, so shrink them but don't replace them.

**One setting.** "Screen: automatic, always show, or hidden", starting on automatic. Even "hidden" should let money warnings through.

## Do the map first, then test with a new player

Work in this order: move the map to a key, remove the goal bar and long hints, join the date with the bank card, then make focus and the project come and go. The first two steps alone remove **about 11 of the 27 points**, and they are the two things the player noticed.

Before hiding anything, make sure the phone's Today page shows the goal, focus and money outlook, so one key answers everything. That page is nearly full, but moving "ideas found" to the map makes room.

Then test for hiding too much. Pause at a random moment and ask someone new three questions: how much money do you have, what should you do next, and is anything wrong? If they can't answer from the screen or with one key press, bring something back. Also ask them to find the bank and the beach without the corner map.

## Conclusion

The question for each box is not "is it small enough?" but "would it change what I do in the next minute?" The bank card passes. "Nothing waiting" and "Making a profit" don't. Use the same question for every new feature, because screens rarely fill up all at once; they fill up one useful-looking box at a time.

The exact sizes, seconds and the "below half" rule are starting points. The least certain choice is hiding the focus wave, because focus is a big part of this game. If testers get burnt out without seeing it coming, keep the wave on screen all the time. It costs less than 1%.
