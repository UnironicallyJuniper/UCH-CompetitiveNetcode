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
    [HarmonyPatch(typeof(Character), nameof(Character.SetLocalController))]
    static class LocalCharacterCollisionsAddBack
    {
        static void Postfix(Character __instance)
        {
            Debug.Log("Fixing local collisions...");
            Collider2D[] colliders = __instance.GetComponentsInChildren<Collider2D>();
            CheckCollidingPlayer[] playerColliders = __instance.GetComponentsInChildren<CheckCollidingPlayer>();
            CollisionTag[] collisionTags = __instance.GetComponentsInChildren<CollisionTag>();

            Debug.Log("De-Patched collisions for local... Colliders: " + colliders.Length + " pColliders: " + playerColliders.Length + " collisionTags: " + collisionTags.Length);

            foreach (var collider in colliders)
            {
                collider.tag = "Solid_Player";
            }

            foreach (var collider in playerColliders)
            {
                collider.tag = "Solid_Player";
            }

            foreach (var collisionTag in collisionTags)
            {
                collisionTag.bitMask = (TagComparer.Tag)160;
            }
        }
    }

    [HarmonyPatch(typeof(Character), nameof(Character.Start))]
    static class RemoveCharacterCollisions
    {
        static void Postfix(Character __instance)
        {
            Collider2D[] colliders = __instance.GetComponentsInChildren<Collider2D>();
            CheckCollidingPlayer[] playerColliders = __instance.GetComponentsInChildren<CheckCollidingPlayer>();
            CollisionTag[] collisionTags = __instance.GetComponentsInChildren<CollisionTag>();

            Debug.Log("Patched collisions for character... Colliders: " + colliders.Length + " pColliders: " + playerColliders.Length + " collisionTags: " + collisionTags.Length);

            foreach (var collider in colliders)
            {
                collider.tag = "Untagged";
            }

            foreach (var collider in playerColliders)
            {
                collider.tag = "Untagged";
            }

            foreach (var collisionTag in collisionTags)
            {
                collisionTag.bitMask = 0;
            }
        }
    }
}

