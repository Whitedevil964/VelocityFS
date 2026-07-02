# Contributing to VelocityFS

First off, thank you for considering contributing to VelocityFS! 

## How Can I Contribute?

### Reporting Bugs
If you find a bug, please open an issue and include:
1. Your operating system version.
2. The exact steps to reproduce the issue.
3. What you expected to happen vs what actually happened.
4. Any relevant logs or screenshots.

### Suggesting Enhancements
We love new ideas! If you have a feature request:
1. Check existing issues to see if it has already been suggested.
2. Open a new issue detailing your idea.
3. Explain *why* this enhancement would be useful.

### Pull Requests
1. **Fork the Repo:** Create your own fork and branch off `main`.
2. **Code Style:** Stick to standard C# naming conventions and try to match the existing WPF UI aesthetic.
3. **Core Engine:** Please do not submit PRs that modify `TransferEngine.cs` or `FileCopier.cs` unless it is a critical bug fix. We want to keep the core multi-threading file IO logic as stable as possible.
4. **Test:** Run the app locally and test your changes. Ensure it builds via `dotnet build`.
5. **Submit:** Open a PR and describe your changes clearly!

Thank you for your time and code!
