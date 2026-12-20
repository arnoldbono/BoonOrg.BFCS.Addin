# BoonOrg.Bfcs

BoonOrg.Bfcs provides add-in modules for BFCS, including:

- Mathematical expressions and position-dependent evaluation.
- 3D mathematical objects, including vectors, matrices, curves, surfaces, and trajectories.
- Vector-field integration, integration pipelines, singularity detection, and isoline finding.
- Geometry conversion and mesh operations, with module registration and storage support.

## Building

The projects target `net11.0` and require the **.NET 11 SDK**. The runtime alone is not enough to build them. Check the selected SDK with `dotnet --version`; it should report version 11.x. The packaging project targets .NET 9, so its reference packs must also be available for restore.

Restore also requires `BoonOrg.Core` 1.7.0. Make its NuGet package available through a configured NuGet source. Other dependencies are restored from the configured NuGet sources. Mapack is built from the vendored source as part of the BFCS solution; its 5.0.0 package is needed by consumers of the BFCS package.

### VS Code

Run **Tasks: Run Task** and select **repack BoonOrg.Bfcs**, then choose `x64` or `arm64`. The task builds the BFCS solution, including Mapack, and creates both packages in `..\BoonOrg\LocalPackages`. It deletes the existing Mapack 5.0.0 and BoonOrg.Bfcs 1.7.0 packages from that folder before repacking.

### Command line

From the repository root, for example in PowerShell, run the following for `x64`. Replace every `x64` with `arm64` for an ARM64 build.

```powershell
dotnet build .\pack\BoonOrg.Bfcs.slnx -c Debug -p:Platform=x64 -f:net11.0
```

The solution also builds the expressions unit-test project; building it does not run the tests. To create both packages after building, run:

```powershell
dotnet pack .\Vendor\mapack\Mapack.Pack.csproj -c Debug -p:Platform=x64 -p:NuspecProperties=platform=x64 -o ..\BoonOrg\LocalPackages
dotnet pack .\pack\BoonOrg.Bfcs.Pack.csproj -c Debug -p:Platform=x64 -o ..\BoonOrg\LocalPackages
```

Use the same platform for every command. The BFCS pack project derives its nuspec platform from `Platform` unless `NuspecProperties` is explicitly supplied. Both nuspecs currently package Debug outputs. If a consumer has a previously cached Mapack 5.0.0 package that differs from the newly packed version, ensure it restores the intended package.
