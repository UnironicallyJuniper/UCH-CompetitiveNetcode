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
    [HarmonyPatch(typeof(Projectile), nameof(Projectile.handleEvent))]
    static class ProjectilePatch
    {
        static bool Prefix(Projectile __instance, GameEvent.GameEvent e)
        {
            System.Type type = e.GetType();

            if (type == typeof(NetworkMessageReceivedEvent))
            {
                // skip resolution if projectile was being triggered over network
                return false;
            }
            else
            {
                return true;
            }
        }
    }
}
