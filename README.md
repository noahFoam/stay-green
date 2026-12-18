# Stay-Green (`stay-green`)

A tiny Windows tray utility that keeps your screen awake and your Microsoft Teams / Outlook presence **green** — without touching Teams or Outlook at all. One single ~54 KB `DisplayAwake.exe`, no installer, no runtime dependencies beyond the .NET Framework 4.x that ships with Windows.

> 摸鱼小工具：空鼠标保持 Teams/Outlook 在线（绿点），带老板键、假装 Windows 更新全屏、今日摸鱼统计、设置窗口和 14 种界面语言。

## Features

- **Keep awake / keep online** — when you are idle, nudges the mouse by 1 px and holds `SetThreadExecutionState` so the display does not turn off or lock. Teams and Outlook presence follow the system idle timer, so the status stays **Available**.
- **Hands-off while you work** — only acts after 25 s (configurable) without real keyboard/mouse input; real input always wins.
- **Pause / resume** — double-click the tray icon, or use the menu.
- **Boss key `Ctrl+Alt+B`** — shows the desktop, pauses the jiggler and hides the tray icon; press again to restore.
- **Fake Windows Update fullscreen** — a believable "Working on updates…" screen, `Esc` exits (the boss key hides it too).
- **Slacking-today stats** — tracks how long you were away while the app kept you online (resets daily, stored locally).
- **Settings dialog** — interval, threshold, module switches and language, applied instantly.
- **14 UI languages** — English, 简体中文, 繁體中文, 日本語, 한국어, Español, Français, Deutsch, Português, Русский, Italiano, Nederlands, Polski, Türkçe. Auto-detects the Windows display language, switchable live from the tray `Language` submenu or the settings dialog.
- **Start with Windows** toggle (HKCU Run key, off by default).
- **Clean exit** — quitting the process restores normal sleep behaviour; nothing persistent is left behind except the optional autostart entry and the files under `%LOCALAPPDATA%\DisplayAwake\`.

## Why is the exe called `DisplayAwake.exe`?

The repository is named `stay-green`, but the executable deliberately has a boring, neutral name so it does not stand out on a work laptop. The source still lives in `src/DisplayAwake.cs`.

## Requirements

- Windows 10 / 11
- .NET Framework 4.x (already present on Windows; `csc.exe` is included at `%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe`)

No installer, no admin rights, no third-party runtime.

## Build

Windows (cmd / PowerShell):

```bat
build.bat
```

Output: `dist\DisplayAwake.exe`.

`build.bat` calls the built-in C# compiler directly; the only flag that matters for the source is `/codepage:65001` (the source is UTF-8 with non-ASCII UI strings). Manual command:

```bat
csc.exe /nologo /codepage:65001 /target:winexe /optimize+ /win32icon:src\DisplayAwake.ico ^
  /out:dist\DisplayAwake.exe /r:System.Windows.Forms.dll /r:System.Drawing.dll src\DisplayAwake.cs
