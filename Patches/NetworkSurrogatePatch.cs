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
    [HarmonyPatch(typeof(NetworkSurrogate), nameof(NetworkSurrogate.handleEvent))]
    static class NetworkSurrogatePatch
    {
        static bool Prefix(NetworkSurrogate __instance, GameEvent.GameEvent e)
        {
            System.Type type = e.GetType();
            if (type == typeof(NetworkMessageReceivedEvent))
            {
                NetworkMessageReceivedEvent networkMessageReceivedEvent = e as NetworkMessageReceivedEvent;
                if (networkMessageReceivedEvent.Message.msgType == NetMsgTypes.SetNetworkSurrogateVal)
                {
                    MsgSetNetworkSurrogateVal msgSetNetworkSurrogateVal = networkMessageReceivedEvent.ReadMessage as MsgSetNetworkSurrogateVal;
                    if (msgSetNetworkSurrogateVal.ValueType == MsgSetNetworkSurrogateVal.TRIGGER)
                    {
                        //skip the function if it was going to trigger a block over the network
                        return false;
                    }
                }
            }
            return true;
        }
        }
}