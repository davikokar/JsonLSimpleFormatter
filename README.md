# JsonLSimpleFormatter

A [Notepad++](https://notepad-plus-plus.org/) plugin, written in C#, for working with
**JSON Lines (JsonL)** documents. It parses each JSON record and can either expand it over
multiple indented lines or compact it back onto a single line.

## Features

- **Beautify** (`Ctrl+Alt+Shift+B`) – pretty-prints every JSON record with newlines and
  indentation. Records are separated by a blank line.
- **Linearize** (`Ctrl+Alt+Shift+L`) – compacts every JSON record back onto a single line,
  restoring the one-record-per-line JsonL layout.
- **About** – shows plugin information.

Both commands operate on the current selection when text is selected, otherwise on the whole
document, and are wrapped in a single undo action.

## Project layout

```
JsonLSimpleFormatter.sln
JsonLSimpleFormatter/
├── JsonLSimpleFormatter.csproj   # .NET Framework 4.8, x64 class library
├── UnmanagedExports.cs           # Native functions Notepad++ resolves by name
├── Main.cs                       # Menu registration + command handlers
├── JsonLFormatter.cs             # The formatting logic (no external dependencies)
├── Properties/AssemblyInfo.cs
└── PluginInfrastructure/         # Notepad++ / Scintilla interop boilerplate
    ├── NppPluginNETBase.cs
    ├── NppPluginNETHelper.cs
    ├── Win32.cs
    ├── Msgs_h.cs                 # Notepad++ messages / notifications
    ├── Scintilla_h.cs            # Scintilla messages
    ├── GatewayDomain.cs
    ├── NotepadPPGateway.cs
    └── ScintillaGateway.cs
JsonLSimpleFormatter.Tests/        # xUnit tests for the formatter (net8.0)
```

## Building

Notepad++ (64-bit) loads 64-bit plugin DLLs, so the project targets **x64**.
The native entry points are exported using the
[`UnmanagedExports`](https://www.nuget.org/packages/UnmanagedExports) package.

Using MSBuild (Visual Studio Developer Command Prompt):

```powershell
nuget restore JsonLSimpleFormatter.sln
msbuild JsonLSimpleFormatter.sln /p:Configuration=Release /p:Platform=x64
```

The output DLL is written to `JsonLSimpleFormatter/bin/x64/Release/JsonLSimpleFormatter.dll`.

> The `UnmanagedExports` package rewrites the assembly during the build, which requires the
> .NET Framework tooling (`ildasm`/`ilasm`). Build with the full MSBuild that ships with
> Visual Studio or the Build Tools, not `dotnet build`.

## Testing

The formatting logic is covered by an xUnit test project that compiles the formatter source
directly, so it has no dependency on the Notepad++ plugin build and runs on the modern SDK:

```powershell
dotnet test JsonLSimpleFormatter.Tests
```

## Installing

1. Create a folder named `JsonLSimpleFormatter` inside your Notepad++ `plugins` directory,
   e.g. `%ProgramFiles%\Notepad++\plugins\JsonLSimpleFormatter\`.
2. Copy `JsonLSimpleFormatter.dll` into that folder. The folder name **must** match the DLL name.
3. Restart Notepad++. The commands appear under **Plugins → JsonLSimpleFormatter**.

## Example

Starting from a JsonL file:

```json
{"id":1,"name":"Alice","tags":["a","b"]}
{"id":2,"name":"Bob","tags":[]}
```

After **Beautify**:

```json
{
  "id": 1,
  "name": "Alice",
  "tags": [
    "a",
    "b"
  ]
}

{
  "id": 2,
  "name": "Bob",
  "tags": []
}
```

Running **Linearize** on the beautified text restores the original one-record-per-line form.
