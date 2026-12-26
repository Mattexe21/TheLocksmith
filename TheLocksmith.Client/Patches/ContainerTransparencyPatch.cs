using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace TheLocksmith.Client.Patches;

/// <summary>
/// Postfixes <see cref="TradingItemView.SetContainerCanvasGroup"/>.
/// <br/>
/// Any container with at least one non-empty grid cell gets locked/greyed out -- for every
/// <c>TradingItemView</c>, not just trader-owned ones. We undo it only for items owned by a
/// Trader, so player stash/ground containers keep their normal "has stuff inside" look.
/// </summary>
internal class ContainerTransparencyPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TradingItemView), nameof(TradingItemView.SetContainerCanvasGroup));
    }

    [PatchPostfix]
    static void Postfix(TradingItemView __instance)
    {
        // IL2CPP: private fields are public properties on the interop type (was ____ownerType).
        if (__instance._ownerType != EOwnerType.Trader)
        {
            return;
        }

        __instance.CanvasGroup.SetUnlockStatus(true, false);
    }
}
