using System.Collections.Generic;

namespace SCP500s.API
{
    public static partial class DefaultChaosOutcomes
    {
        public static List<ChaosOutcome> Create()
        {
            List<ChaosOutcome> outcomes = new List<ChaosOutcome>(48);

            AddGood(outcomes);
            AddBad(outcomes);
            AddNeutral(outcomes);

            return outcomes;
        }

        public static List<ChaosOutcome> AddMissing(List<ChaosOutcome> current)
        {
            if (current is null)
                return null;

            HashSet<string> keys = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);

            foreach (ChaosOutcome outcome in current)
            {
                if (outcome is not null && !string.IsNullOrEmpty(outcome.Key))
                    keys.Add(outcome.Key);
            }

            foreach (ChaosOutcome outcome in Create())
            {
                if (keys.Contains(outcome.Key))
                    continue;

                current.Add(outcome);
            }

            return current;
        }
    }
}

#pragma warning restore CS0618
