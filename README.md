[README.md](https://github.com/user-attachments/files/35903166/README.md)
# Entilement Game (MonoGame)

2D tile game on **MonoGame 3.8.5, DirectX 12 target (`WindowsDX12`)** - the route Microsoft documents for GDK-compatible
PC games (Microsoft Store / PC Game Pass) that can later move to Xbox consoles.

Open `EntilementGame.slnx` in Visual Studio, make sure **EntilementGame** (not .Core) is the startup project, and press F5.
Needs the **.NET 9 SDK or later**.

## Layout

| Project | Purpose | May reference |
|---|---|---|
| `src/EntilementGame.Core` | Game state and rules: tiles, deck, board, camera math. No MonoGame types. `net8.0` + AOT analyzers on. | nothing |
| `src/EntilementGame` | MonoGame shell: window, input, rendering. | Core |

Rule of thumb: **if it decides what happens, it goes in Core; if it decides how it looks or how input is read, it goes in the app.**

## Where things go

- Deck: 120 tiles = 60 white + 60 black, each colour being 4 sets of 1-13, 4 X, 4 ? (see `DeckRecipe`; `Colors = 1` gives a 60-tile white-only deck)
- New tile kind or deck contents: `Core/Tiles` (`TileKind`, `DeckRecipe`) + colours in `Rendering/RenderTheme.cs`
- New square type (premiums etc.): `Core/Boards/Square.cs` (`SquareKind`) + draw it in `GameRenderer.DrawBoard`
- Turns, hands, scoring: new classes in `Core/Gameplay`, owned by `GameSession`
- Drawing: `Rendering/GameRenderer.cs` (one `DrawCard` draws a tile on the board, in the deck and in flight)
- Guess symbols that follow the mouse around the focus tile: `Rendering/GuessHints.cs` (dead zone, speed and slide distance are constants at the top)
- HUD positions (deck panel, where drawn tiles fly from): `Rendering/HudLayout.cs`
- Tile flight/flip animation: `Rendering/TileAnimator.cs`
- Input (mouse/keys now; add gamepad here for Xbox): `Input/InputController.cs`
- Wiring, window handling and pause: `EntilementApp.cs`
- Game name / version / developer on the start screen: `<Version>` and `<Company>` in `EntilementGame.csproj` (read by `GameInfo.cs`)

### Menus (`UI/`)

- `GameFlow.cs` - the menu rules: what New Game / Settings / Exit do and which question is asked first. Start here to change the flow.
- Screens: `MainMenuScreen` (start screen, Esc in game), `SettingsScreen` (a list of buttons, one per settings area),
  `GameOptionsScreen` (Settings > Game Options), `ColorSchemeScreen` (Settings > Color Scheme), `ConfirmDialog` (any Yes/No question).
- Game options (board size, Easy / Hard deck, diagnostics) live in `Settings/PlayerOptions.cs` and are saved to
  `%LocalAppData%\Entilement\options.txt` (`Settings/OptionsStore.cs`). Board size and difficulty apply to the next new game.
  The Easy / Hard decks are `DeckRecipe.Easy` / `DeckRecipe.Hard` in Core. A settings row with < value > arrows is `UI/OptionRow.cs`.
- New settings area: write its screen, add an `Open...` method to `GameFlow`, and one `AddButton` line in `SettingsScreen`.
  A new screen derives from `Screen`, builds its `Button`s in the constructor, and is opened with `ScreenManager.Push`.
- Screens are laid out on a fixed 1280 x 800 canvas that is scaled to the window (`UiCanvas`), so positions are plain numbers.
- Any open screen pauses the game (`Screen.PausesGame`); `EntilementApp.SetPaused` is the place for pausing music later.

### Sound

- Code plays named cues: `_sounds.Play(SoundCue.TileLand)`. The cues are listed in `Audio/SoundCue.cs`;
  file prefix, volume, pitch variation and repeat gap per cue are in `Audio/SoundBank.cs`.
- WAVs go in `src/EntilementGame/Assets/Sounds/`, grouped in subfolders (`Tiles/`, `Guesses/`, `Game/`, `UI/`) if you like:
  every subfolder is searched. Every file whose name starts with a cue's prefix is a variation
  (`tile_place_01.wav`, `tile_place_02.wav`, ...). A cue with no file is silent. The full list of sounds, and when each
  one plays, is `Assets/Sounds/SOUNDS.md`. Keep masters outside `Assets/` (everything in it ships).
- Sounds tied to animations (a tile landing) are scheduled on the game clock (`Audio/SoundSchedule.cs`), so they stay in
  step with what's on screen and wait while the game is paused.
- `ISoundPlayer.PitchShift` raises the pitch of everything a little (for the planned pressure mode).
- Output is XAudio2, called directly (`Audio/XAudio2Device.cs`): MonoGame 3.8.5's own SoundEffect crashed the process on
  start-up on the DX12 target. Only that class would change to swap the engine.

### Arrow tiles

- `TileKind.Arrow` with `Tile.Arrows` (`ArrowDirections`: Up / Down / Left / Right, or All for the 4-way arrow).
  Easy has 2 of each arrow (10), Hard 1 of each (5): `DeckRecipe.ArrowsOfEach`.
- Rules (in `GameSession.TryGuess`): an arrow isn't judged right or wrong. Its placement first encloses tiles as usual
  (they count and turn face down), then it destroys every tile within `GameOptions.ArrowReach` (3) squares in each
  direction it points, the focus tile and face-down tiles included, and frees the player from a lock. The streak is unchanged.
- A tile that was ever enclosed stays out of play, even if an arrow clears space next to it.
- Chain reactions: an arrow destroyed by another arrow fires too, from where it was (it can destroy the arrow that
  set it off). `DestroyedTile.Distance` keeps counting along the chain, so the pop wave carries on outward.
- Every game starts on a 4-way arrow in the middle (`GameOptions.StartWithArrow`): an extra tile, not taken from the
  deck, in a random colour.
- Every side of an arrow tile is free (`GuessOutcome.Free`): a tile placed next to an arrow (the starting arrow, or any
  arrow in play) isn't judged, counts as correct (+1 streak), and the focus stays on the arrow. Those sides show a green
  tick instead of the guess symbols. A drawn arrow placed next to an arrow still fires.
- Shown by `EntilementApp.ShowDestroyedTiles`: each destroyed tile shrinks, swells and pops (`TileAnimator.StartDestroy`)
  into pieces of its own colours (`ConfettiStyle.Shatter`), nearest the arrow first. Sounds: `arrow_fire`, `tile_destroy`.

### Scoring

- All the numbers are in `ScoreRules` (`Core/Gameplay/Scoring.cs`); `GameOptions.Scoring` can swap in other rules
  (e.g. for a pressure mode). `ScoreKeeper` counts; `GameSession.ScoreGuess` decides what each placement earns.
- Points earned during a streak go into a pot. The multiplier starts at x1.0, grows +0.1 each time the streak grows
  and +1.0 for each tile enclosed. A wrong guess banks the pot (pot x multiplier into the score), then costs -10.
  The game ending banks whatever is in the pot.
- Placement (not locked) +2, enclosure +10, destroyed tile +1, a tile on the board's outer edge +100 (not on the move
  that loses the game). `ScoreRules.FloorAtZero` stops the score going negative (off by default).
