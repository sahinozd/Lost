# Development and Gameplay Notes

Detailed implementation, gameplay, artwork and build notes for the modernized
game. See the [README](../README.md) for getting started.

Repository: https://github.com/sahinozd/Lost

## Project layout

- `Source\LostModern.Shared.csproj`: shared game code and embedded mazes.
- `Platforms\Android`, `Platforms\iOS` and `Platforms\DesktopGL`: platform hosts.
- `Content`: content pipeline and game assets; `Artwork`: artwork masters.
- `Tests`: shared gameplay and input tests.

The Windows Phone project and redundant copies of the old Android and iOS
projects were removed from this modernized copy after comparing their files
with the separate original. The shared project targets desktop and Android on
Windows; macOS also enables its iOS target.

## Status and data safety

- Android and desktop builds compile. Android device testing is in progress.
- iOS has not yet been built or tested on a Mac.
- Do not install a build over an existing Lost installation yet. The original
  app ID and XML save format are retained, but migration from Xamarin isolated
  storage and signing compatibility have not been verified. Installing a test
  build with the original identity could put existing progress at risk.
- Ads are not included. The playable characters, scenery, pickups, fireball,
  menus, and controls have initial refreshed fantasy artwork. Functional
  rendering masks and unused legacy images remain unchanged.
- Generated artwork masters are retained in `Artwork`.
- Launch and app icons use the Lost wizard, forest backdrop and gold/teal palette.
  Windows includes both a multi-resolution executable icon and the separate SDL
  window icon. Android has a dark legacy launch background and Android 12+ native
  splash artwork, with the same dark activity background during startup.
  iOS has matching icon assets and a dark launch storyboard; Mac/device validation
  is still required. Regenerate the branding on Windows with
  `.\Tools\RefreshBrandingArtwork.ps1` (PowerShell 7).
- The main menu has an optional, replayable tutorial. Practice does not change
  coins or level progress. Finishing it and choosing Play Level 1 grants one
  starter fireball once per save without reducing existing fireballs.
- Fireball pickups can be collected without a capacity limit. The old magic
  capacity upgrade is no longer offered; its saved value and coins are retained.
- Fired fireballs have a white-hot moving core, turbulent gas tail, glowing embers
  and a short launch flash, rather than repeated upright flame stamps and stars.
  Impacts expand and fade. The same effect is used in tutorial practice. Flight and impact run in
  updates, independently of rendering. A narrow, stepped hitbox stops the shot
  at the first wall or ghost; ordinary walls become walkable immediately, and
  ghosts are banished immediately. The indestructible outer boundary remains.
- Nearby creatures give a visual and directional audio warning. Orange ghosts
  pursue the wizard more often than purple ghosts; white ghosts roam.
  Diamonds collected near a ghost give 10 bonus coins, and every successful
  level clear gives 15 bonus coins. Unaffordable upgrade prices remain visible.
- Each maze has up to three optional friendly, pale-teal spirits placed on reachable, spaced-out
  paths away from existing pickups and new creature spawns. The same friendly-spirit
  artwork appears in the world, HUD and guide. Each rescue grants one fireball and a five-second
  path reveal. Rescuing all three grants 25 coins, an 18-second reveal, and an exit
  bearing (a compass direction, not a route through walls). The exit never requires
  rescuing the spirits.
- From level 2, cyan mirror wraiths shimmer with a displaced reflection and orbiting
  shards. Contact reverses keyboard/joystick movement for four seconds; it does not
  reverse firing, jumping, or menus. Additional contact cannot stack or refresh an
  active curse. Jump to dodge contact or banish the wraith with fire before it touches
  you. Rescuing a spirit cleanses an active curse. Later mazes can contain two wraiths.
- Zombies move twice as fast as ordinary ghosts and pursue the wizard. Levels 1-2
  contain one zombie; levels 3-9 and random mazes contain two. Cave bats move faster
  than ghosts with more erratic movement, appearing from level 3 and in random mazes.
  Bats can reverse and flee a nearby flying fireball, using only collision-safe paths.
  Both obey maze walls. Zombie contact costs eight seconds; bat contact costs five.
  Each attacks only once, then dissolves. Jumping dodges new contact; one fireball
  banishes either creature. Maze encounters use coin, time, darkness and
  movement-curse penalties rather than hearts.
