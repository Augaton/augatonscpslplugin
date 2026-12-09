using System.Collections.Generic;

namespace SCP500s.API
{
    public static partial class DefaultChaosOutcomes
    {
        private static void AddNeutral(List<ChaosOutcome> outcomes)
        {
            outcomes.Add(new ChaosOutcome
            {
                Key = "teleportation",
                Category = ChaosCategory.Neutral,
                Weight = 12,
                Message = Messages.Xerneas,
                Behaviour = PillBehaviour.RandomTeleport,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "permutation",
                Category = ChaosCategory.Neutral,
                Weight = 8,
                Message = Messages.Swap,
                Behaviour = PillBehaviour.Swap,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "invocation",
                Category = ChaosCategory.Neutral,
                Weight = 8,
                Message = Messages.Summon,
                Behaviour = PillBehaviour.Summon,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "retrecissement",
                Category = ChaosCategory.Neutral,
                Weight = 10,
                Message = Messages.Rakun,
                Behaviour = PillBehaviour.Shrink,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "agrandissement",
                Category = ChaosCategory.Neutral,
                Weight = 10,
                Message = Messages.Titan,
                Behaviour = PillBehaviour.Enlarge,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "deguisement",
                Category = ChaosCategory.Neutral,
                Weight = 8,
                Message = Messages.Disguise,
                Behaviour = PillBehaviour.Disguise,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "trahison",
                Category = ChaosCategory.Neutral,
                Weight = 4,
                Message = Messages.Lumien,
                Behaviour = PillBehaviour.Betrayal,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "renfort",
                Category = ChaosCategory.Neutral,
                Weight = 3,
                Message = Messages.ForceWave,
                Behaviour = PillBehaviour.ForceWave,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "flamant",
                Category = ChaosCategory.Neutral,
                Weight = 0,
                Message = Messages.Flamingo,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "BecomingFlamingo", Intensity = 1, Duration = 0f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "chamallow",
                Category = ChaosCategory.Neutral,
                Weight = 0,
                Message = Messages.Marshmallow,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "MarshmallowEffect", Intensity = 1, Duration = 0f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "ferraille",
                Category = ChaosCategory.Neutral,
                Weight = 0,
                Message = Messages.Metal,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Metal", Intensity = 1, Duration = 0f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "prisme",
                Category = ChaosCategory.Neutral,
                Weight = 10,
                Message = Messages.Prism,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "RainbowTaste", Intensity = 2, Duration = 45f },
                    new EffectEntry { Type = "Blurred", Intensity = 1, Duration = 45f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "blizzard",
                Category = ChaosCategory.Neutral,
                Weight = 0,
                Message = Messages.Snow,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Snowed", Intensity = 1, Duration = 40f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "sucre",
                Category = ChaosCategory.Neutral,
                Weight = 0,
                Message = Messages.Sugar,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "SugarRush", Intensity = 1, Duration = 25f },
                    new EffectEntry { Type = "SugarCrave", Intensity = 1, Duration = 25f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "brouillard",
                Category = ChaosCategory.Bad,
                Weight = 10,
                Message = Messages.Fog,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "FogControl", Intensity = 5, Duration = 30f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "spectre",
                Category = ChaosCategory.Neutral,
                Weight = 10,
                Message = Messages.Spectre,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Scp1576", Intensity = 1, Duration = 30f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "disco",
                Category = ChaosCategory.Neutral,
                Weight = 8,
                Message = Messages.Disco,
                Behaviour = PillBehaviour.DiscoLights,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "panne",
                Category = ChaosCategory.Neutral,
                Weight = 6,
                Message = Messages.Blackout,
                Behaviour = PillBehaviour.Blackout,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "souris",
                Category = ChaosCategory.Neutral,
                Weight = 6,
                Message = Messages.Mice,
                Behaviour = PillBehaviour.Mice,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "tantrum",
                Category = ChaosCategory.Neutral,
                Weight = 8,
                Message = Messages.Tantrum,
                Behaviour = PillBehaviour.Tantrum,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "feudartifice",
                Category = ChaosCategory.Neutral,
                Weight = 8,
                Message = Messages.Fireworks,
                Behaviour = PillBehaviour.Fireworks,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "annonce",
                Category = ChaosCategory.Neutral,
                Weight = 6,
                Message = Messages.Cassie,
                Behaviour = PillBehaviour.CassiePrank,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "contagion",
                Category = ChaosCategory.Neutral,
                Weight = 6,
                Message = Messages.Contagion,
                Behaviour = PillBehaviour.Contagion,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "RainbowTaste", Intensity = 2, Duration = 20f },
                    new EffectEntry { Type = "Blurred", Intensity = 1, Duration = 20f },
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "roulette",
                Category = ChaosCategory.Neutral,
                Weight = 8,
                Message = Messages.Roulette,
                Behaviour = PillBehaviour.RandomEffect,
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "tirelire",
                Category = ChaosCategory.Neutral,
                Weight = 8,
                Message = Messages.Coins,
                GrantedItems = new List<ItemType>
                {
                    ItemType.Coin,
                    ItemType.Coin,
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "friandise",
                Category = ChaosCategory.Neutral,
                Weight = 6,
                Message = Messages.Candy,
                GrantedItems = new List<ItemType>
                {
                    ItemType.SCP330,
                },
            });
            outcomes.Add(new ChaosOutcome
            {
                Key = "talkie",
                Category = ChaosCategory.Neutral,
                Weight = 6,
                Message = Messages.Radio,
                GrantedItems = new List<ItemType>
                {
                    ItemType.Radio,
                },
            });
        }
    }
}
