using UnrealBuildTool;
public class TerrainForgeToolset : ModuleRules
{
    public TerrainForgeToolset(ReadOnlyTargetRules Target) : base(Target)
    {
        PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;
        PublicDependencyModuleNames.AddRange(new string[] { "Core", "CoreUObject", "Engine", "TerrainForge", "ToolsetRegistry" });
        PrivateDependencyModuleNames.AddRange(new string[] { "UnrealEd", "Projects" });

        // UE 5.9 moved the async tool call result into the engine's AsyncFunctionResult module
        // (UToolCallAsyncResult became UAsyncFunctionResult); the result classes derive from it there.
        if (Target.Version.MajorVersion > 5 || (Target.Version.MajorVersion == 5 && Target.Version.MinorVersion >= 9))
        {
            PublicDependencyModuleNames.Add("AsyncFunctionResult");
        }
    }
}