- Every level and random maze has a reachable fire potion. Collect it for exactly
  30 real-time seconds of unlimited fireballs, even with no stored ammunition. Holding Fire,
  Space or Ctrl fires repeatedly during the boost, with at least 0.32 seconds
  between free shots even when pressing repeatedly; ordinary firing remains
  press-to-shoot. Stored fireballs are preserved and normal spending resumes at
  expiry. Expiration uses a monotonic clock, independent of frame updates; time
  continues while the game stalls or is backgrounded. A further potion refreshes
  to 30 seconds rather than stacking duration.
  The Fire button and HUD show the remaining free-fire time.
- Compact illustrated cards show coins, fireballs, remaining time, rescued spirits and
  creatures. Warnings stay at the screen edges, rewards share one toast, and the curse
  has its own countdown. Matching ornate Fire and Jump icons show ammunition and
  jump readiness. Menus use coordinated beveled buttons and pulsing focus brackets.
- Menus, the field guide, practice and the escape banner use gothic display
  lettering with coordinated buttons, controls and panels. Level selection
  and results have ornate maze cards and jeweled stars. Locked levels are
  labeled, and the record badge sits outside the results text. Regenerate this
  artwork on Windows with
  `.\Tools\RefreshGothicMenuArtwork.ps1` (PowerShell 7); the included Pirata One
  font and its license are in `Artwork\Fonts`.
- Banish creatures with fireballs for 5 coins. Banish another within 12 seconds for 10,
  then 15 coins per creature, capped at a three-times chain. Contact with a creature
  does not earn this reward. The third banishment also gives one stored fireball,
  once per chain. The creature star requires no creatures remaining.
- Coins from pickups, caches, spirit rescues and banishment chains remain in the
  run until the guardian is defeated. The HUD shows the saved bank and run coins
  separately. A white ghost takes run coins first, then saved coins. Clear the
  level to bank what remains; running out of time, losing the guardian fight,
  or leaving early forfeits it.
  Fireballs earned during a run are still kept.
- The main menu's illustrated, nine-page Field Guide covers every creature,
  pickup, clock, upgrade, control, chain reward and star goal. Previous/Next/Main
  buttons work with touch, mouse and keyboard menu selection. Floor tiles have
  fully opaque, matching opposite borders to remove the black tile raster.
  Regenerate the creature sprites, friendly spirit, fire potion, thermal fire atlas
  and repaired floor edges on Windows with `.\Tools\RefreshCreatureArtwork.ps1`.
  Add `-CreaturesOnly` to regenerate the ghost, zombie, bat and guardian sprites, or
  `-CharactersOnly` to include the wizard while leaving unrelated artwork alone.
  The wizard animation uses `Artwork\wizard-motion-master.png`;
  ordinary enemies use `Artwork\enemies-animation-master.png`.
  After regenerating creatures, run `.\Tools\RefreshGuardianArtwork.ps1` to
  rebuild all ten animated guardian designs, heart pickup and
  shaded, rune-inlaid hammer sprite. Its grip pivot and head offset match the
  rotating hammer collision geometry; the soft trail is decorative.
  The guardian sources are `Artwork\guardians-1-5-master.png` and
  `Artwork\guardians-6-10-master.png`, painted against the existing wizard and
  enemy references. Four authored key poses per guardian become sixteen frames
  with additional cloth, tentacle and wing motion. Transparent padding and
  consistent per-guardian scaling prevent clipping and frame-size flicker.
  Run `.\Tools\RefreshBossWeaponArtwork.ps1` to rebuild the twenty shaded weapon
  sprites from `Artwork\boss-weapons-master.png`.
- Each numbered level has its own original stereo composition, not a pitch-shifted
  copy. Melodies, harmony, tempo, meter and instrumentation vary between levels.
  Each 60-86 second score has contrasting phrases, percussion and quieter passages,
  plus a synchronized, harmonically matched pursuit layer that grows near ghosts.
  The existing 69-second celesta theme is now reserved for menus.
  Music fades in and crossfades over 1.5 seconds when a different theme is selected.
  Random mazes choose from the nine level themes without immediately repeating the
  last level theme, even after visiting a menu. Replaying a level without changing
  its theme keeps the current musical position instead of restarting the intro.
  Only the current and outgoing score pairs are retained; outgoing audio is disposed
  after the transition. Mute pauses both stems and transitions; volume settings apply
  to both sides of the crossfade. Forest ambience still follows the effects setting.
  Regenerate the menu and all nine level scores with `.\Tools\ComposeScore.ps1`,
  or just the level scores with `.\Tools\ComposeLevelScores.ps1`.

  | Level | Theme | Musical character |
  | --- | --- | --- |
  | 1 | Whispering Woods | Breath flute and harp, 96 BPM |
  | 2 | Moonlit Ruins | Wooden marimba and rolling arpeggios, 108 BPM |
  | 3 | Clockwork Crypt | Glass bells and ticking percussion, 112 BPM |
  | 4 | Lantern Waltz | Pizzicato strings in triple time, 102 BPM |
  | 5 | Hollow Chapel | Organ and choir-like tones, 80 BPM |
  | 6 | Spectral Chase | Driving staccato strings and drums, 124 BPM |
  | 7 | Frozen Echoes | Spacious bells in five-beat phrases, 86 BPM |
  | 8 | Witching Ritual | Low woodwind and frame-drum pulse, 108 BPM |
  | 9 | Homeward Shadows | Flute, bells and a layered finale, 100 BPM |
