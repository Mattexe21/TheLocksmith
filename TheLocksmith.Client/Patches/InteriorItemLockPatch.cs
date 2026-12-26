using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace TheLocksmith.Client.Patches;

/// <summary>
/// Postfixes <see cref="TradingItemView.NewTradingItemView"/>.
/// <br/>
/// Without this, the keys rendered *inside* a trader-sold box behave like their own
/// purchasable offers instead of fixed contents of the box. This flags them as a "mod slot"
/// view (the mode used for weapon attachments, with the "Trader lock" tooltip) and disables
/// selecting them, for items in a Trader-owned view that sit inside another item.
/// </summary>
internal class InteriorItemLockPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TradingItemView), nameof(TradingItemView.NewTradingItemView));
    }

    [PatchPostfix]
    static void Postfix(TradingItemView __result, Item item, IItemOwner itemOwner)
    {
        // IL2CPP: ModSlotView/_canSelect are interop properties now, set them on the view
        // the method returns (was ref ___ModSlotView / ref ____canSelect field injection).
        if (__result == null || item == null || itemOwner == null)
        {
            return;
        }

        // Items dragged from the stash into the sell area have no CurrentAddress yet;
        // Item.Parent throws in that case, so bail out before touching it.
        if (item.CurrentAddress == null || __result.ModSlotView)
        {
            return;
        }

        var containerName = item.Parent?.ContainerName;
        bool isInsideSomething = containerName != null && containerName != "hideout" && containerName != "table";
        if (itemOwner.OwnerType != EOwnerType.Trader || !isInsideSomething)
        {
            return;
        }

        __result.ModSlotView = true;
        __result._canSelect = false;
    }
}