- Shown: the deck panel (score counting up, streak + multiplier, the pot "In play N = what it banks at") and floating
  pop-ups on the board (`Rendering/Effects/ScorePopups.cs`), both held back until the tile lands.
- End of game: `ScoreKeeper.Breakdown()` gives each line (count and points at face value), what the streak multipliers
  added, and the biggest bank; the lines always add up to the score. `Rendering/ResultsPanel.cs` shows it once the last
  move has played out: rows slide in, the total counts up, then the personal best (a "NEW BEST!" with a confetti burst
  and the `new_best` sound). Bests are kept per board size and difficulty in `%LocalAppData%\Entilement\bests.txt`
  (`Settings/BestScores.cs`); the setup is fixed when the game starts, so changing options mid-game doesn't move it.

### X tiles

- Rules (`GameSession.BecomeX`): an X takes the colour of the tile it's placed next to. Left / right it stays an X
  (always a correct guess). Above it becomes the next number up (13 wraps to 1), below the next number down
  (1 wraps to 13): correct, except a wrap is `GuessOutcome.Placed` (the game chose it: free, streak unchanged).
  Above / below a tile with no number it gets a random 1-13, also `Placed`. Next to an arrow it's free like any tile.
- Show: the X flies in as an X and flips into its new face on landing (`TileAnimator.StartMorph`); a changed tile keeps
  a small x in its corner (`Tile.WasX`). Sound: `x_change`.

### The ? lottery wheel

