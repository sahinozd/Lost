# Security Policy

## Supported Scope

Security fixes are considered for the latest development version of Lost.
Older game binaries and the retired Windows Phone version are not maintained
security targets. There is no guaranteed support or response timeline.

Relevant concerns include unsafe saved-data handling, dependency/native-library
vulnerabilities, and Android/iOS host behavior that could expose users or data.

## Reporting a Vulnerability

**Do not disclose an unpatched vulnerability, exploit details or private data
in a public issue.**

If GitHub private vulnerability reporting is enabled, use
[Report a vulnerability](https://github.com/sahinozd/Lost/security/advisories/new).
If that option is unavailable, contact the maintainer privately through a
contact method listed on the [GitHub profile](https://github.com/sahinozd).
Keep sensitive details out of public issues and discussions.

Include the affected build/platform, impact, reproduction steps and any
necessary sanitized logs. Never include passwords, signing keys or personal
save data. Give the maintainer time to investigate before public disclosure.

Ordinary gameplay bugs and feature requests belong in
[GitHub issues](https://github.com/sahinozd/Lost/issues).

## Installation Safety

Use the isolated Android test package described in [README.md](README.md).
Do not overwrite an original Lost installation while signing compatibility
and saved-game migration remain unverified.
