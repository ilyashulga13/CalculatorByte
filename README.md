# CalculatorByte

Cross-platform calculator with a modern Fluent Design / Acrylic look.

![Calculator screenshot](./assets/image.png)

## Platforms

- **Windows** — WinUI 3 (`Windows/`)
- **Android** — .NET MAUI (`Android/`)

## Features

- Digits and operations: `+`, `−`, `×`, `÷`, `%`, `1/x`, `x²`, `√x`
- Clear: `C`, `CE`, backspace: `←`
- Repeated `=` (last operation repeat)
- Keyboard input (Windows)
- Dark acrylic design

## Structure

- `Windows/` — WinUI 3 version for Windows
- `Android/` — .NET MAUI version for Android

## Build

### Windows (WinUI 3)

```powershell
cd Windows
dotnet publish -c Release -r win-x64 -p:Platform=x64
```

### Android (.NET MAUI)

```powershell
cd Android
dotnet publish -f net9.0-android -c Release -p:AndroidPackageFormat=apk
```
