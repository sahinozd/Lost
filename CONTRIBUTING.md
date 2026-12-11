# Contributing to Lost

Thanks for helping improve Lost! Bug reports, gameplay ideas, documentation and
focused code changes are welcome.

This project is maintained in limited spare time. There is no guaranteed review
time, and not every feature or pull request will be accepted. Discuss substantial
gameplay or architectural changes in an issue before implementing them.

## Reporting Bugs

Search [existing issues](https://github.com/sahinozd/Lost/issues) first, then use
the bug-report template. Include:

- Device/model, OS version and the build or commit being tested.
- Level or random-maze mode, input method and reproducible steps.
- Expected and actual behavior; a screenshot or relevant logs if useful.
- Whether the issue involves saved progress or an older Lost installation.

Do not upload personal information, signing credentials or private save data.
For vulnerabilities, follow [SECURITY.md](SECURITY.md), not a public bug report.

## Making Changes

1. Fork [sahinozd/Lost](https://github.com/sahinozd/Lost) and create a branch.
2. Follow the setup instructions in [README.md](README.md).
3. Keep changes focused and follow [.editorconfig](.editorconfig).
4. Add focused regression tests for changed gameplay/input behavior.
5. Update affected documentation and submit a pull request explaining the
   change, related issue and validation performed.

Explain public methods with XML summary comments in plain, conversational
English. Describe what the method actually does, and use commas rather than
long dashes. Explain each input with a `param` comment and each returned value
with a `returns` comment. Document generic inputs with `typeparam` comments.

```powershell
dotnet build .\LostModern.slnx
dotnet test .\Tests\Lost.Tests.csproj
dotnet format .\LostModern.slnx --no-restore --verify-no-changes --diagnostics IDE0005 IDE0011 IDE0161 IDE0007 --severity info
dotnet format whitespace .\LostModern.slnx --no-restore --verify-no-changes
```

The full solution requires Android tooling as well as the desktop SDK.
See [Development and Gameplay Notes](docs/DEVELOPMENT.md) for platform-specific
builds and content generation.

## Gameplay and Platform Safety

- Preserve saved-data compatibility, or clearly document an intentional change.
- Use the isolated Android test package; never install over a user's original
  Lost app while migration/signing compatibility is unverified.
- Validate keyboard menus and mobile controls when changing shared input/UI.
- Keep simulation in updates rather than making gameplay depend on rendering.
- State which devices/platforms were actually tested. A build is not a device
  playtest; iOS changes require Mac/device validation.

## Artwork, Audio and Licensing

Original contributions, including code, documentation, artwork and audio,
use the [MIT License](LICENSE). Only contribute material you are authorized
to license under MIT.

Record the creator, source, license and redistribution permission for every
asset contribution. Do not assume that an asset found online or generated
from another image is free to redistribute. Third-party material retains its
own terms and must be identified with the required notices.

Update [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) when dependencies change.

## Community and Support

Follow the [Code of Conduct](CODE_OF_CONDUCT.md).
If you would like to support development, you can
[buy me a coffee on Ko-fi](https://ko-fi.com/sahinozd).
