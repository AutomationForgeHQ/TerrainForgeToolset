# TerrainForgeToolset

Every released version of TerrainForgeToolset, newest first. A release publishes **one** section of this
file — the one whose heading matches its tag — as its release notes. Write for someone who
installs the plugin, not for the commit log.

Headings are `## <x.y.z> — <date>`. Use `Added` / `Changed` / `Fixed` / `Compatibility` /
`Known issues`, only the ones that apply. A version that has not shipped says `unreleased`
in place of the date; set the date when it is tagged.

## 0.1.3 — 2026-12-28

**For TerrainForge 0.3.0 and Unreal Engine 5.9.** Requires TerrainForge 0.3.0.

### Compatibility
- Builds on Unreal Engine 5.9, where the engine renamed the async tool result (`UToolCallAsyncResult` became `UAsyncFunctionResult`, in the new AsyncFunctionResult module). The result classes derive from whichever one the engine has; tools, results and schemas are unchanged. No change on 5.8.
- Update it together with TerrainForge 0.3.0.

## 0.1.2 — 2026-12-22

**Agent tools for what is new in TerrainForge 0.2.1:** updating the paint masks of an imported level, water looks, and
the Shader Model 6 setting Nanite terrain needs. Requires TerrainForge 0.2.1.

### Added
- **Level mask tools.** `PreviewLevelMasks` lists the levels imported from a definition and shows what an update would
  overwrite; `UpdateLevelMasks` replaces the named paint layers with the current take's masks. Layers painted by hand
  are refused unless `bOverwritePainted` is true. So are layers where hand painting cannot be recognised, because the
  take the level was imported from is gone; `PreviewLevelMasks` warns about it.
- **Enable Nanite Shader Model** tool: adds Shader Model 6 to the project's D3D12 targeted shader formats (keeping the
  others) so Nanite terrain renders on Windows; the editor must restart afterwards.

- **Water look tools.** `ImportNewLevelWithWaterLook` imports with a chosen water look, `ListWaterLooks` lists the
  looks with a sentence each, and `ApplyWaterLook` gives named lakes and rivers of the open level (or all of them)
  another look. `ImportNewLevel` keeps its parameters and now gives the water the default look, Alpine; before, it
  used the Water plugin's own materials (the look `Engine`).

### Changed
- **`ImportNewLevel`** and `ImportNewLevelWithWaterLook` with Nanite are refused with what to do when the project does
  not target Shader Model 6 on Windows: call Enable Nanite Shader Model, or import with `bNanite` false.

### Fixed
- A Blueprint-only game with this plugin enabled no longer aborts at start with "missing dependency ToolsetRegistry":
  the agent-tools dependency is now limited to the editor.

## 0.1.1 — 2026-11-20

Released with TerrainForge 0.2.0, which adds the Lite and Full tiers. The toolset itself has no tiers and stays free
and open source: in Lite, TerrainForge refuses what is over the limits, and the tools now pass on its reason.

### Fixed
- **Generate Terrain and Import New Level return the reason** a build or an import could not start (a TerrainForge
  Lite limit, a graph error, an unsaved map, ...), as TerrainForge reports it, in place of a general sentence.
- **Export Assets says its reason once**, not twice.
- **Create Definition From Preset creates no asset** when TerrainForge cannot open the preset.

### Changed
- **The agent skills say what Lite allows**, so an agent plans a terrain that the running tier can build.

### Compatibility
- **Needs TerrainForge 0.2.0 or later.** It calls TerrainForge's preset check and reads the import result's error,
  which 0.1.0 does not have.

## 0.1.0 — 2026-10-29

**The first release**, alongside the TerrainForge 0.1.0 preview. Agent access to TerrainForge through Unreal Engine
5.8's toolset registry and MCP.

### Added
- **44 typed tools** over the same API the TerrainForge editor uses: definitions and presets, graph editing with
  revision checks, node previews, raster and project import, builds, GIS discovery and import, requirement profiles,
  location checks, level projects, export bindings and import into a new level.
- **Asynchronous results** for the long calls (builds, previews, imports, GIS jobs), typed like every other result.
- **Eight native agent skills**: authoring, generation, import, water, troubleshooting, graph editing, GIS and
  export. They are discovered automatically.
- **Safe by design.** No tool deletes a definition, a take or a map, overwrites a level, or writes a credential.

### Compatibility
- **Unreal Engine 5.8, editor only.**
- **Needs TerrainForge 0.1.0** and the engine's ToolsetRegistry plugin. An MCP client connects through the engine's
  Model Context Protocol plugin.
- **The GIS tools need internet access** to the data providers. Every other tool works offline.
