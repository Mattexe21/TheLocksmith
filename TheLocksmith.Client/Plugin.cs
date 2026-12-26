using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using TheLocksmith.Client.Patches;

namespace TheLocksmith.Client;

// The Forge (sp-mod.com) requires the client GUID to match the mod's registered GUID
// (mattexe.thelocksmith, same as the server ModGuid). BepInEx and SPT GUIDs don't collide.
[BepInPlugin("Mattexe.TheLocksmith", "TheLocksmith.Client", "2.0.0")]
[BepInDependency("com.sptushonka.core")]
public class Plugin : BasePlugin
{
    public static ManualLogSource? LogSource;

    public override void Load()
    {
        LogSource = Log;
        try
        {
            new ContainerSchemePatch().Enable();
            new ContainerTransparencyPatch().Enable();
            new InteriorItemLockPatch().Enable();
            LogSource.LogInfo("TheLocksmith.Client: loaded, trader-sold filled containers patched.");
        }
        catch (System.Exception e)
        {
            LogSource.LogError("TheLocksmith.Client: patch failed to apply: " + e);
        }
    }
}
