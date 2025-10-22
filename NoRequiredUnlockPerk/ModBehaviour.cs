using System;
using System.Reflection;
using Duckov.PerkTrees;
using HarmonyLib;
using UnityEngine;

namespace NoRequiredUnlockPerk
{
    public class ModBehaviour : Duckov.Modding.ModBehaviour
    {
        private Harmony? _harmony = null;

        protected override void OnAfterSetup()
        {
            Debug.Log("NoRequiredUnlockPerk模组：OnAfterSetup方法被调用");
            if (_harmony != null)
            {
                Debug.Log("NoRequiredUnlockPerk模组：已修补 先卸载");
                _harmony.UnpatchAll();
            }

            Debug.Log("NoRequiredUnlockPerk模组：执行修补");
            _harmony = new Harmony("Lexcellent.NoRequiredUnlockPerk");
            _harmony.PatchAll(Assembly.GetExecutingAssembly());
            Debug.Log("NoRequiredUnlockPerk模组：修补完成");
        }

        protected override void OnBeforeDeactivate()
        {
            Debug.Log("NoRequiredUnlockPerk模组：OnBeforeDeactivate方法被调用");
            Debug.Log("NoRequiredUnlockPerk模组：执行取消修补");
            if (_harmony != null)
            {
                _harmony.UnpatchAll();
            }

            Debug.Log("NoRequiredUnlockPerk模组：执行取消修补完毕");
        }
    }

    [HarmonyPatch(typeof(Perk))]
    public static class PerkPatch
    {
        [HarmonyPatch("CheckAndPay")]
        [HarmonyPrefix]
        public static bool PrefixCheckAndPay(Perk __instance,ref bool __result)
        {
            try
            {
                // 直接返回true，跳过原方法执行
                __result = true;
                return false; // 跳过原方法
            }
            catch (Exception e)
            {
                Debug.Log($"NoRequiredUnlockPerk模组：错误：{e.Message}");
                return true; // 如果出错，继续执行原方法
            }
        }
    }
    [HarmonyPatch(typeof(PerkRequirement))]
    public static class PerkRequirementPatch
    {
        [HarmonyPatch("AreSatisfied")]
        [HarmonyPrefix]
        public static bool PrefixAreSatisfied(PerkRequirement __instance,ref bool __result)
        {
            try
            {
                // 直接返回true，跳过原方法执行
                __result = true;
                return false; // 跳过原方法
            }
            catch (Exception e)
            {
                Debug.Log($"NoRequiredUnlockPerk模组：错误：{e.Message}");
                return true; // 如果出错，继续执行原方法
            }
        }
    }
}