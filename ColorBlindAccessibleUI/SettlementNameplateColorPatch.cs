using HarmonyLib;
using MCM.Abstractions.Base.Global;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade.GauntletUI.Widgets.Nameplate;

namespace ColorBlindAccessibleUI
{
	[HarmonyPatch(typeof(SettlementNameplateWidget), "SetNameplateRelationType")]
	internal class SettlementNameplateColorPatch
	{
		[HarmonyPrefix]
		private static bool Prefix(SettlementNameplateItemWidget __instance, int type)
		{
			var item = (SettlementNameplateItemWidget)
				AccessTools.Property(typeof(SettlementNameplateWidget), "NameplateItem")
				?.GetValue(__instance);
			switch (type)
			{
				case 0:
					item.Color = Color.Black;
					return false;
				case 1:
					item.Color = GlobalSettings<MCMSettings>.Instance.FriendlyNameplateColor.SelectedValue.Color;
					return false;
				case 2:
					item.Color = GlobalSettings<MCMSettings>.Instance.EnemyNameplateColor.SelectedValue.Color;
					return false;
				default:
					return false;
			}
		}
	}
}
