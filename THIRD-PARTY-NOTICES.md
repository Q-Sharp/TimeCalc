# Third-party notices

The licence of TimeCalc is the MIT licence ([LICENSE](LICENSE)). A published TimeCalc app also contains the components in the table below. Each component has its own licence.

The folder [third-party-licenses](third-party-licenses) contains the full licence texts and notices. Each text is a copy from its NuGet package. If a package contains no text, the copy comes from the repository of the component.

If you distribute a published app, include this file and the folder `third-party-licenses` with it.

| Component | NuGet packages | Licence | Text |
| --- | --- | --- | --- |
| .NET runtime and app host | `Microsoft.NETCore.App.Runtime`, `Microsoft.NETCore.App.Host` 11.0.0 | MIT, with notices for third-party parts | `dotnet-runtime-LICENSE.txt`, `dotnet-runtime-THIRD-PARTY-NOTICES.txt` |
| Avalonia | `Avalonia`, `Avalonia.Desktop`, `Avalonia.Skia`, `Avalonia.HarfBuzz`, `Avalonia.X11`, `Avalonia.Win32`, `Avalonia.Native`, `Avalonia.FreeDesktop`, `Avalonia.FreeDesktop.AtSpi`, `Avalonia.Remote.Protocol`, `Avalonia.Fonts.Inter` 12.2.1 | MIT | `avalonia-LICENSE.txt` |
| Inter font, in `Avalonia.Fonts.Inter` | `Avalonia.Fonts.Inter` 12.2.1 | SIL Open Font License 1.1 | `inter-font-OFL.txt` |
| Semi.Avalonia | `Semi.Avalonia` 12.1.0.2 | MIT | `semi-avalonia-LICENSE.txt` |
| Ursa | `Irihi.Ursa`, `Irihi.Ursa.Themes.Semi` 2.3.1 | MIT | `ursa-LICENSE.txt` |
| Irihi.Avalonia.Shared | `Irihi.Avalonia.Shared`, `Irihi.Avalonia.Shared.Contracts` 0.5.0 | MIT | `irihi-avalonia-shared-LICENSE.txt` |
| SkiaSharp and HarfBuzzSharp | `SkiaSharp` 3.119.4, `HarfBuzzSharp` 8.3.1.3 | MIT | `skiasharp-LICENSE.txt` |
| Native Skia and HarfBuzz libraries | `SkiaSharp.NativeAssets.*` 3.119.4, `HarfBuzzSharp.NativeAssets.*` 8.3.1.3 | Different licences, for example BSD-3-Clause, Apache-2.0, zlib and the DNG SDK licence of Adobe | `skia-and-harfbuzz-native-THIRD-PARTY-NOTICES.txt` |
| ANGLE, only on Windows | `Avalonia.Angle.Windows.Natives` 2.1.27548.20260419 | BSD-3-Clause | `angle-LICENSE.txt` |
| MicroCom.Runtime | `MicroCom.Runtime` 0.11.7 | MIT | `microcom-LICENSE.txt` |
| Tmds.DBus.Protocol | `Tmds.DBus.Protocol` 0.94.1 | MIT | `tmds-dbus-LICENSE.txt` |

These packages are not in a published app for `linux-x64` or `win-x64`:

- `Avalonia.BuildServices` and `Microsoft.NET.ILLink.Tasks` operate only during the build.
- The packages for WebAssembly and macOS contain native libraries for other systems.
- `System.IO.Pipelines` 8.0.0: the .NET runtime contains a later version of this library.

This list is the result of a check on 2026-12-02. It is not legal advice. After each package update, check the list and the texts again.
