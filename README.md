# Calculator

<p align="center">
  <img src="./assets/image.png" width="400" alt="Calculator screenshot"/>
</p>

Cross-platform calculator with a modern Fluent Design / Acrylic look.

## Platforms

- **Windows** — WinUI 3 (C# / XAML)
- **Android** — .NET MAUI (C# / XAML)

## Features

- Digits and operations: `+`, `−`, `×`, `÷`, `%`, `1/x`, `x²`, `√x`
- Clear: `C`, `CE`, backspace: `←`
- Repeated `=` (last operation repeat)
- Keyboard input (Windows)
- Dark acrylic design

## Structure

- `WinUI/` — Windows version (WinUI 3)
- `MAUI/` — Android and Windows version (.NET MAUI)

## Build

### WinUI

```powershell
dotnet publish -c Release -r win-x64 -p:Platform=x64
```

### MAUI (Android APK)

```powershell
dotnet publish -f net9.0-android -c Release -p:AndroidPackageFormat=apk
```
