# Chocolatey GUI

![License](https://img.shields.io/github/license/svetlyobg/Chocolatey)
![GitHub all releases](https://img.shields.io/github/downloads/svetlyobg/Chocolatey/total)
![GitHub repo size](https://img.shields.io/github/repo-size/svetlyobg/Chocolatey)
![GitHub top language](https://img.shields.io/github/languages/top/svetlyobg/Chocolatey)
![GitHub language count](https://img.shields.io/github/languages/count/svetlyobg/Chocolatey)
![GitHub pull requests](https://img.shields.io/github/issues-pr/svetlyobg/Chocolatey)
![GitHub issues](https://img.shields.io/github/issues/svetlyobg/Chocolatey)
![Twitter Follow](https://img.shields.io/twitter/follow/svkosev?style=social)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-0A66C2)](https://www.linkedin.com/in/svetlozar-kosev-m-sc-it-278058144/)

![Chocolatey GUI](docs/screenshot.png)

[Български](#български) · [English](#english)

---

## Български

Десктоп графичен интерфейс (Windows Forms, C# / .NET Framework 4.7.2) за управление на пакетния мениджър [Chocolatey](https://chocolatey.org/) чрез вграден Windows PowerShell (`System.Management.Automation`).

### Възможности

**Главен прозорец (`Form1`):**
- **PowerShell Execution Policy:**
  - `GetExecPolicy` — показва текущата политика (`Get-ExecutionPolicy`).
  - `SetExecPolicy AllSigned` — задава `Set-ExecutionPolicy AllSigned`.
  - `SetExecPolicy ByPass` — задава `Set-ExecutionPolicy Bypass -Scope Process`.
- **Инсталиране на Chocolatey:**
  - `Install (no AV)` — инсталира Chocolatey чрез `WebClient` с активиран TLS 1.2.
  - `Light Install (with AV)` — олекотена инсталация чрез `Invoke-WebRequest` (`iwr ... -UseBasicParsing | iex`).
- **Управление на пакети:**
  - `Choco List Local Only` — извежда локално инсталираните пакети (`choco list -lo`).
  - `List All Packages` — извежда всички пакети (`choco list all`).
  - `List Outdated` — извежда остарелите пакети (`choco outdated`).
  - `Upgrade Outdated` — автоматично обновява всеки остарял пакет с `choco upgrade <пакет> -y`.
  - `InstallChocoGUI` — инсталира официалния `chocolateygui` пакет.
- **Бързи връзки:** отваряне на прозореца за инсталиране на пакети (`Install packages ->`), онлайн каталога на Chocolatey и документацията.

**Прозорец за инсталиране на пакети (`Form2`):**
- Еднокликово инсталиране (`choco install <пакет> -y`) на 16 често използвани приложения:
  - **Инструменти и сигурност:** Bulk Crap Uninstaller (`bulk-crap-uninstaller`), 0patch (`0patch`), Veeam Agent (`veeam-agent`), GlassWire (`glasswire`), TeamViewer (`teamviewer`).
  - **Браузъри:** Google Chrome (`googlechrome`), Mozilla Firefox (`firefox`), Microsoft Edge (`microsoft-edge`).
  - **PDF четци:** Adobe Reader DC (`adobereader`), Foxit Reader (`foxitreader`).
  - **Microsoft Office и комуникация:** MS Office Deployment Tools (`microsoft-office-deployment`), Office 2013 Pro Plus (`officeproplus2013`), Office 365 Home Premium (`office365homepremium`), Office 2019 Pro Plus (`office2019proplus`), Office 365 Business (`office365business`), Skype (`skype`).
- Готови за копиране команди за деинсталиране (`choco uninstall SOFTWARE -y` и `choco uninstall SOFTWARE -y --remove-dependencies`).

![Прозорец за инсталиране на пакети](docs/screenshot-packages.png)

### Изисквания

- Windows с Windows PowerShell
- .NET Framework 4.7.2
- Администраторски права (Run as Administrator)
- Интернет връзка
- За компилиране от изходен код: Visual Studio 2019+ (или MSBuild) и NuGet пакет `Microsoft.PowerShell.5.ReferenceAssemblies` (1.1.0)

### Използване и компилиране

1. Клонирайте хранилището:
   ```powershell
   git clone https://github.com/svetlyobg/Chocolatey.git
   cd Chocolatey
   ```
2. Възстановете NuGet пакетите и компилирайте решението във Visual Studio (`Chocolatey.sln`) или през конзолата:
   ```powershell
   nuget restore Chocolatey.sln
   msbuild Chocolatey.sln /p:Configuration=Release
   ```
3. Стартирайте `bin\Release\Chocolatey.exe` **като администратор**.

### Структура на проекта

```text
Chocolatey/
├── .gitattributes
├── .gitignore
├── 1 wEi6Dd0XnQJMGLLpubTDpA.png
├── 1_wei6dd0xnqjmgllpubtdpa_MOH_icon.ico
├── App.config
├── Chocolatey.csproj
├── Chocolatey.sln
├── CLAUDE.md
├── docs/
│   ├── screenshot-packages.png
│   └── screenshot.png
├── Form1.cs
├── Form1.Designer.cs
├── Form1.resx
├── Form2.cs
├── Form2.Designer.cs
├── Form2.resx
├── LICENSE
├── packages.config
├── PowerShellCmd.cs
├── Program.cs
├── Properties/
│   ├── AssemblyInfo.cs
│   ├── Resources.Designer.cs
│   ├── Resources.resx
│   ├── Settings.Designer.cs
│   └── Settings.settings
└── README.md
```

### Важни бележки

- **Администраторски права:** без стартиране като администратор командите на Chocolatey и `Set-ExecutionPolicy` ще завършат с грешка.
- **Chocolatey v2+:** бутонът `Choco List Local Only` изпълнява `choco list -lo` (синтаксис за Chocolatey v1; във v2+ флагът `-lo` е премахнат, защото `choco list` показва локалните пакети по подразбиране).
- **Синхронно изпълнение:** PowerShell командите се изпълняват синхронно, като бутоните на активния прозорец се заключват до приключване.
- **Външни връзки:** бутоните `Browse Online Packages` и `Online Documentation` отварят линковете чрез протокола `microsoft-edge:` (изисква Microsoft Edge).
- **`List All Packages`:** `choco list all` връща голям брой резултати и може да отнеме значително време.

### Автор

**Svetlozar Kosev** · [LinkedIn](https://www.linkedin.com/in/svetlozar-kosev-m-sc-it-278058144/) · [GitHub](https://github.com/svetlyobg) · [itproblems.work](https://itproblems.work/)

### Лиценз

Този проект се разпространява под лиценза [MIT](LICENSE).

---

## English

A Windows Forms desktop GUI (C# / .NET Framework 4.7.2) for managing the [Chocolatey](https://chocolatey.org/) package manager via embedded Windows PowerShell (`System.Management.Automation`).

### Features

**Main Window (`Form1`):**
- **PowerShell Execution Policy:**
  - `GetExecPolicy` — checks the current policy (`Get-ExecutionPolicy`).
  - `SetExecPolicy AllSigned` — runs `Set-ExecutionPolicy AllSigned`.
  - `SetExecPolicy ByPass` — runs `Set-ExecutionPolicy Bypass -Scope Process`.
- **Install Chocolatey:**
  - `Install (no AV)` — installs Chocolatey via `WebClient` with TLS 1.2 enabled.
  - `Light Install (with AV)` — lightweight install via `Invoke-WebRequest` (`iwr ... -UseBasicParsing | iex`).
- **Package Management:**
  - `Choco List Local Only` — lists locally installed packages (`choco list -lo`).
  - `List All Packages` — lists all available packages (`choco list all`).
  - `List Outdated` — lists outdated packages (`choco outdated`).
  - `Upgrade Outdated` — parses `choco outdated` output and upgrades each outdated package with `choco upgrade <package> -y`.
  - `InstallChocoGUI` — installs the official `chocolateygui` package.
- **Quick Links:** opens the package installer window (`Install packages ->`), the online Chocolatey package gallery, and online documentation.

**Package Installer Window (`Form2`):**
- One-click installation (`choco install <package> -y`) for 16 common Windows applications:
  - **Utilities & Security:** Bulk Crap Uninstaller (`bulk-crap-uninstaller`), 0patch (`0patch`), Veeam Agent (`veeam-agent`), GlassWire (`glasswire`), TeamViewer (`teamviewer`).
  - **Browsers:** Google Chrome (`googlechrome`), Mozilla Firefox (`firefox`), Microsoft Edge (`microsoft-edge`).
  - **PDF Readers:** Adobe Reader DC (`adobereader`), Foxit Reader (`foxitreader`).
  - **Microsoft Office & Communication:** MS Office Deployment Tools (`microsoft-office-deployment`), Office 2013 Pro Plus (`officeproplus2013`), Office 365 Home Premium (`office365homepremium`), Office 2019 Pro Plus (`office2019proplus`), Office 365 Business (`office365business`), Skype (`skype`).
- Copyable uninstall reference commands (`choco uninstall SOFTWARE -y` and `choco uninstall SOFTWARE -y --remove-dependencies`).

![Package installer window](docs/screenshot-packages.png)

### Requirements

- Windows with Windows PowerShell
- .NET Framework 4.7.2
- Administrator privileges (Run as Administrator)
- Internet connection
- To build from source: Visual Studio 2019+ (or MSBuild) and the `Microsoft.PowerShell.5.ReferenceAssemblies` (1.1.0) NuGet package

### Build & Usage

1. Clone the repository:
   ```powershell
   git clone https://github.com/svetlyobg/Chocolatey.git
   cd Chocolatey
   ```
2. Restore NuGet packages and build `Chocolatey.sln` in Visual Studio or from the command line:
   ```powershell
   nuget restore Chocolatey.sln
   msbuild Chocolatey.sln /p:Configuration=Release
   ```
3. Run `bin\Release\Chocolatey.exe` **as Administrator**.

### Project Structure

```text
Chocolatey/
├── .gitattributes
├── .gitignore
├── 1 wEi6Dd0XnQJMGLLpubTDpA.png
├── 1_wei6dd0xnqjmgllpubtdpa_MOH_icon.ico
├── App.config
├── Chocolatey.csproj
├── Chocolatey.sln
├── CLAUDE.md
├── docs/
│   ├── screenshot-packages.png
│   └── screenshot.png
├── Form1.cs
├── Form1.Designer.cs
├── Form1.resx
├── Form2.cs
├── Form2.Designer.cs
├── Form2.resx
├── LICENSE
├── packages.config
├── PowerShellCmd.cs
├── Program.cs
├── Properties/
│   ├── AssemblyInfo.cs
│   ├── Resources.Designer.cs
│   ├── Resources.resx
│   ├── Settings.Designer.cs
│   └── Settings.settings
└── README.md
```

### Warnings & Notes

- **Administrator privileges:** installing/upgrading packages and changing execution policies require running the executable as Administrator.
- **Chocolatey v2+ compatibility:** `Choco List Local Only` runs `choco list -lo` (Chocolatey v1 syntax; in Chocolatey v2+, `-lo` was removed because `choco list` lists local packages by default).
- **Synchronous execution:** PowerShell commands run synchronously via `RunspaceInvoke`; form buttons are disabled until the current command completes.
- **External links:** `Browse Online Packages` and `Online Documentation` open URLs using the `microsoft-edge:` protocol handler (requires Microsoft Edge).
- **`List All Packages`:** `choco list all` queries the entire remote feed and may take a long time.

### Author

**Svetlozar Kosev** · [LinkedIn](https://www.linkedin.com/in/svetlozar-kosev-m-sc-it-278058144/) · [GitHub](https://github.com/svetlyobg) · [itproblems.work](https://itproblems.work/)

### License

This project is licensed under the [MIT License](LICENSE).
