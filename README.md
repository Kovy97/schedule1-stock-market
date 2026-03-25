# T.H.E — The High Exchange

A MelonLoader mod for **Schedule I** that adds a fully-featured stock market simulation. Trade 45+ stocks across 11 sectors, follow market news, set price alerts, and compete against rival traders.

## Requirements

| Requirement | Version |
|---|---|
| Schedule I | latest |
| MelonLoader | 0.7.1+ |
| S1API | latest |
| KowyxUI | latest |

## Installation

1. Install [MelonLoader](https://melonwiki.xyz/) for Schedule I
2. Install [S1API](https://www.nexusmods.com/schedule1/mods/) (required dependency)
3. Download the latest release from [Releases](../../releases)
4. Place `Kowyx_THE.dll` in `Schedule I/Mods/`
5. Place `KowyxUI.dll` in `Schedule I/UserLibs/`

## Features

- 45+ stocks across 11 sectors (Tech, Energy, Pharma, and more)
- Real-time price simulation with news events
- Portfolio tracking with sparkline charts
- Price alerts and trade history
- Bloomberg-style dark UI
- Rival traders and market sentiment

## Building from Source

```bash
# 1. Update GameDir in Directory.Build.props
# 2. Build KowyxUI first (UserLibs/KowyxUI.dll)
cd StockMarketMod
dotnet build --configuration Release
# Output: Schedule I/Mods/Kowyx_THE.dll
```

## License

All rights reserved — Kowyx