- Masonry levels use clearly bounded stone walls rather than spiky tree/rock
  clusters; forest levels retain trees. Runtime menu, tutorial, notification,
  and HUD text fits within its assigned bounds, including large coin balances.
- Drag the on-screen joystick to move along maze paths; releasing it stops the
  wizard. The Settings screen can turn haptic feedback on or off. Supported
  phones provide feedback for joystick direction changes, firing, and ghost contact.
- Jump with J on Windows or the Jump button on phones. A 0.65-second hop dodges
  new ghost contact while airborne, with a 1.6-second cooldown from takeoff.
  The wizard grows up to 25% at the apex and renders above scenery and creatures,
  while the shadow stays on the ground. A glow and message mark the first close
  call in each jump, without changing rewards or contact rules.
  Movement and wall collision stay on the ground: jumping does not cross walls,
  consume fireballs, or undo a ghost penalty already triggered before takeoff.
- On Windows, move with arrow keys or WASD, fire with Space or Ctrl, press J
  to jump, and Escape to go back. During gameplay Back/Escape ends the current run
  and returns directly to Main, without a pause/resume state. Abandoned run timers
  and walking audio stop. Android supports both legacy and predictive system Back;
  the native callback queues navigation on the game thread instead of finishing
  the activity. On Main, Back/Escape still exits (except on iOS).
  In menus, Up/Down selects a button with gold brackets;
  Enter or Space activates it. Gameplay requires releasing the fire key after
  entering a new screen, so menu activation cannot spend a fireball.
  Hold an arrow to repeat; selection wraps at the ends.
  The mouse remains optional, not required. In Settings, the minus and plus halves
  are individually selectable. Desktop gameplay shows keyboard hints instead of
  the large joystick. The fire button remains visible on every platform with a
  live shot-count badge (the free tutorial labels it "Practice").
  The tutorial also supports the keyboard.

## Suspense and optional treasure

- The leg-free wizard has a floating robe, flickering staff flame, walking sway
  and grounded shadow. Simplified, shaded ghost, zombie, bat and guardian sprites
  use distinct animation poses. Ghost colors remain distinct and revenants have an
  ember-colored tint. Characters render 25% larger while retaining their ground
  contact points; these visual changes do not alter collision or movement.
  The optional blue visited-path marker is half a tile wide and centered.
  Soft motes and a light edge vignette leave the center, HUD and controls clear,
  without camera shake or strobing.
- Levels 2-9 and random mazes contain one optional cursed cache. Its nearby hint
  explains the bargain before collection. Walk onto it for 25 coins and two stored
  fireballs, or walk around it or jump over it to decline. Opening starts a
  two-second red rune warning, then awakens an ashen revenant three to six path
  steps away. The rune emits light during the warning. If the wizard is within
  two cell widths of the rune, or a living creature occupies it, awakening waits
  until the area is clear. The reward and guardian happen only once per run.
- Revenants pursue more strongly and move faster than zombies. Contact costs
  eight seconds once, with no health bar. Jump avoids new contact, and one fireball
  banishes them. The exit and spirit quest never require opening the cache.
- Only random maze generation enables interior shortcuts. A 45-by-45 maze opens
  up to eleven connecting walls, preserving connectivity and the outer boundary.
  Numbered maze data and the generator's default behavior are unchanged.
  Creature spawns and movement must fit a complete path tile inside the actual
  maze dimensions, including the rectangular mazes in levels three and four.
