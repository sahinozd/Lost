# Lost!

[![Ko-fi](https://img.shields.io/badge/Support%20me%20on-Ko--fi-FF5E5B?logo=ko-fi&logoColor=white)](https://ko-fi.com/sahinozd)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4)](https://dotnet.microsoft.com/)

<img src="Artwork/AppIconMaster.png" alt="Lost wizard icon" width="128">

**Find the exit. Outsmart the creatures. Don't let the darkness catch you.**

Lost is a spooky labyrinth game built with [MonoGame](https://monogame.net/).
Guide a wizard through haunted mazes, collect treasures, rescue friendly spirits,
and fight your way out with fireballs.

Originally created for Android, iOS and Windows Phone, this renewed version
targets **Windows and Android**, with an **iOS host awaiting Mac validation**.
Windows Phone is no longer supported.

Repository: [sahinozd/Lost](https://github.com/sahinozd/Lost)

## Table of Contents

- [The Game](#the-game)
- [Controls](#controls)
- [Platform Status](#platform-status)
- [Getting Started](#getting-started)
- [Project Layout](#project-layout)
- [Development](#development)
- [Known Limitations](#known-limitations)
- [Licensing](#licensing)
- [Contributing](#contributing)
- [Support](#support)

## The Game

- **Nine handcrafted levels and random mazes** with darkness, treasure and
  timed escapes.
- **Ghosts, mirror wraiths, zombies and cave bats.** Different creatures pursue,
  penalize or confuse you; bats can turn away from fireballs and mirror wraiths
  briefly reverse movement.
- **Fireballs and dodge jumps.** Banish creatures, dissolve ordinary walls,
  chain banishments for bonus coins and a fireball, or jump to avoid new contact. The wizard
  rises above walls and creatures visually, with close-call feedback.
- **An unlimited-fire potion** grants exactly 30 real-time seconds of free shots,
  without spending stored ammunition.
- **Optional spirit rescues** reward exploration with fireballs, temporary
  path reveals, coins and an exit bearing.
- **Cursed treasure caches** offer coins and ammunition, but awaken an ember-tinted
  revenant after a visible warning. Leave the cache alone, or jump over it, to decline.
- **More route choices in random mazes**, with a few looping corridors for escaping pursuers.
- **Distinct places and fleeting apparitions**, from a forgotten graveyard to a
  hollow chapel. The sightings are harmless and never block the maze.
- **An escape celebration and discovery summary** show the spirits and cache found.
- **Persistent upgrades and level progress**, an optional practice tutorial,
  and an illustrated Field Guide.
- **A distinct soundtrack for each level**, with crossfades and a pursuit layer
  that follows danger, driving percussion, unsettling harmonics, directional bells,
  creaks and growls, and a restrained heartbeat. Drifting enemies, warm staff light and subtle
  atmospheric motes add depth without hiding the paths or controls.
- **Keyboard-first Windows menus** and touch controls with optional mobile haptics.

There is deliberately no health bar: time, coins, darkness and movement curses
provide the stakes. Back/Escape during a run ends that run and returns to Main;
it is not a pause/resume action. Coins earned during a run are banked only when
you clear the level, and are forfeited on failure or leaving early. Fireballs
earned during a run are kept.

See [Development and Gameplay Notes](docs/DEVELOPMENT.md) for the detailed rules,
reward values, creature behavior and artwork/audio generators.

## Controls

| Action | Windows | Android / iOS host |
| --- | --- | --- |
| Move | Arrow keys or WASD | Drag the on-screen joystick |
| Fire | Space or Ctrl; Fire button also available | Fire button |
| Jump | J | Jump button |
| Select a menu button | Up / Down | Touch the button |
| Activate the selection | Enter | Touch the button |
| Return to Main during a run | Escape | Android system Back; in-game navigation |

The Windows game hides the large joystick, but always shows the Fire button and
shot count. Holding Fire repeats shots during the unlimited-fire boost; normal
fire remains press-to-shoot. The mouse is optional.

## Platform Status

| Platform | Status |
| --- | --- |
| Windows / DesktopGL | .NET 11 build and responsive-window smoke test verified |
| Android | .NET 11 build verified; earlier isolated test builds played on a device; latest builds need device validation |
| iOS | Host and solution provided; not yet built or tested on a Mac/device |
| Windows Phone | Retired; not included |

Desktop and Android builds and automated gameplay tests are run locally; these
are not a hosted CI or release guarantee. Device and listening checks are still
needed for the latest atmosphere and sound changes.

## Getting Started

### Prerequisites

- [.NET SDK 11.0.101](global.json), selected by the repository's SDK configuration.
- Visual Studio 2026 for the Windows solution, or the .NET CLI.
- The .NET Android workload and Android SDK to restore the multi-targeted shared
  project on Windows.
- JDK 21 or newer and Android API 37 SDK tools for Android builds.
- The **Georgia regular and bold fonts** installed on the content-build machine.
  Font binaries are not included; their licensing is separate.

For iOS, use a Mac with the .NET iOS and Android workloads and a matching Xcode
installation. Real-device builds require Apple signing credentials.

### Windows

Open [LostModern.slnx](LostModern.slnx) in Visual Studio 2026 and select the desktop
profile from [LostModern.slnLaunch](LostModern.slnLaunch).
The same solution includes Android; a separate Android solution is not needed.

Alternatively, run from the repository root:

```powershell
dotnet restore .\Content\Content.csproj
dotnet build .\Platforms\DesktopGL\LostModern.DesktopGL.csproj
dotnet run --project .\Platforms\DesktopGL\LostModern.DesktopGL.csproj --no-build
```

### Android

Android 7.0 / API 24 or newer is required. Set `JAVA_HOME` and `ANDROID_HOME` if
your JDK and Android SDK are outside their standard locations.

**Use the isolated test identity to protect existing Lost saves:**

```powershell
dotnet build .\Platforms\Android\LostModern.Android.csproj -p:ApplicationId=com.sahinozdemir.lost.modernizedtest -p:EmbedAssembliesIntoApk=true
```

Do not install over an existing Lost app. Original signing compatibility and
saved-game migration have not been verified. The production identity is
configured in [Resources/Identity.props](Resources/Identity.props); the command
above overrides it only for the test build.

### iOS

Open [LostModern.iOS.slnx](LostModern.iOS.slnx) on a Mac, or build the
[iOS project](Platforms/iOS/LostModern.iOS.csproj) directly with the .NET CLI.
The separate solution keeps unavailable iOS workloads out of Windows builds.
Successful compilation, rendering, controls and signing still need validation.

## Project Layout

| Path | Purpose |
| --- | --- |
| [Source](Source) | Shared gameplay, screens, input, storage and embedded mazes |
| [Platforms/DesktopGL](Platforms/DesktopGL) | Windows desktop host |
| [Platforms/Android](Platforms/Android) | Android host and native Back integration |
| [Platforms/iOS](Platforms/iOS) | iOS host |
| [Content](Content) | Assets and content pipeline |
| [Artwork](Artwork) | Artwork masters |
| [Resources](Resources) | Shared app identity, icons and launch resources |
| [Tests](Tests) | Gameplay, input and timing regression tests |
| [Tools](Tools) | Artwork and soundtrack generators |
| [docs](docs) | Detailed development and gameplay documentation |

## Development

```powershell
dotnet build .\LostModern.slnx
dotnet test .\Tests\Lost.Tests.csproj
dotnet format .\LostModern.slnx --no-restore --verify-no-changes --diagnostics IDE0005 IDE0011 IDE0161 IDE0007 --severity info
dotnet format whitespace .\LostModern.slnx --no-restore --verify-no-changes
```

The full Windows solution builds both desktop and Android, so it needs the
Android prerequisites above. Coding conventions are defined in
[.editorconfig](.editorconfig): file-scoped namespaces, explicit constructors
instead of primary constructors, braces and four-space indentation.

See [CONTRIBUTING.md](CONTRIBUTING.md) for the contribution workflow and
[Development and Gameplay Notes](docs/DEVELOPMENT.md) for content generation,
platform builds and ReSharper inspection scope.

## Known Limitations

- iOS has not been validated on a Mac or device.
- Latest .NET 11 Android builds need device playtesting; a successful build
  does not prove rendering, input, audio balance or save migration.
- Original app signing and legacy isolated-storage migration are unverified.
- Legacy artwork/audio provenance is incomplete. Confirm ownership and any
  third-party permissions before distributing legacy assets.
- The content build relies on separately licensed fonts and third-party tools.
- Non-warning ReSharper suggestions remain; they are not compiler errors.

## Licensing

**All project-owned content is licensed under the [MIT License](LICENSE),
including source code, scripts, documentation, artwork and audio.**

Dependencies retain their own licenses, including MonoGame's Microsoft Public
License. See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) for package notices,
native libraries and content-build tools. Third-party fonts and assets likewise
retain their original terms; the project's MIT license cannot relicense someone
else's work. Confirm the provenance of unattributed legacy assets before reuse.

## Contributing

Bug reports, gameplay ideas, documentation fixes and focused pull requests are
welcome.

- [Report an issue](https://github.com/sahinozd/Lost/issues/new/choose)
- [Contribution guide](CONTRIBUTING.md)
- [Code of Conduct](CODE_OF_CONDUCT.md)
- [Security policy](SECURITY.md)

Development happens in limited spare time. Reviews and feature requests are
handled as time allows; not every proposal will be accepted.

## Support

If you enjoy Lost or want to support its development, consider
[buying me a coffee on Ko-fi](https://ko-fi.com/sahinozd).

[![Ko-fi](https://img.shields.io/badge/Support%20me%20on-Ko--fi-FF5E5B?logo=ko-fi&logoColor=white)](https://ko-fi.com/sahinozd)

Starring the repository, sharing feedback and contributing fixes also help.
Support is optional and does not promise a particular feature or response time.
