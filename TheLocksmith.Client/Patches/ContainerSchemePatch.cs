using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using EFT.Trading;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace TheLocksmith.Client.Patches;

/// <summary>
/// Postfixes <see cref="Assortment.GetSchemeForItem"/>.
/// <br/>
/// The game's own <c>Item.IsExchangeable</c> check returns <c>false</c> for any
/// <c>CompoundItem</c> that is not empty, and <c>GetSchemeForItem</c> bails out to <c>null</c>
/// before touching its <c>_schemes</c> dictionary -- so a trader-sold container with items
/// inside never gets a price. This postfix falls back to that same dictionary lookup.
/// (Still the case on EFT 1.3.5: method and <c>_schemes</c> verified in the 1.3.5 interop.)
/// </summary>
internal class ContainerSchemePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Assortment), nameof(Assortment.GetSchemeForItem));
    }

    [PatchPostfix]
    static void Postfix(ref BarterScheme __result, Assortment __instance, Item item)
    {
        if (__result != null || item == null)
        {
            return;
        }

        // IL2CPP: _schemes is a game Dictionary<string, BarterScheme>, readable directly.
        if (__instance._schemes != null && __instance._schemes.TryGetValue(item.Id, out var scheme))
        {
            __result = scheme;
        }
    }
}
