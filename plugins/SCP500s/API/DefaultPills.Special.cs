using System.Collections.Generic;

namespace SCP500s.API
{
    public static partial class DefaultPills
    {
        private static void AddSpecial(List<PillDefinition> pills)
        {
            pills.Add(new PillDefinition
            {
                Id = 8000,
                Key = "lumien",
                DisplayName = "SCP500-Lumien",
                Description = "Vous fait passer definitivement dans le camp adverse.",
                GlowColor = "#DC143C",
                SpawnWeight = 4,
                MaxPerRound = 1,
                Message = Messages.Lumien,
                Behaviour = PillBehaviour.Betrayal,
            });
            pills.Add(new PillDefinition
            {
                Id = 7,
                Key = "xerneas",
                DisplayName = "SCP500-Xerneas",
                Description = "Teleportation definitive dans une salle au hasard.",
                GlowColor = "#0000FF",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Xerneas,
                Behaviour = PillBehaviour.RandomTeleport,
            });
            pills.Add(new PillDefinition
            {
                Id = 12,
                Key = "disguise",
                DisplayName = "SCP500-47",
                Description = "Vous donne l'apparence d'un SCP jusqu'a votre mort.",
                GlowColor = "#DA70D6",
                SpawnWeight = 6,
                MaxPerRound = 2,
                Message = Messages.Disguise,
                Behaviour = PillBehaviour.Disguise,
            });
            pills.Add(new PillDefinition
            {
                Id = 42,
                Key = "wave",
                DisplayName = "SCP500-Renfort",
                Description = "Declenche immediatement une vague de renfort, camp tire au sort.",
                GlowColor = "#FFA07A",
                SpawnWeight = 3,
                MaxPerRound = 1,
                Message = Messages.ForceWave,
                Behaviour = PillBehaviour.ForceWave,
            });
            pills.Add(new PillDefinition
            {
                Id = 6,
                Key = "rakun",
                DisplayName = "SCP500-Rakun",
                Description = "Retrecit votre corps jusqu'a votre prochaine reapparition.",
                GlowColor = "#9400D3",
                SpawnWeight = 8,
                MaxPerRound = 1,
                Message = Messages.Rakun,
                Behaviour = PillBehaviour.Shrink,
            });
            pills.Add(new PillDefinition
            {
                Id = 43,
                Key = "titan",
                DisplayName = "SCP500-Titan",
                Description = "Vous agrandit jusqu'a votre prochaine reapparition.",
                GlowColor = "#DAA520",
                SpawnWeight = 8,
                MaxPerRound = 1,
                Message = Messages.Titan,
                Behaviour = PillBehaviour.Enlarge,
            });
            pills.Add(new PillDefinition
            {
                Id = 44,
                Key = "flamingo",
                DisplayName = "SCP500-Flamant",
                Description = "Vous transforme en flamant rose jusqu'a la mort. Evenementiel : Noel et premier avril uniquement.",
                IsEnabled = false,
                GlowColor = "#FF77A8",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Flamingo,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "BecomingFlamingo", Intensity = 1, Duration = 0f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 45,
                Key = "marshmallow",
                DisplayName = "SCP500-Chamallow",
                Description = "Vous transforme en guimauve jusqu'a la mort. Evenementiel : Halloween uniquement.",
                IsEnabled = false,
                GlowColor = "#FFF0F5",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Marshmallow,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "MarshmallowEffect", Intensity = 1, Duration = 0f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 46,
                Key = "metal",
                DisplayName = "SCP500-Ferraille",
                Description = "Votre peau devient metallique jusqu'a la mort. Evenementiel : Halloween uniquement.",
                IsEnabled = false,
                GlowColor = "#B0C4DE",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Metal,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Metal", Intensity = 1, Duration = 0f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 47,
                Key = "prism",
                DisplayName = "SCP500-Prisme",
                Description = "Le monde prend toutes les couleurs a la fois.",
                GlowColor = "#FF00AA",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Prism,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "RainbowTaste", Intensity = 2, Duration = 45f },
                    new EffectEntry { Type = "Blurred", Intensity = 1, Duration = 45f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 48,
                Key = "snow",
                DisplayName = "SCP500-Blizzard",
                Description = "Il se met a neiger autour de vous. Evenementiel : Noel et premier avril uniquement.",
                IsEnabled = false,
                GlowColor = "#E0FFFF",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Snow,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Snowed", Intensity = 1, Duration = 40f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 49,
                Key = "sugar",
                DisplayName = "SCP500-Sucre",
                Description = "Une montee de sucre incontrolable. Evenementiel : Halloween uniquement.",
                IsEnabled = false,
                GlowColor = "#FFB6C1",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Sugar,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "SugarRush", Intensity = 1, Duration = 25f },
                    new EffectEntry { Type = "SugarHigh", Intensity = 1, Duration = 25f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 57,
                Key = "fog",
                DisplayName = "SCP500-Brouillard",
                Description = "Noie le site dans un brouillard epais a vos yeux.",
                GlowColor = "#C0C0C0",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Fog,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "FogControl", Intensity = 5, Duration = 30f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 58,
                Key = "spectre",
                DisplayName = "SCP500-Spectre",
                Description = "Vous fait entendre les joueurs deja morts.",
                GlowColor = "#9370DB",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Spectre,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Scp1576", Intensity = 1, Duration = 30f },
                },
            });
        }
    }
}
