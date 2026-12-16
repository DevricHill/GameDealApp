# GameDealApp

Cross-platform **.NET 10 MAUI** app for browsing Steam deals, watching game trailers, and saving favorites locally with SQLite.

## About
GameDealApp pairs with the **GameDealAPI** backend to fetch live Steam catalog data, search results, and deal details while keeping user favorites persisted locally on the device. It uses an MVVM architecture built with `CommunityToolkit.Mvvm` and `CommunityToolkit.Maui.MediaElement`.

## Features
- Browse featured Steam deals and search titles via **GameDealAPI**
- View game details, pricing, discounts, and media trailers
- Save and manage favorite games locally using **SQLite**

## Quick Start (Windows `v1.0.0`)
1. Start **GameDealAPI** first so its endpoint is active.
2. Download and extract `GameDealApp-v1.0.0-win-x64.zip` from **Releases**.
3. Run `GameDealApp.exe` (see `RUN_ME.txt` inside the zip for quick notes).

> **Requirement:** Requires the **.NET 10 runtime** on Windows (published framework-dependent).

## Build from Source
Open `GameDealApp.slnx` in Visual Studio with the **.NET MAUI** workload, start **GameDealAPI**, and run `net10.0-windows10.0.19041.0` or `net10.0-android`.

```powershell
dotnet publish .\GameDealApp\GameDealApp.csproj -c Release -f net10.0-windows10.0.19041.0 --no-self-contained -o .\publish\win
