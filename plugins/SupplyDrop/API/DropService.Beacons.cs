using System;
using System.Collections.Generic;
using System.Linq;
using AugatonLib.Bus;
using AugatonLib.Chaos;
using AugatonLib.Random;
using AugatonLib.Runtime;
using AugatonLib.Spawning;
using AugatonLib.World;
using Cassie;
using CustomPlayerEffects;
using InventorySystem;
using InventorySystem.Items;
using InventorySystem.Items.Firearms.Attachments;
using LabApi.Features.Enums;
using LabApi.Features.Wrappers;
using MapGeneration;
using MEC;
using PlayerRoles;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;


namespace SupplyDrop.API
{
    public sealed partial class DropService
    {
        private void PlaceBeacon(DropProfile profile, Vector3 position)
        {
            if (!profile.EnableBeacon || position == Vector3.zero)
                return;

            if (!ColorUtility.TryParseHtmlString(profile.BeaconColor, out Color color))
                color = Color.white;

            LightSourceToy beacon = LightSourceToy.Create(position + (Vector3.up * 1.5f));

            if (beacon is null)
                return;

            beacon.Color = color;
            beacon.Intensity = 3f;
            beacon.Range = 12f;
            beacon.ShadowType = LightShadows.None;

            beacons.Add(beacon);

            pending.Add(Timing.CallDelayed(Mathf.Max(1f, profile.BeaconDuration), () =>
            {
                beacons.Remove(beacon);
                DestroyBeacon(beacon);
            }));
        }

        private static void DestroyBeacon(LightSourceToy beacon)
        {
            try
            {
                if (beacon is null || beacon.IsDestroyed)
                    return;

                beacon.Destroy();
            }
            catch (Exception e)
            {
                Logger.Error($"DropService.DestroyBeacon: {e}");
            }
        }
    }
}
