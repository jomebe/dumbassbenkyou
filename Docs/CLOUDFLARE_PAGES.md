# Cloudflare Pages deployment

The download site lives in `site/`. The Windows build is distributed through GitHub Releases because Cloudflare Pages limits each individual static asset to 25 MiB. The site links to the stable latest-release asset URL:

`https://github.com/jomebe/dumbassbenkyou/releases/latest/download/dumbassbenkyou-windows-x64.zip`

Cloudflare limit reference: https://developers.cloudflare.com/pages/platform/limits/#file-size

## Cloudflare dashboard settings

Connect `https://github.com/jomebe/dumbassbenkyou`, then use:

- Production branch: `main`
- Root directory: `site`
- Framework preset: `None`
- Build command: `npm run build`
- Build output directory: `dist`
- Node version: `22`

Cloudflare build configuration reference: https://developers.cloudflare.com/pages/configuration/build-configuration/

## Local website build

```powershell
cd C:\Users\dongh\Documents\dumbassbenkyou\site
npm run build
npx wrangler pages dev dist
```

Static output: `site/dist/`

## Build Windows game

Unity menu: **dumbassbenkyou > Build Windows x86_64**

PowerShell:

```powershell
& 'C:\Program Files\Unity\Hub\Editor\6000.4.6f1\Editor\Unity.exe' `
  -batchmode -nographics -quit `
  -projectPath 'C:\Users\dongh\Documents\dumbassbenkyou' `
  -executeMethod DumbassBenkyou.Editor.AppBuilder.BuildWindows `
  -logFile 'C:\Users\dongh\Documents\dumbassbenkyou\Logs\build-release.log'
```

Game output: `Builds/Windows/`

## Package release ZIP

Run from repository root after a successful Unity build:

```powershell
Compress-Archive -Path '.\Builds\Windows\*' `
  -DestinationPath '.\Builds\dumbassbenkyou-windows-x64.zip' -Force
```

Upload that ZIP to a GitHub Release with the exact asset name `dumbassbenkyou-windows-x64.zip`. The website's latest-release URL will then keep working for future versions.

