using System.Runtime.CompilerServices;
using CUCoreLib.Helpers;
using HarmonyLib;
using LiteNetLib;
using LiteNetLib.Utils;
using Together;
using UnityEngine;

namespace NewFirearms
{
    internal static class LabEscapeNetwork
    {
        private const string GuardKilledMessage = "NewFirearms_LabGuardKilled";

        internal static void Install(Harmony harmony)
        {
            if (GameBuildInfo.IsFullGame) InstallFullGame(harmony);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void InstallFullGame(Harmony harmony)
        {
            Multiplayer.RegisterCustomClientReceiver(GuardKilledMessage, ReceiveGuardKilled);
            harmony.Patch(AccessTools.Method(typeof(GuardScript), nameof(GuardScript.Die)),
                prefix: new HarmonyMethod(typeof(LabEscapeNetwork), nameof(BeforeGuardDeath)),
                postfix: new HarmonyMethod(typeof(LabEscapeNetwork), nameof(AfterGuardDeath)));

            // Together also applies native players' building hits outside TurretScript.Shoot.
            var nativeBuildingHit = AccessTools.Method(typeof(TurretScript_Shoot_MultiplayerPatch),
                "Stolen_ShootApplyDamageBuilding", new[] { typeof(BuildingEntity), typeof(TrackerGunScript) });
            if (nativeBuildingHit != null && nativeBuildingHit.ReturnType == typeof(float))
                harmony.Patch(nativeBuildingHit, postfix: new HarmonyMethod(typeof(LabEscapeNetwork), nameof(AfterNativeBuildingHit)));
            else
                Debug.LogWarning("[NewFirearms] Together's native gun damage hook is unavailable. Native shots may miss guard kill credit.");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void BeginAsShooter(Body shooter)
        {
            if (shooter == null || !shooter.TryGetNetBody(out var netShooter) || netShooter == null) return;

            // Together checks the active shooter for chip status and broadcasts the escape.
            var previousShooter = TurretScript_Shoot_MultiplayerPatch.LastActiveShooter;
            TurretScript_Shoot_MultiplayerPatch.LastActiveShooter = netShooter;
            try
            {
                NativeGameFeatures.BeginLabEscape();
            }
            finally
            {
                TurretScript_Shoot_MultiplayerPatch.LastActiveShooter = previousShooter;
            }
        }

        private static void AfterNativeBuildingHit(BuildingEntity __0, float __result)
        {
            if (Plugin.IsHost() && __result > 0f && __0 != null)
                NativeGameFeatures.MarkPlayerHitOnGuard(__0);
        }

        private static void BeforeGuardDeath(out bool __state)
        {
            __state = Plugin.IsHost() && !GuardScript.anyGuardKilled;
        }

        private static void AfterGuardDeath(bool __state)
        {
            if (!__state || !GuardScript.anyGuardKilled) return;
            var writer = Multiplayer.CreateNamedWriter(GuardKilledMessage);
            Net.Server_SendToClients(DeliveryMethod.ReliableOrdered, in writer, ServerMain.AllClientIdsExceptHost);
        }

        private static void ReceiveGuardKilled(NetDataReader reader)
        {
            if (Net.IsRunning && Net.IsClient) GuardScript.anyGuardKilled = true;
        }
    }
}
