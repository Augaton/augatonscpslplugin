using System.Collections.Generic;

namespace SCP500s.API
{
    public static partial class DefaultChaosOutcomes
    {
        private static void AddBad(List<ChaosOutcome> outcomes)
        {
            outcomes.Add(new ChaosOutcome
            {
                Key = "poison",
                Category = ChaosCategory.Bad,
                Weight = 12,
                Message = Messages.Poison,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Poisoned", Intensity = 1, Duration = 10f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "cecite",
                Category = ChaosCategory.Bad,
                Weight = 12,
                Message = Messages.Blind,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Blindness", Intensity = 1, Duration = 8f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "surdite",
                Category = ChaosCategory.Bad,
                Weight = 12,
                Message = Messages.Deaf,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Deafened", Intensity = 1, Duration = 12f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "commotion",
                Category = ChaosCategory.Bad,
                Weight = 10,
                Message = Messages.Concussion,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Concussed", Intensity = 1, Duration = 6f },
                    new EffectEntry { Type = "Flashed", Intensity = 1, Duration = 4f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "hemorragie",
                Category = ChaosCategory.Bad,
                Weight = 10,
                Message = Messages.Bleed,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Bleeding", Intensity = 1, Duration = 15f },
                    new EffectEntry { Type = "Hemorrhage", Intensity = 1, Duration = 15f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "brulure",
                Category = ChaosCategory.Bad,
                Weight = 8,
                Message = Messages.Burn,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Burned", Intensity = 1, Duration = 10f },
                },
                Damage = 20f,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "asphyxie",
                Category = ChaosCategory.Bad,
                Weight = 8,
                Message = Messages.Asphyxia,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Asphyxiated", Intensity = 1, Duration = 12f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "corrosion",
                Category = ChaosCategory.Bad,
                Weight = 6,
                Message = Messages.Corrosion,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Corroding", Intensity = 1, Duration = 8f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "hypothermie",
                Category = ChaosCategory.Bad,
                Weight = 8,
                Message = Messages.Hypothermia,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Hypothermia", Intensity = 1, Duration = 20f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "traumatisme",
                Category = ChaosCategory.Bad,
                Weight = 8,
                Message = Messages.Trauma,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Traumatized", Intensity = 1, Duration = 25f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "lenteur",
                Category = ChaosCategory.Bad,
                Weight = 10,
                Message = Messages.Sluggish,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Disabled", Intensity = 1, Duration = 20f },
                    new EffectEntry { Type = "Exhausted", Intensity = 1, Duration = 20f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "maladresse",
                Category = ChaosCategory.Bad,
                Weight = 8,
                Message = Messages.Butterfingers,
                DropInventory = true,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "entrave",
                Category = ChaosCategory.Bad,
                Weight = 10,
                Message = Messages.Ensnared,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Ensnared", Intensity = 1, Duration = 5f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "amnesie",
                Category = ChaosCategory.Bad,
                Weight = 8,
                Message = Messages.Amnesia,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "AmnesiaItems", Intensity = 1, Duration = 15f },
                    new EffectEntry { Type = "AmnesiaVision", Intensity = 1, Duration = 8f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "strangulation",
                Category = ChaosCategory.Bad,
                Weight = 6,
                Message = Messages.Strangled,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Strangled", Intensity = 1, Duration = 6f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "anticola",
                Category = ChaosCategory.Good,
                Weight = 6,
                Message = Messages.AntiCola,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "AntiScp207", Intensity = 1, Duration = 0f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "souillure",
                Category = ChaosCategory.Bad,
                Weight = 8,
                Message = Messages.Stain,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Stained", Intensity = 1, Duration = 20f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "gouffre",
                Category = ChaosCategory.Bad,
                Weight = 8,
                Message = Messages.Sinkhole,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Sinkhole", Intensity = 1, Duration = 10f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "dimension",
                Category = ChaosCategory.Bad,
                Weight = 3,
                Message = Messages.Pocket,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "PocketCorroding", Intensity = 1, Duration = 1f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "godkill",
                Category = ChaosCategory.Bad,
                Weight = 3,
                Message = Messages.SkyLaunch,
                Behaviour = PillBehaviour.SkyLaunch,
            });
        }
    }
}