```

Run the test suite (language packs, config, settings dialog wiring):

```bat
build.bat test
```

## Usage

1. Run `DisplayAwake.exe` (copy it to your Desktop or anywhere you like). A green dot appears in the notification area.
2. Right-click the tray icon:

   | Menu item | What it does |
   | --- | --- |
   | `● Running — keeping awake & online` | Status line |
   | `Slacking today 00:00:00` | Today's away-but-online time |
   | `Pause` / `Resume` | Toggles the keep-awake protection (double-click also toggles) |
   | `Show desktop & hide (boss key Ctrl+Alt+B)` | Boss key action; also hides the tray icon, press the hotkey again to restore |
   | `Fake Windows Update fullscreen (Esc to exit)` | Fullscreen fake update screen |
   | `Start with Windows` | Toggles the HKCU Run autostart entry |
   | `Language ▸` | Auto (system) + 14 languages, instant switch |
   | `Settings…` | Settings dialog |
   | `Exit` | Stops everything and restores normal sleep behaviour |

3. Defaults: jiggle every 45 s once the system has been idle for 25 s. Teams switches to *Away* after about 5 minutes of idle or when the screen locks, so 45 s is comfortably inside that window.

## Settings & config file

The `Settings…` dialog edits everything; changes apply immediately:

- **Jiggle interval (sec)** — 5–3600, default 45
- **Idle threshold (sec)** — 2–1800, default 25
- **Boss key / Fake Windows Update / Slacking time stats** — module switches (menu items hide/show, hotkey registers/unregisters)
- **Language** — Auto (system) or any of the 14 languages
- **Reset defaults** — fills the form with defaults (press Save to apply)

The dialog writes `%LOCALAPPDATA%\DisplayAwake\config.ini`:

```ini
jiggle_interval_sec=45
idle_threshold_sec=25
enable_boss_key=1
enable_fake_update=1
enable_stats=1
language=auto
```

`language=` accepts `auto`, `en`, `zh`, `zh-TW`, `ja`, `ko`, `es`, `fr`, `de`, `pt`, `ru`, `it`, `nl`, `pl`, `tr` (common aliases such as `zh-CN`, `zh-Hant`, `pt-BR`, `es-MX` are normalised; `zh` means Simplified Chinese). The file is auto-created on first run with bilingual comments; hand edits are read on the next start.

Today's stats live in `%LOCALAPPDATA%\DisplayAwake\stats.txt` (`yyyy-MM-dd|seconds`).

## How it works

- Teams desktop switches to *Away* after roughly 5 minutes without system input, or when the screen locks; Outlook presence follows Teams / Microsoft 365 presence. There is no public local API for the Teams client.
- The app resets the system idle timer (`GetLastInputInfo`) by injecting a ±1 px relative mouse movement via `SendInput` (net cursor movement: zero), but only when the idle time exceeds the threshold. It also calls `SetThreadExecutionState(ES_CONTINUOUS | ES_SYSTEM_REQUIRED | ES_DISPLAY_REQUIRED)` so the display stays on.
- The execution state is per-thread and is released by Windows when the process exits, so stopping the app restores normal sleep/lock behaviour with no cleanup needed.
- It never talks to Teams, Outlook or Microsoft Graph: it cannot set arbitrary presence states (Busy / Do Not Disturb / Offline), it only keeps you from going idle-Away.

## Add a language

All UI strings live in `src/DisplayAwake.cs` in three places:

1. `enum Str` — the ~30 string keys.
2. `Loc.Codes` and `Loc.NativeNames` — add your language code and its native name in the same position.
3. `Loc.Packs` — add one `string[]` with exactly one entry per `Str` key, in the same order (copy the English array and translate).

`Loc.Validate()` (run by `build.bat test`) fails loudly if a pack has the wrong number of strings or an empty entry, and the tray menu / settings dialog pick the new language up automatically. Untranslated cells fall back to English at runtime.

## Caveats / disclaimer

- **Use at your own risk.** Check your employer's IT / acceptable-use policy before running tools like this on a work device — managed laptops often log installed and running software. The neutral executable name is a courtesy, not a guarantee of stealth.
- **Screen lock can still win:** a corporate GPO such as *Interactive logon: Machine inactivity limit* can lock the workstation regardless of `SetThreadExecutionState`, and injected input is ignored while the workstation is locked.
- **Security software** (EDR/AV) may flag input-injection utilities; if that happens on your machine, don't use it there.
- Presence is controlled indirectly (by keeping the system idle timer reset). This project does not call Microsoft Graph and does not control Teams status codes directly.
- Not affiliated with or endorsed by Microsoft.

## License

MIT — see [LICENSE](LICENSE).

## 中文说明

- 作用：空闲时每隔 45 秒把鼠标移动 1px（来回抵消，净位移为 0），并阻止息屏/锁屏；Teams / Outlook 因为系统空闲计时被重置而保持 Available（绿点）。有真实键鼠操作时完全不打扰（默认空闲超过 25 秒才触发）。
- 功能：双击托盘图标暂停/恢复；老板键 `Ctrl+Alt+B`（切回桌面 + 暂停 + 隐藏托盘图标，再按恢复）；假装 Windows 更新全屏（`Esc` 退出）；今日摸鱼时长统计；设置窗口（改完即时生效）；开机自启；14 种语言（托盘 Language 子菜单或设置窗口里即时切换，`auto` 跟随 Windows 显示语言）。
- 构建：`build.bat`（用 Windows 自带 csc.exe，不需要装 SDK / Python），产物 `dist\DisplayAwake.exe`；`build.bat test` 跑自测。
- 配置：`%LOCALAPPDATA%\DisplayAwake\config.ini` 与 `stats.txt`；托盘 `Settings…` 改最方便。
- 加语言：在 `src/DisplayAwake.cs` 里的 `Loc.Codes` / `Loc.NativeNames` / `Loc.Packs` 各加一项，测试会检查字符串条数。
- 风险：公司电脑受管（监控/审计）时自行评估；公司 GPO 强制不活动锁屏时本工具拦不住；EDR 可能对模拟输入敏感；本工具不调用 Microsoft Graph，不能直接设 Busy/勿扰等状态码，只能防止变 Away。与微软无关。
