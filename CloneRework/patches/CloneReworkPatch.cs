using System.Collections.ObjectModel;
using System.Reflection.Emit;
using HarmonyLib;
using CloneRework.Config;
using MegaCrit.Sts2.Core.Models.Events;
using MegaCrit.Sts2.Core.Events;
using MegaCrit.Sts2.Core.Models.Relics;
using System.Runtime.InteropServices;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.RelicPools;
using BaseLib.Utils.Patching;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.RestSite;
using MegaCrit.Sts2.Core.CardSelection;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace CloneRework.Patches;

/// <summary>
///     Ver.1
/// </summary>
internal static class CloneReworkPatch
{
    // Remove enchantment from Pael's Growth
    [HarmonyPatch]
    internal static class CloneReworkPatch_PaelsGrowth_AfterObtained
    {
        [HarmonyPatch(typeof(PaelsGrowth), "AfterObtained")]
        internal static bool Prefix(PaelsGrowth __instance, ref Task __result)
        {
            __result = Task.CompletedTask;
            return false;
        }
    }

    // Change rest site option
    [HarmonyPatch]
    internal static class CloneReworkPatch_CloneRestSiteOption_OnSelect
    {
        [HarmonyPatch(typeof(CloneRestSiteOption), "OnSelect")]
        internal static bool Prefix(CloneRestSiteOption __instance, ref Task<bool> __result)
        {
            __result = OnSelect(__instance);
            return false;
        }

        public static async Task<bool> OnSelect(CloneRestSiteOption __instance)
        {
            CardSelectorPrefs prefs = new CardSelectorPrefs(new LocString("card_selection", "TO_CLONE"), 1)
            {
                Cancelable = true,
                RequireManualConfirmation = true,

            };
            var _selection = await CardSelectCmd.FromDeckGeneric(__instance.Owner, prefs);
            if (!_selection.Any())
            {
                return false;
            }
            foreach (CardModel item in _selection)
            {
                CardModel card = __instance.Owner.RunState.CloneCard(item);
                List<CardPileAddResult> list = new List<CardPileAddResult>();
                list.Add(await CardPileCmd.Add(card, PileType.Deck));
                list.Add(list[0]);
                CardCmd.PreviewCardPileAdd(list, 1.2f, CardPreviewStyle.HorizontalLayout);
            }
            return true;
        }
    }
}