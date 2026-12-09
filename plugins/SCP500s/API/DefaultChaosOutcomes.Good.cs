using System.Collections.Generic;

namespace SCP500s.API
{
    public static partial class DefaultChaosOutcomes
    {
        private static void AddGood(List<ChaosOutcome> outcomes)
        {
            outcomes.Add(new ChaosOutcome
            {
                Key = "soin",
                Category = ChaosCategory.Good,
                Weight = 12,
                Message = Messages.Panacea,
                CureNegativeEffects = true,
                Heal = 200f,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "vigueur",
                Category = ChaosCategory.Good,
                Weight = 10,
                Message = Messages.Yamato,
                MinimumMaxHealth = 150f,
                Heal = 150f,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "sprint",
                Category = ChaosCategory.Good,
                Weight = 12,
                Message = Messages.Sonic,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "MovementBoost", Intensity = 30, Duration = 10f },
                    new EffectEntry { Type = "Invigorated", Intensity = 1, Duration = 10f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "voile",
                Category = ChaosCategory.Good,
                Weight = 10,
                Message = Messages.Shadow,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Ghostly", Intensity = 1, Duration = 8f },
                    new EffectEntry { Type = "SilentWalk", Intensity = 10, Duration = 8f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "blindage",
                Category = ChaosCategory.Good,
                Weight = 8,
                Message = Messages.Armor,
                GrantedItems = new List<ItemType> { ItemType.ArmorHeavy },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "arsenal",
                Category = ChaosCategory.Good,
                Weight = 6,
                Message = Messages.Arsenal,
                GrantOneRandomItem = true,
                GrantedItems = new List<ItemType>
                {
                    ItemType.GunCOM18,
                    ItemType.GunFSP9,
                    ItemType.GunCrossvec,
                    ItemType.GunE11SR,
                    ItemType.GunAK,
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "nyctalope",
                Category = ChaosCategory.Good,
                Weight = 10,
                Message = Messages.NightVision,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "NightVision", Intensity = 50, Duration = 60f },
                    new EffectEntry { Type = "FocusedVision", Intensity = 1, Duration = 60f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "passepartout",
                Category = ChaosCategory.Good,
                Weight = 4,
                Message = Messages.Passepartout,
                GrantedItems = new List<ItemType> { ItemType.KeycardO5 },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "cuirasse",
                Category = ChaosCategory.Good,
                Weight = 8,
                Message = Messages.Juggernaut,
                MinimumMaxHealth = 200f,
                Heal = 200f,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "BodyshotReduction", Intensity = 4, Duration = 45f },
                    new EffectEntry { Type = "DamageReduction", Intensity = 40, Duration = 45f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "regeneration",
                Category = ChaosCategory.Good,
                Weight = 10,
                Message = Messages.Regeneration,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "AnomalousRegeneration", Intensity = 1, Duration = 20f },
                    new EffectEntry { Type = "Vitality", Intensity = 1, Duration = 20f },
                },
                RegenerationPerSecond = 3f,
                RegenerationSeconds = 20f,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "cola",
                Category = ChaosCategory.Good,
                Weight = 6,
                Message = Messages.Cola,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Scp207", Intensity = 1, Duration = 0f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "carapace",
                Category = ChaosCategory.Good,
                Weight = 10,
                Message = Messages.Shield,
                ArtificialHealth = 50f,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "ravitaillement",
                Category = ChaosCategory.Good,
                Weight = 8,
                Message = Messages.Ammo,
                Behaviour = PillBehaviour.AmmoRefill,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "radar",
                Category = ChaosCategory.Good,
                Weight = 8,
                Message = string.Empty,
                Behaviour = PillBehaviour.ScpRadar,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "recensement",
                Category = ChaosCategory.Good,
                Weight = 8,
                Message = string.Empty,
                Behaviour = PillBehaviour.Census,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "promotion",
                Category = ChaosCategory.Good,
                Weight = 5,
                Message = Messages.Promotion,
                Behaviour = PillBehaviour.KeycardUpgrade,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "sourdine",
                Category = ChaosCategory.Good,
                Weight = 8,
                Message = Messages.Silence,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "SilentWalk", Intensity = 10, Duration = 45f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "camouflage",
                Category = ChaosCategory.Good,
                Weight = 8,
                Message = Messages.Camouflage,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Fade", Intensity = 180, Duration = 25f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "marathon",
                Category = ChaosCategory.Good,
                Weight = 8,
                Message = Messages.Marathon,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Invigorated", Intensity = 1, Duration = 45f },
                    new EffectEntry { Type = "MovementBoost", Intensity = 10, Duration = 45f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "clairvoyance",
                Category = ChaosCategory.Good,
                Weight = 8,
                Message = Messages.Clairvoyance,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "FogControl", Intensity = 1, Duration = 45f },
                },
            });
        }
    }
}
