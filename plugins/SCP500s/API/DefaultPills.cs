using System.Collections.Generic;

namespace SCP500s.API
{
    public static partial class DefaultPills
    {
        public static List<PillDefinition> Create()
        {
            List<PillDefinition> pills = new List<PillDefinition>(64);

            AddBoosts(pills);
            AddSpecial(pills);
            AddPranks(pills);
            AddUtilities(pills);

            pills.Add(new PillDefinition
            {
                Id = 99,
                Key = "chaos",
                DisplayName = "SCP500-Roulette",
                Description = "Effet tire au sort : bon, mauvais ou completement absurde.",
                GlowColor = "#FFFF00",
                SpawnWeight = 0,
                MaxPerRound = 0,
                Message = Messages.Chaos,
            });

            return pills;
        }

        public static List<string> RandomOnlyKeys()
        {
            return new List<string>
            {
                "lumien",
                "xerneas",
                "swap",
                "summon",
                "wave",
                "blackout",
                "tantrum",
                "contagion",
                "disguise",
                "prism",
                "fog",
            };
        }

        public static List<PillDefinition> AddMissing(List<PillDefinition> current)
        {
            if (current is null)
                return null;

            HashSet<uint> ids = new HashSet<uint>();
            HashSet<string> keys = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

            foreach (PillDefinition pill in current)
            {
                if (pill is null)
                    continue;

                ids.Add(pill.Id);

                if (!string.IsNullOrEmpty(pill.Key))
                    keys.Add(pill.Key);
            }

            foreach (PillDefinition pill in Create())
            {
                if (ids.Contains(pill.Id) || keys.Contains(pill.Key))
                    continue;

                current.Add(pill);
            }

            return current;
        }
    }
}

#pragma warning restore CS0618
