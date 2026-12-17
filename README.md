# ASP.NET Core Performance Lab

Compare a linear scan with an indexed lookup under identical ASP.NET Core routes and a repeatable local workload.

**[Read the walkthrough](walkthrough.md)** · [Najeeb Ullah](https://devhub.loadlinkerhub.com/author/najeeb-ullah) · MIT

## Run locally

From the repository root, use the .NET 10 SDK. The first restore uses NuGet. No credentials are required.

```sh
dotnet test tests/Tests.csproj -c Release
dotnet run --project src -c Release -- --measure
```

## How it works

```mermaid
flowchart TD
    Keys[Same key sequence] --> Scan[Array scan]
    Keys --> Index[Dictionary]
    Scan --> Check[Compare checksums]
    Index --> Check
    Check --> Median[Inspect median round time]
```

Start with [the implementation](src/Program.cs) and [the regression tests](tests/). This teaching project uses synthetic data. The walkthrough covers what to change before using the pattern in a deployed system.

## Contribute

Include a failing test or minimal reproduction, the SDK version and the expected result. Keep sample inputs synthetic.
