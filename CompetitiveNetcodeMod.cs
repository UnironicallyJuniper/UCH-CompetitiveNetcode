using BepInEx;
using HarmonyLib;
using UnityEngine;
using System.Reflection;
using UnityEngine.SceneManagement;

[assembly: AssemblyVersion("0.1")]
[assembly: AssemblyInformationalVersion("0.1")]

namespace CompetitiveNetcode
{
    [BepInPlugin("CompetitiveNetcode", "CompetitiveNetcode", "0.1")]
    public class CompetitiveNetcodeMod : BaseUnityPlugin
    {
        void Awake()
        {
            Debug.Log("CompetitiveNetcode mod loaded!");
            new Harmony("CompetitiveNetcode").PatchAll();
        }
    }
}