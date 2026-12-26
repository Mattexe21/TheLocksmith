using BepInEx;
using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using TheLocksmith.Client.Patches;

namespace TheLocksmith.Client;

[BepInPlugin("Mattexe.TheLocksmith.Client", "TheLocksmith.Client", "2.0.0")]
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
