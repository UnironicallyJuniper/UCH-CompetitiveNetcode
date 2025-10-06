using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Linq;
using System.Reflection.Emit;
using GameEvent;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Networking;


namespace CompetitiveNetcode.Patches
{
    [HarmonyPatch(typeof(HockeyShooter), nameof(HockeyShooter.Start))]
    static class HockeyShooterPatch
    {
        static void Prefix(HockeyShooter __instance)
        {         
            // remove nonlocalplayers from layer mask
            __instance.puckInteractsLayers &= ~(1 << LayerMask.GetMask("NonLocalPlayer"));
        }
    }
}
