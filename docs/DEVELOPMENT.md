# Development Guide

See the [README](../README.md) for the game overview, controls and platform setup.

## Build and Validate

The projects use the SDK in [global.json](../global.json) and MonoGame 3.8.6.1.
The Windows solution includes desktop and Android. The shared project also
targets iOS on macOS.

Requirements: .NET Android workload, Android API 37 SDK, JDK 21 or newer, and
Georgia regular/bold fonts for content compilation. On a Mac, add the .NET iOS
workload and matching Xcode. Set `JAVA_HOME` and `ANDROID_HOME` as needed.

```powershell
dotnet restore .\Content\Content.csproj
dotnet build .\LostModern.slnx
dotnet test .\Tests\Lost.Tests.csproj
dotnet run --project .\Platforms\DesktopGL\LostModern.DesktopGL.csproj
```

For isolated Android testing on Android 7.0 / API 24 or newer:

```powershell
dotnet build .\Platforms\Android\LostModern.Android.csproj -p:ApplicationId=com.sahinozdemir.lost.modernizedtest -p:EmbedAssembliesIntoApk=true
```

Use [LostModern.iOS.slnx](../LostModern.iOS.slnx) for iOS builds on a Mac.
Real devices require Apple signing credentials.

### Code Style

Follow [.editorconfig](../.editorconfig): file-scoped namespaces, explicit
constructors, braces and four-space indentation.

```powershell
dotnet format .\LostModern.slnx --no-restore --verify-no-changes --diagnostics IDE0005 IDE0011 IDE0161 IDE0007 --severity info
dotnet format whitespace .\LostModern.slnx --no-restore --verify-no-changes
```

ReSharper C# inspections should cover `net11.0` and `net11.0-android`.
Limit InspectCode to `**\*.cs`; the content pipeline validates HLSL shaders.

### Platform Checks

- Windows: build, keyboard navigation, gameplay and ending preview.
- Android: build, install and launch on the A059 test phone. Validate touch,
  audio, backgrounding and the ending during device playtests.
- iOS: Mac build and device testing required.

Report the commands and devices actually tested. A build does not replace a
device playtest. Keep development installs in the isolated test package.

## Gameplay Rules

### Mazes and Movement

- Nine numbered mazes and generated random mazes lead to guardian encounters.
- The timer runs in the maze and pauses during its guardian fight.
- Random mazes include looping corridors; outer boundaries are indestructible.
- Jump lasts 0.65 seconds with a 1.6-second cooldown from takeoff. It avoids new
  creature contact and guardian attacks, but does not cross walls or undo hits.
- Back/Escape ends the run and returns to Main. On Main it exits, except on iOS.
- Windows menus support Up/Down and Enter/Space. Gameplay requires releasing
  the fire key after entering a screen.
- The optional tutorial does not change coins or progress. Choosing Play Level 1
  after practice grants one starter fireball once per save.

### Fireballs, Treasure and Progress

- A maze fireball banishes a creature or breaks an ordinary wall.
  Stored fireballs have no capacity limit.
- Fire potions grant 30 real-time seconds of free shots, including at zero
  ammunition. Holding Fire repeats with at least 0.32 seconds between shots.
  Duration continues while backgrounded; another potion refreshes it.
- Each friendly spirit gives one fireball, a five-second reveal and curse
  cleansing. Rescuing all three gives 25 coins, an 18-second reveal and an exit
  bearing. Rescues are optional.
- Coins are worth 5; diamonds are worth 15, with 10 extra near a creature.
- Banishments within 12 seconds earn 5, 10, then 15 coins per creature.
  The third also grants one fireball, once per chain.
- Levels 2-9 and random mazes offer a cursed cache: 25 coins and two fireballs,
  followed by a two-second warning before a revenant awakens. Awakening waits
  while the rune is occupied or the wizard is too close. Jump over or avoid the
  cache to decline.
- Run coins are banked only after guardian victory. Failure or leaving forfeits
  them. Earned stored fireballs are kept.
- Clearing a level grants 15 coins. Stars reward clearing it, using no more than
  half the maze time, and leaving no creatures remaining.
- Upgrades improve movement speed, sight, ambient light and visited-path markings.

### Creatures

| Creature | Behavior and contact penalty |
| --- | --- |
| White ghost | Roams; takes up to 25 coins, using run coins first |
| Orange ghost | Pursues; costs 15 seconds |
| Purple ghost | Darkens the maze for 10 seconds |
| Mirror wraith | Reverses movement for four seconds; curses do not stack |
| Zombie | Pursues at twice ghost speed; costs eight seconds |
| Cave bat | Erratic flight and fireball evasion; costs five seconds |
| Cache revenant | Fast pursuit; costs eight seconds |

