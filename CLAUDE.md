# CLAUDE.md

## Project Overview

Windows Forms desktop GUI (.NET Framework 4.7.2, C#) for managing [Chocolatey](https://chocolatey.org/) via embedded Windows PowerShell (`System.Management.Automation.RunspaceInvoke`).

## Architecture

- `Program.cs` — Application entry point; launches `Form1`.
- `Form1.cs` / `Form1.Designer.cs` — Main window: PowerShell execution policy controls, Chocolatey installation, local/remote/outdated package listing, bulk outdated package upgrades, ChocolateyGUI installation, and link to `Form2`.
- `Form2.cs` / `Form2.Designer.cs` — Quick-install window with one-click `choco install <package> -y` buttons for 16 common Windows applications and copyable uninstall command snippets.
- `PowerShellCmd.cs` — Static helper executing PowerShell commands via `RunspaceInvoke`, writing output to the caller's `TextBox`, and locking/unlocking form buttons and cursor during execution.

## Build

Requires Windows with .NET Framework 4.7.2 Developer Pack (or Visual Studio 2019+) and NuGet restore for `Microsoft.PowerShell.5.ReferenceAssemblies` (1.1.0).

```powershell
# Restore NuGet packages (if packages/ is missing)
nuget restore Chocolatey.sln

# Build with MSBuild
msbuild Chocolatey.sln /p:Configuration=Release
```

## Notes & Conventions

- Keep `.vs/`, `bin/`, `obj/`, and `packages/` out of Git (covered by `.gitignore`).
- Public repository: keep local `git config user.email` set to the GitHub no-reply address.
- Never commit machine-specific paths, credentials, or build caches.
- `Form1` and `Form2` use `RunspaceInvoke` synchronously; ensure `lockForm` is always paired with a `try`/`finally` block so the UI cannot remain locked on exceptions.
- `README.md` is bilingual (Bulgarian + English) with an alphabetically sorted file tree — ask before modifying the tree structure.
