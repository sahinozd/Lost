# Lost!

[![Ko-fi](https://img.shields.io/badge/Support%20me%20on-Ko--fi-FF5E5B?logo=ko-fi&logoColor=white)](https://ko-fi.com/sahinozd)
[![License: MIT](https://img.shields.io/badge/License-MIT-blue.svg)](LICENSE)
[![.NET 11](https://img.shields.io/badge/.NET-11-512BD4)](https://dotnet.microsoft.com/)

<img src="Artwork/AppIconMaster.png" alt="Lost wizard icon" width="128">

**Find the exit. Defeat its guardian. Find your way home.**

Lost is a spooky maze adventure built with [MonoGame](https://monogame.net/).
Guide a magician through haunted paths, rescue spirits, collect treasure and
fight with fireballs.

## Play

- Explore **nine handcrafted levels and random mazes** before time runs out.
- Outsmart ghosts, mirror wraiths, zombies, bats and revenants.
- Banish creatures, break walls with fireballs and jump to dodge attacks.
- Rescue friendly spirits or risk opening cursed treasure caches.
- Face **ten animated guardians**, each with three exclusive attacks.
- Earn coins, stars and permanent upgrades.
- Enjoy painted fantasy artwork, reactive soundtracks and a **30-second
  cinematic ending** after level nine.
- Learn the controls in the tutorial and illustrated Field Guide.

Maze dangers affect time, coins, light and movement. Guardian fights give you
three hearts and separate, battle-earned ammunition. Collect embers to fire
and hearts when low.

Coins earned in a run are banked when you defeat its guardian. Losing or leaving
forfeits those coins; stored fireballs are kept. Back/Escape ends the run.

## Controls

| Action | Windows | Touch |
| --- | --- | --- |
| Move | Arrows / WASD | Drag the joystick |
| Fire | Space / Ctrl | Fire button |
| Jump | J | Jump button |
| Select / activate a menu item | Up / Down, Enter | Tap |
| Back | Escape | System Back / navigation buttons |

Normal firing is press-to-shoot. A fire potion grants 30 seconds of free,
repeatable shots with a short interval.

## Platforms

| Platform | Status |
| --- | --- |
| Windows | Build and interactive gameplay verified |
| Android | Build, installation and launch verified on an A059 phone |
| iOS | Host included; Mac build and device validation required |

## Download

Ready-to-play packages are attached to each
[GitHub release](https://github.com/sahinozd/Lost/releases/latest):

- **Windows**: download `Lost-win-x64.zip`, extract it and run `Lost.exe`.
- **Android**: download `Lost-android.apk` on the phone and install it (allow
  installs from your browser or file manager when asked).

## Build and Run

### Requirements

- [.NET SDK](global.json) and the .NET Android workload.
- Android SDK API 37 and JDK 21 or newer.
- Georgia regular and bold fonts installed for the content build.
- Visual Studio 2026 or the .NET CLI.

### Windows

Open [LostModern.slnx](LostModern.slnx) and choose the desktop launch profile,
or run:

```powershell
dotnet restore .\Content\Content.csproj
dotnet run --project .\Platforms\DesktopGL\LostModern.DesktopGL.csproj
```

For the Microsoft Store, [Tools/BuildMsix.ps1](Tools/BuildMsix.ps1) packs a published
build into an unsigned MSIX with the Store identity from
[Resources/Identity.props](Resources/Identity.props); the Store signs it on submission.
The release workflow builds `Lost-win-x64.msix` this way. Store texts are in
[Artwork/Store/listing.md](Artwork/Store/listing.md).

### Android

Requires Android 7.0 / API 24 or newer. Set `JAVA_HOME` and `ANDROID_HOME` to
your JDK and Android SDK locations. Use a separate test package to keep
development installs and their saves isolated:

```powershell
dotnet build .\Platforms\Android\LostModern.Android.csproj -p:ApplicationId=com.sahinozdemir.lost.modernizedtest -p:EmbedAssembliesIntoApk=true
```

App identity and version settings are in
[Resources/Identity.props](Resources/Identity.props).

The release workflow signs the APK with the release key in three repository
secrets: `ANDROID_KEYSTORE_BASE64` (the keystore file, base64-encoded),
`ANDROID_KEYSTORE_PASSWORD` and `ANDROID_KEY_ALIAS`. Without them it signs with
a throwaway debug key. The original 2015 app was signed with an older key,
kept in `ANDROID_OLD_KEYSTORE_BASE64`, `ANDROID_OLD_KEYSTORE_PASSWORD` and
`ANDROID_OLD_KEY_ALIAS`. With those set, the workflow adds a key rotation
(APK Signature Scheme v3 lineage), so the APK installs as an update over the
original app. Every release must keep using these same keys.

### iOS

Open [LostModern.iOS.slnx](LostModern.iOS.slnx) on a Mac with the .NET iOS and
Android workloads and matching Xcode. Device builds require Apple signing.
iOS rendering, controls and audio need device validation.

## Development

```powershell
dotnet build .\LostModern.slnx
dotnet test .\Tests\Lost.Tests.csproj
```

| Directory | Contents |
| --- | --- |
| [Source](Source) | Shared gameplay, screens, input, storage and mazes |
| [Platforms](Platforms) | Windows, Android and iOS hosts |
| [Content](Content) | Runtime assets and content pipeline |
| [Artwork](Artwork) | Artwork masters and fonts |
| [Resources](Resources) | App identity, icons and launch resources |
| [Tests](Tests) | Gameplay and input regression tests |
| [Tools](Tools) | Artwork and audio generators |

See the [development guide](docs/DEVELOPMENT.md) for gameplay rules, guardian
attacks, content generation and validation commands.

## Contribute and Support

[Report a bug or suggest a feature](https://github.com/sahinozd/Lost/issues/new/choose).
For code changes, read [CONTRIBUTING.md](CONTRIBUTING.md),
the [Code of Conduct](CODE_OF_CONDUCT.md) and [security policy](SECURITY.md).

Enjoying Lost? [Support development on Ko-fi](https://ko-fi.com/sahinozd),
star the repository or share your feedback.

## License

Project-owned code, artwork, audio and documentation use the [MIT License](LICENSE).
Third-party assets, fonts and dependencies keep their own licenses.
See [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) for credits and distribution
requirements. Confirm asset permissions before redistribution.