Creatures respect maze walls and attack once before dissolving. A fireball
banishes them. Maze penalties affect time, coins, light and movement, not hearts.
Levels 1-2 have one zombie; later and random mazes have two. Wraiths appear from
level 2 and bats from level 3.

## Guardians

Each guardian has three exclusive signatures with varied volley patterns.
Warning lanes show firing origins and paths; runes mark ground impacts.
Returning, splitting, tracking and ricocheting weapons require different dodges.
Sonic and eclipse rings have safe gaps. Mines warn again before detonation.

| Guardian | Signature attacks |
| --- | --- |
| Gatekeeper (1) | Iron Key; Falling Gate; Chain Sweep |
| Veil Warden (2) | Mirror Scythes; Looking-Glass Ambush; Veil Lances |
| Nightwing (3) | Feather Knives; Echo Rings; Hunting Bats |
| Grave Titan (4) | Grave Hammers; Tombfall; Fault Line |
| Ember Revenant (5) | Cinder Spiral; Returning Firebrand; Pyre Seeds |
| Hollow King (6) | Splintering Bone Wheel; Royal Lances; Soul Cage |
| Bloodwing (7) | Blood Sickles; Crimson Rain; Vampiric Flock |
| Storm Harbinger (8) | Thunder Columns; Ricochet Lightning; Rotating Storm Cross |
| Dread Oracle (9) | Watchful Void Mines; The Seeking Eye; Fractured Starfall |
| Ashen King (random) | Meteor Crown; Ashen Blades; Closing Eclipse |

- Guardians take four to six hits. The wizard has three hearts and brief
  invulnerability after damage.
- Collect floor embers for battle-only ammunition. Hits drop embers; if ammo,
  shots and pickups run out, a replacement appears after two seconds.
- Stored fireballs and fire potions do not apply in arenas.
- At one heart, a collectible heart appears and restores one heart.
- Jump avoids all attacks while airborne. Visible hit reactions do not change
  gameplay position or movement.
- Retry after defeat restarts the same guardian with fresh health and battle
  ammunition. Forfeited coins are not restored.
- Victory clears hazards and shatters the guardian over two seconds.

### Ending

A successful level nine clear saves rewards, stars and the record, then plays a
30-second cinematic: the final spell destroys the Dread Oracle, spirits guide
the magician through a portal, and he emerges from the maze world into a
dawn-lit forest. It returns to Main automatically.

The scene combines perspective walls and floors, smooth camera moves,
depth-sorted painted characters, blended animation frames and parallax foliage.
Private graphics resources are disposed when the movie closes.
Tap, Space/Enter after release, or Back/Escape skips it. Re-clearing level nine
replays it; other levels and defeats do not.

## Artwork and Audio

Run generators from the repository root with PowerShell 7 on Windows.
Sources are in [Artwork](../Artwork); outputs are in [Content/Assets](../Content/Assets).
Preserve the shaded, painted character style and transparent sprite padding.

| Command | Output |
| --- | --- |
| `.\Tools\RefreshBrandingArtwork.ps1` | App icons and launch artwork |
| `.\Tools\RefreshUiArtwork.ps1` | Jump icon and interface assets |
| `.\Tools\RefreshGothicMenuArtwork.ps1` | Gothic menus, buttons, panels and labels |
| `.\Tools\RefreshCreatureArtwork.ps1` | Characters, pickups, fire effects and floor edges |
| `.\Tools\RefreshGuardianArtwork.ps1` | Ten guardian sheets, heart pickup and hammer |
| `.\Tools\RefreshBossWeaponArtwork.ps1` | Twenty-weapon atlas |
| `.\Tools\ComposeScore.ps1` | Menu and level scores |
| `.\Tools\ComposeLevelScores.ps1` | Nine level score/pursuit pairs |
| `.\Tools\ComposeHorrorAudio.ps1` | Synthetic sound effects |

For character-only regeneration, use `-CharactersOnly` with
`RefreshCreatureArtwork.ps1`, then run `RefreshGuardianArtwork.ps1` for the
guardian sheets. Wizard poses use `wizard-motion-master.png`, creatures use
`enemies-animation-master.png`, and guardians use `guardians-1-5-master.png` and
`guardians-6-10-master.png`. Guardian sheets contain sixteen frames from four
painted key poses; the weapon atlas uses `boss-weapons-master.png`.

Each level has its own score and synchronized pursuit layer. Music crossfades
over 1.5 seconds; random mazes select a theme without immediate repetition.
Directional bells, creaks, growls, ambience and heartbeat follow the effects
setting. See [Third-Party Notices](../THIRD_PARTY_NOTICES.md) for recording and
font credits.

Validate generated audio with:

```powershell
.\Tools\ComposeHorrorAudio.ps1 -ValidateOnly
```

This checks WAV format, synchronized lengths, non-silent audio, peak levels and
loop endpoints. Playtest audio balance on the target device.