- Rules (Core): drawing a ? places it and starts a `QuestionSpin` (`GameSession.PendingSpin`). The prize is drawn at once
  from the game's random numbers; the slices are 1-13, X and the 4-way arrow, in the ?'s colour (`QuestionSpin.SlicesFor`).
  The game waits until `GameSession.ResolveSpin()`: then the ? becomes the prize and the guess is judged against it, as if
  the prize had been drawn (a 4-way prize fires). A ? dealt as the starting tile spins too, with nothing to judge.
- Show (`Wheel/LotteryWheel.cs`): appears over the dimmed board, twitches while the GO button pulses, takes off in the
  direction it was moving when GO is pressed (click, Space or Enter), slows onto the prize, pops the other slices, and
  slides the prize onto the ?'s square. Timings and sizes are the constants at the top of that file.
- Sounds: `wheel_open`, `wheel_go`, `wheel_tick`, `wheel_land`, `wheel_pop`.

### Effects

- `Rendering/Effects/ParticleSystem.cs` moves and draws small flat particles (pooled, no allocations while running).
  The game has one on the board (`_boardEffects` in `EntilementApp`): it moves with pan / zoom and pauses with the game.
- `Rendering/Effects/Confetti.cs`: `Confetti.Burst(system, position, style, delay)`. Every number that shapes the look
  (count, speed, spread, gravity, drag, life, size, spin, tumble, sway, colours) is in `ConfettiStyle`; presets are
  `ConfettiStyle.Pop` (one tile) and `ConfettiStyle.Celebration` (big). Make variants with `ConfettiStyle.Pop with { Count = 80 }`.
- Fired now when a tile is enclosed and turns face down (`TurnDownIfEnclosed`), timed to the middle of its flip.

### Colours

- Every colour is a property in `Rendering/RenderTheme.cs`. Listing it in `Rendering/ThemeColors.cs` (one line) makes it editable in Settings > Color Scheme
  and saved. Delete the line to hide a colour from that screen.
- Colours with a pointer line on the tile / board pictures are the callout tables at the top of `UI/ColorSchemeScreen.cs`;
  all other listed colours go in the "Other colours" column automatically.
- Saved per player in `%LocalAppData%\Entilement\colors.txt` (`Settings/ThemeStore.cs`); delete the file to get the defaults back.
- The colour picker is the Windows colour dialog (`Settings/WindowsColorPicker.cs`) behind the `IColorPicker` interface;
  consoles will need an in-game picker that implements the same interface.

## How it plays

- One tile from the deck starts in the middle of the board and is the **focus**.
- Click an empty square next to the focus to guess what the NEXT deck tile will be: **left = black, right = white,
  above = higher, below = lower** (than the focus tile).
- **Correct:** the tile stays and becomes the new focus. Move the mouse over any tile with a free side to make it the focus instead.
- **Wrong:** the tile is still placed, but you are **locked** to the focus tile (red ring) and must guess again around it
  until you are right. If its four sides fill up you are **trapped** and the game ends. The game also ends when the deck is empty.
- Rules live in `Core/Gameplay/Guess.cs` (`GuessRules`) and `GameSession.cs`. Unconfirmed assumptions are noted in `GuessRules`
  (ties and X/? tiles count as wrong for higher/lower).

## Controls

Hover a tile to focus it (sides that can't be guessed show a red bar), click a side of it to guess, N new game, mouse wheel zoom (at cursor), drag or middle-drag to pan,
Home fits the board, Esc opens the menu (and goes back one step in menus), F11 fullscreen, F3 shows or hides fps stats.

## Notes for the Xbox port

- Consoles compile the whole program NativeAOT: avoid reflection, runtime code generation and reflection-based serializers
  (JSON/XML). Core already has `IsAotCompatible` on; test the app with `<PublishAot>true</PublishAot>` + `dotnet publish` when you can.
- LINQ and per-frame allocations hurt on console (slower GC): the render path avoids them.
- Treat saves and achievements as asynchronous when they are added.
- There is no content pipeline yet: shapes are generated in code and text uses PNG atlases in `Assets/` (see `GlyphFont`).
  Add `MonoGame.Content.Builder.Task` and a `Content.mgcb` when real art arrives.
- Not done yet: GDK `MicrosoftGame.config`, MSIXVC packaging, XBOX GDK.NET services, and console access (needs ID@Xbox).

## Third-party

`Assets/font_*.png|txt` are glyph atlases rendered from DejaVu Sans / DejaVu Sans Bold (free fonts that allow embedding
and redistribution; check the DejaVu license text before shipping and include it with the game).
