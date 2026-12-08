# Keep Talking and Nobody Explods (C# Console Game)

## Prerequisites

* [.NET SDK](https://microsoft.com) (e.g., .NET 8.0 or later)

## Setup
Install required dependencies:
```bash
dotnet restore
```

## Build & Run

**Build for release:**
```bash
dotnet build -c Release
```

**Publish standalone executable (e.g., Windows x64):**
```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true
```

**Publish standalone executable (macOS Apple Silicon / M-series):**
```bash
dotnet publish -c Release -r osx-arm64 --self-contained true -p:PublishSingleFile=true
```

**Publish standalone executable (macOS Intel):**
```bash
dotnet publish -c Release -r osx-x64 --self-contained true -p:PublishSingleFile=true
```