- The exit glows and leads to a square guardian arena. The maze clock pauses on
  entry and the results time excludes the fight. Collect the initial floor ember
  for a battle-only fireball, face by moving, and press Fire for each shot.
  Hits drop more floor embers; if no ammunition, shot or pickup remains, a
  replacement appears after two seconds. Stored fireballs and the maze's
  unlimited-fire potion are not used. Each numbered level has its own guardian
  design and exactly three exclusive named signature attacks, not a shared
  rotation of recoloured projectiles. Guardians take four to six hits.
  Single, spread, twin, fan, curving and staggered patterns remain part of the
  signatures. Warning lanes show actual casting origins, including portals and
  delayed flank attacks; ground runes mark impacts before they become harmful.
  Returning, splitting, briefly homing and ricocheting weapons have different
  movement rules. Sonic and eclipse waves have visible safe gaps. Mines arm,
  then give another warning before proximity detonation; fire pools persist.
  All attack hazards respect jumping and brief post-hit invulnerability.
  Move aside or jump over them, and avoid the guardian. Three hits
  defeat the wizard, with brief invulnerability after each hit. Enemy and guardian
  hits visibly stagger and flash the wizard without changing movement or collision.
  At one heart, a collectible heart appears and restores one heart; another can
  appear if health later drops to one again. After a guardian defeat, Retry
  starts that guardian again with full health and fresh battle ammunition.
  The maze's time and creature progress remain, but coins already forfeited on
  defeat are not restored. Only victory clears the level and banks run coins.
  On victory all hazards disappear and combat freezes while the guardian flashes,
  breaks into spinning pieces of its own artwork and dissolves over two seconds
  before the results screen appears.
  Back still abandons the run.

  | Guardian | Three exclusive attacks |
  | --- | --- |
  | Gatekeeper (1) | Iron Key: accelerating keys; Falling Gate: falling teeth with an escape corridor; Chain Sweep: travelling, orbiting flails |
  | Veil Warden (2) | Mirror Scythes: counter-curving crescents; Looking-Glass Ambush: staggered portal crossfire; Veil Lances: parallel beams |
  | Nightwing (3) | Feather Knives: delayed knife fan; Echo Rings: expanding, gapped sonic waves; Hunting Bats: briefly tracking bat trio |
  | Grave Titan (4) | Grave Hammers: three spinning throws; Tombfall: staggered gravestone impacts; Fault Line: sequential ground ruptures |
  | Ember Revenant (5) | Cinder Spiral: rotating fire salvo; Returning Firebrand: boomerang axe; Pyre Seeds: lingering flame pools |
  | Hollow King (6) | Splintering Bone Wheel: radial bone fragments; Royal Lances: alternating side volleys; Soul Cage: converging skulls with an escape opening |
  | Bloodwing (7) | Blood Sickles: returning triple blades; Crimson Rain: falling blood lanes; Vampiric Flock: weaving flank attacks |
  | Storm Harbinger (8) | Thunder Columns: staggered vertical lightning; Ricochet Lightning: bouncing orbs; Rotating Storm Cross: four sweeping beams |
  | Dread Oracle (9) | Watchful Void Mines: proximity-fused mines; Seeking Eye: tracking then committed charge; Fractured Starfall: splitting stars |
  | Ashen King (random) | Meteor Crown: impacts plus radial shrapnel; Ashen Blades: alternating curved swords; Closing Eclipse: contracting ring with two rotating safe gaps |

  Ordinary startup opens the main menu.
- Clearing level nine briefly shows the earned stars and banks the normal
  rewards and record, then automatically plays a thirty-second 2.5D ending.
  The magician's last fireball shatters the Dread Oracle, freed spirits guide him
  through a portal out of the maze world, and the forest brightens as he reaches
  home. Perspective stone floors and walls, slow camera dolly/orbit moves,
  depth-sorted painted characters, spinning three-dimensional fragments,
  parallax foliage and dawn rays give the scene a near-3D cinematic feel.
  Character frames are blended in private render targets instead of snapping
  between poses, and camera moves use smooth easing with zero endpoint velocity
  and acceleration. Existing painted assets keep the movie in the game's style.
  Its graphics resources are released when leaving the movie.
  The ending fades out to Main automatically; tap, Space/Enter
  (after release), or Back/Escape can skip it. It does not play after defeat,
  other numbered levels or random mazes. Re-clearing level nine replays it.
- Each level introduces its own name and mood. The graveyard, chapel and ritual
  maze have landmarks on existing wall cells, with no change to collision. Up to
  two brief, harmless apparitions appear during a run. Results include opened
  cache coins on victory and show discoveries,
  with animated sparks and a time-based star reveal.
- All nine original level arrangements now include bowed low strings, drifting
  vowel textures, occasional dissonant glass harmonics, driving percussion and
  quieter sections. The pursuit layer has an audible base and rises as creatures
  approach, with a restrained minimum danger intensity during the
  last 30 seconds. Bells, door creaks and beast growls give quiet directional warnings
  no more often than every nine seconds. Dungeon ambience and a heartbeat follow the effects
  setting, and stop when leaving gameplay or muting audio.
