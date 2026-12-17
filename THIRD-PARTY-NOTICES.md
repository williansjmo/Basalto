# Third-party notices

Basalto's published runtime libraries contain **no third-party runtime dependencies** beyond the .NET platform itself. The items below are used only at build, test and development time and are not redistributed as part of Basalto's packages.

| Component | Used for | License | Notes |
|---|---|---|---|
| [.NET SDK](https://github.com/dotnet/sdk) / ASP.NET Core / WPF (`net10.0`) | Build tooling, Blazor and Razor framework assemblies, WPF framework assemblies | MIT | Platform / framework dependency |
| [xUnit](https://github.com/xunit/xunit) | Unit tests | Apache-2.0 | Test only |
| [xunit.runner.visualstudio](https://github.com/xunit/visualstudio.xunit) | Test runner integration | Apache-2.0 | Test only |
| [Microsoft.NET.Test.Sdk](https://github.com/microsoft/vstest) | Test host | MIT | Test only |
| [coverlet.collector](https://github.com/coverlet-coverage/coverlet) | Coverage collection | MIT | Test only |

## Guidelines for contributors

- Do not add a third-party runtime dependency to a shipped Basalto package without an approved RFC/ADR and an entry in this file.
- Do not copy code, templates, icons, styles or APIs from commercial toolkits or projects with incompatible licenses. See `CONTRIBUTING.md` (provenance section).
- Assets (icons, illustrations) must be original or compatible with 0BSD and documented here with their license and attribution if required.
- This file must be updated in the same pull request that adds, removes or updates a development dependency.
