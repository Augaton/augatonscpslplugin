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
        private IEnumerator<float> WatchTrap(Vector3 anchor)
        {
            float end = Time.time + Config.TrapLifetimeSeconds;

            while (Time.time < end)
            {
                yield return Timing.WaitForSeconds(TrapTickSeconds);

                Player victim = FindHumanNear(anchor);

                if (victim is null)
                    continue;

                // Une grenade sans lanceur ne blesse personne si le tir allie est coupe : la victime en
                // devient le lanceur. Un lanceur est immunise contre son propre flash, qui s'applique donc a part.
                bool explosive = Chance.Roll(50f);
                Vector3 position = anchor + (Vector3.up * 0.5f);

                if (explosive)
                {
                    TimedGrenadeProjectile.SpawnActive(position, ItemType.GrenadeHE, victim, Config.TrapFuseSeconds);
                    yield break;
                }

                TimedGrenadeProjectile.SpawnActive(position, ItemType.GrenadeFlash, null, Config.TrapFuseSeconds);

                yield return Timing.WaitForSeconds(Config.TrapFuseSeconds);

                if (!victim.IsDestroyed && victim.IsAlive)
                    victim.EnableEffect<Flashed>(1, Config.TrapFlashSeconds);

                yield break;
            }
        }

        // Chemin chaud : Player.ReadyList allouerait un iterateur LINQ a chaque tick.
        private Player FindHumanNear(Vector3 anchor)
        {
            float rangeSquared = Config.TrapRange * Config.TrapRange;

            foreach (Player player in Player.Dictionary.Values)
            {
                if (player.IsPlayer && player.IsHuman && !player.IsTutorial && (player.Position - anchor).sqrMagnitude <= rangeSquared)
                    return player;
            }

            return null;
        }
    }
}