- The bell and door recordings, beast growl and dungeon soundscape are CC0 assets, not
  project-owned music. See [Third-Party Notices](../THIRD_PARTY_NOTICES.md) for
  their creators, sources and conversion details.
- The illustrated Field Guide includes the cache, rune, revenant, audio cues,
  alternate routes and guardian encounter.

Regenerate the original synthetic effects with `.\Tools\ComposeHorrorAudio.ps1`, and the
nine score/stem pairs with `.\Tools\ComposeLevelScores.ps1` (PowerShell 7).
The game now uses the CC0 bell, door and dungeon files instead of the generated
creature voices, relic cue and room loop. The generator does not overwrite them.
Run `.\Tools\ComposeHorrorAudio.ps1 -ValidateOnly` to check all 25 generated WAVs:
PCM at 22,050 Hz, 16-bit samples, synchronized score/stem lengths, non-silent RMS,
peak amplitude below 0.80, zero loop endpoints, and quiet sections below 75% of
the louder phrase's RMS.

## Build

Open `LostModern.slnx` in Visual Studio 2026. The desktop launch profile is in
`LostModern.slnLaunch`; Android is a separate launch profile.
`LostModern.iOS.slnx` contains the iOS host for building on a Mac, keeping the
Windows solution build and inspections free of unavailable iOS workloads.

The projects use .NET 11 (SDK 11.0.101) and MonoGame 3.8.6.1. Install the .NET Android workload
and Android SDK for Android builds. On a Mac, install the .NET iOS workload and
the matching Xcode version for iOS builds; the multi-targeted shared project also
requires the Android workload. The `Georgia` font (regular and bold) must be installed
on the machine building the content; it is not redistributed here.
The solution's default build includes desktop and Android; build the iOS
project explicitly on a Mac. Set `ANDROID_HOME` and `JAVA_HOME` if the Android
SDK and JDK are installed outside their standard locations.
The .NET 11 Android host requires JDK 21 or newer, Android API 37 SDK tools,
and Android 7.0/API 24 or newer on devices. The minimum device version is raised
from API 21 because the .NET 11 workload no longer supports it.

Restore the content builder before building a single platform project:

```powershell
dotnet restore .\Content\Content.csproj
dotnet build .\LostModern.slnx
dotnet build .\Platforms\Android\LostModern.Android.csproj
dotnet build .\Platforms\DesktopGL\LostModern.DesktopGL.csproj
dotnet test .\Tests\Lost.Tests.csproj
```

Coding style is defined in `.editorconfig`: file-scoped namespaces, explicit
constructors instead of primary constructors, four-space indentation, braces
for control flow, and sorted imports. These match the conventions reviewed in
LogicAppsStandard.Testing and Integration Accelerator.

Verify the enforced style without changing files:

```powershell
dotnet format .\LostModern.slnx --no-restore --verify-no-changes --diagnostics IDE0005 IDE0011 IDE0161 IDE0007 --severity info
dotnet format whitespace .\LostModern.slnx --no-restore --verify-no-changes
```

ReSharper C# inspections must cover both `net11.0` and `net11.0-android`,
since mobile-only code is conditionally compiled. Limit InspectCode to
`**\*.cs`; MonoGame's content pipeline, not ReSharper's C++ analyzer, validates
the HLSL shaders. Non-warning suggestions are not treated as build failures.

For Windows, run `dotnet run --project .\Platforms\DesktopGL\LostModern.DesktopGL.csproj`.
Use the iOS project on a Mac to build and test for iPhone or iPad. A real iOS
device also requires suitable Apple signing credentials.

For isolated Android testing, use a distinct application ID and embed assemblies:

```powershell
dotnet build .\Platforms\Android\LostModern.Android.csproj -p:ApplicationId=com.sahinozdemir.lost.modernizedtest -p:EmbedAssembliesIntoApk=true
```

Earlier modernized builds were deployed to the isolated Android test app.
The .NET 11 builds still need Android device playtesting after installation.
iOS and saved-game migration remain unverified.
A successful build alone does not establish that device controls, rendering,
audio balance, or saved-game migration work.

The Jump artwork master is retained in `Artwork\JumpButtonMaster.png`.
On Windows with PowerShell 7, `.\Tools\RefreshUiArtwork.ps1` reproducibly resizes
the icon and renders the coordinated menu buttons and nine-slice HUD panel.
