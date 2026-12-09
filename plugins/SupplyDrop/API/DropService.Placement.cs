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
        private int PlaceItems(DropProfile profile, Vector3? forcedPosition, Vector3 anchor, out int attempted)
        {
            Vector3 lift = Vector3.up * Config.SpawnHeightOffset;
            int spawned = 0;

            attempted = 0;

            foreach (DropItem entry in profile.Items)
            {
                if (entry is null || entry.Item == ItemType.None || entry.Quantity <= 0)
                    continue;

                Vector3 origin = forcedPosition ?? ResolvePosition(profile, entry.Item, anchor);
                int chance = Mathf.Clamp(entry.Chance, 0, 100);

                for (int i = 0; i < entry.Quantity; i++)
                {
                    if (spawned >= Config.MaxItemsPerDrop)
                    {
                        Logger.Warn($"Largage \"{profile.Key}\" tronque a {Config.MaxItemsPerDrop} objets (max_items_per_drop).");
                        return spawned;
                    }

                    attempted++;

                    if (UnityEngine.Random.Range(0, 100) >= chance)
                        continue;

                    if (SpawnPickup(entry.Item, Scatter(origin, profile.ScatterRadius) + lift))
                        spawned++;
                }
            }

            return spawned;
        }

        // Le mutateur retire ces objets de la carte : les largages en rendent un peu, sans annuler la regle.
        private void PlaceMutatorBonus(DropProfile profile, Vector3? forcedPosition, Vector3 anchor)
        {
            List<ItemType> bonus = activeMutator == "ScarceAmmo" ? Config.ScarceAmmoBonus
                : activeMutator == "ScarceMedical" ? Config.ScarceMedicalBonus
                : null;

            if (bonus is null)
                return;

            foreach (ItemType type in bonus)
            {
                Vector3 origin = forcedPosition ?? ResolvePosition(profile, type, anchor);

                SpawnPickup(type, Scatter(origin, profile.ScatterRadius) + (Vector3.up * Config.SpawnHeightOffset));
            }
        }

        private void PlacePills(DropProfile profile, Vector3? forcedPosition, Vector3 anchor)
        {
            Vector3 origin = forcedPosition ?? ResolvePosition(profile, ItemType.SCP500, anchor);

            for (int i = 0; i < profile.PillDraws; i++)
            {
                if (UnityEngine.Random.Range(0, 100) >= profile.PillChance)
                    continue;

                Vector3 position = Scatter(origin, profile.ScatterRadius) + (Vector3.up * Config.SpawnHeightOffset);

                if (PluginBus.Publish(BusTopics.PillSpawnRequested, Plugin.BusOwner, position) == 0)
                    return;
            }
        }

        private static bool SpawnPickup(ItemType type, Vector3 position)
        {
            Pickup pickup = Pickup.Create(type, position, Quaternion.identity, Vector3.one, false);

            if (pickup is null)
                return false;

            if (pickup is FirearmPickup firearm)
                LoadFirearm(firearm);

            pickup.Spawn();
            return true;
        }

        private static void LoadFirearm(FirearmPickup firearm)
        {
            // Un pickup cree de zero a un chargeur vide. OnDistributed le remplit comme une arme de la carte,
            // mais tirerait des accessoires au hasard si aucun code n'etait deja enregistre pour ce numero de serie.
            firearm.AttachmentCode = AttachmentPreview.Get(firearm.Type, 0u, true).GetCurrentAttachmentsCode();
            firearm.Base.OnDistributed();
        }

        private static Vector3 ResolvePosition(DropProfile profile, ItemType type, Vector3 anchor)
        {
            InventoryItemLoader.AvailableItems.TryGetValue(type, out ItemBase template);
            ItemCategory category = template is null ? ItemCategory.None : template.Category;

            if (category == ItemCategory.Ammo && profile.AmmoPosition != Vector3.zero)
                return profile.AmmoPosition;

            if (category == ItemCategory.Armor && profile.ArmorPosition != Vector3.zero)
                return profile.ArmorPosition;

            if ((IsWeapon(type, template) || IsThrowable(type)) && profile.WeaponPosition != Vector3.zero)
                return profile.WeaponPosition;

            if (IsGear(type, category) && profile.ItemPosition != Vector3.zero)
                return profile.ItemPosition;

            return anchor;
        }

        private static bool IsWeapon(ItemType type, ItemBase template)
        {
            return template is InventorySystem.Items.Firearms.Firearm
                || type is ItemType.MicroHID or ItemType.Jailbird or ItemType.SCP1509;
        }

        private static bool IsThrowable(ItemType type)
        {
            return type is ItemType.GrenadeHE
                or ItemType.GrenadeFlash
                or ItemType.SCP018
                or ItemType.SCP2176
                or ItemType.Snowball
                or ItemType.Coal
                or ItemType.SpecialCoal;
        }

        private static bool IsGear(ItemType type, ItemCategory category)
        {
            return category is ItemCategory.Keycard or ItemCategory.Medical or ItemCategory.SCPItem
                || type is ItemType.Radio or ItemType.Flashlight;
        }
    }
}
