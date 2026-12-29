$ErrorActionPreference = "Stop"

Write-Host "Building self-contained LiveVideoWallpaper.exe (win-x64)..." -ForegroundColor Cyan

dotnet publish LiveVideoWallpaper.csproj `
  -c Release `
  -r win-x64 `
  --self-contained true `
  -p:PublishSingleFile=true `
  -p:IncludeNativeLibrariesForSelfExtract=true `
  -p:DebugType=none `
  -p:DebugSymbols=false `
  -o publish

Write-Host "Done! Executable ready at: .\publish\LiveVideoWallpaper.exe" -ForegroundColor Green
