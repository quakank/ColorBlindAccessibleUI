using HarmonyLib;
using MCM.Abstractions.Base.Global;
using System;
using System.Reflection;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ViewModelCollection.HUD.KillFeed.General;

namespace ColorBlindAccessibleUI
{
    [HarmonyPatch(typeof(SPGeneralKillNotificationItemVM), "InitProperties")]
    internal class CasualtyLogPatch
    {
        [HarmonyPostfix]
        private static void Postfix(SPGeneralKillNotificationItemVM __instance, Agent affectedAgent)
        {
            Team team = affectedAgent.Team;
            Color backgroundColor;
            if (team != null && team.IsValid)
            {
                if (affectedAgent.Team.IsPlayerAlly)
                {
                    backgroundColor = GlobalSettings<MCMSettings>.Instance.CasualtyLogEnemy.SelectedValue.Color;
                }
                else
                {
                    backgroundColor = GlobalSettings<MCMSettings>.Instance.CasualtyLogAlly.SelectedValue.Color;
                }
                __instance.BackgroundColor = backgroundColor;
            }
        }
    }
}
