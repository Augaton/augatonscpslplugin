using System.Collections.Generic;

namespace SCP500s.API
{
    public static partial class DefaultPills
    {
        private static void AddPranks(List<PillDefinition> pills)
        {
            pills.Add(new PillDefinition
            {
                Id = 50,
                Key = "disco",
                DisplayName = "SCP500-Disco",
                Description = "Repeint les lumieres de la salle.",
                GlowColor = "#FF3EB5",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Disco,
                Behaviour = PillBehaviour.DiscoLights,
            });
            pills.Add(new PillDefinition
            {
                Id = 51,
                Key = "blackout",
                DisplayName = "SCP500-Panne",
                Description = "Coupe les lumieres de votre zone.",
                GlowColor = "#36454F",
                SpawnWeight = 6,
                MaxPerRound = 1,
                Message = Messages.Blackout,
                Behaviour = PillBehaviour.Blackout,
            });
            pills.Add(new PillDefinition
            {
                Id = 52,
                Key = "mice",
                DisplayName = "SCP500-Souris",
                Description = "Fait apparaitre des souris dans l'abri.",
                GlowColor = "#D2B48C",
                SpawnWeight = 6,
                MaxPerRound = 1,
                Message = Messages.Mice,
                Behaviour = PillBehaviour.Mice,
            });
            pills.Add(new PillDefinition
            {
                Id = 53,
                Key = "tantrum",
                DisplayName = "SCP500-Tantrum",
                Description = "Laisse une flaque de SCP-173 derriere vous.",
                GlowColor = "#4F7942",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Tantrum,
                Behaviour = PillBehaviour.Tantrum,
            });
            pills.Add(new PillDefinition
            {
                Id = 54,
                Key = "fireworks",
                DisplayName = "SCP500-Feu d'artifice",
                Description = "Une explosion purement decorative.",
                GlowColor = "#FFD700",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Fireworks,
                Behaviour = PillBehaviour.Fireworks,
            });
            pills.Add(new PillDefinition
            {
                Id = 55,
                Key = "cassie",
                DisplayName = "SCP500-Cassie",
                Description = "Declenche une annonce absurde dans tout le site.",
                GlowColor = "#87CEEB",
                SpawnWeight = 6,
                MaxPerRound = 1,
                Message = Messages.Cassie,
                Behaviour = PillBehaviour.CassiePrank,
            });
            pills.Add(new PillDefinition
            {
                Id = 56,
                Key = "contagion",
                DisplayName = "SCP500-Contagion",
                Description = "Tout le monde autour de vous prend le meme effet.",
                GlowColor = "#9ACD32",
                SpawnWeight = 6,
                MaxPerRound = 1,
                Message = Messages.Contagion,
                Behaviour = PillBehaviour.Contagion,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "RainbowTaste", Intensity = 2, Duration = 20f },
                    new EffectEntry { Type = "Blurred", Intensity = 1, Duration = 20f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 36,
                Key = "swap",
                DisplayName = "SCP500-Permutation",
                Description = "Echange votre position avec un joueur au hasard.",
                GlowColor = "#00CED1",
                SpawnWeight = 5,
                MaxPerRound = 1,
                Message = Messages.Swap,
                Behaviour = PillBehaviour.Swap,
            });
            pills.Add(new PillDefinition
            {
                Id = 37,
                Key = "summon",
                DisplayName = "SCP500-Invocation",
                Description = "Attire un joueur au hasard jusqu'a vous.",
                GlowColor = "#E9967A",
                SpawnWeight = 5,
                MaxPerRound = 1,
                Message = Messages.Summon,
                Behaviour = PillBehaviour.Summon,
            });
        }
    }
}
