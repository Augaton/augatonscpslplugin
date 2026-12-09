using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using LabApi.Features.Console;

namespace AugatonLib.Bus
{
    public static class PluginBus
    {
        private sealed class Subscription
        {
            public Subscription(string owner, string topic, Action<BusMessage> handler)
            {
                Owner = owner;
                Topic = topic;
                Handler = handler;
            }

            public string Owner { get; }

            public string Topic { get; }

            public Action<BusMessage> Handler { get; }
        }

        private sealed class Cost
        {
            public int Calls;
            public long TotalTicks;
            public long MaxTicks;
        }

        private static readonly Dictionary<string, Cost> Costs = new Dictionary<string, Cost>(16, StringComparer.Ordinal);

        private static readonly List<Subscription> Subscriptions = new List<Subscription>(16);

        public static int SubscriptionCount => Subscriptions.Count;

        public static void Subscribe(string owner, string topic, Action<BusMessage> handler)
        {
            if (string.IsNullOrEmpty(owner) || string.IsNullOrEmpty(topic) || handler is null)
                return;

            Subscriptions.Add(new Subscription(owner, topic, handler));
        }

        public static void Unsubscribe(string owner, string topic)
        {
            if (string.IsNullOrEmpty(owner) || string.IsNullOrEmpty(topic))
                return;

            Subscriptions.RemoveAll(subscription =>
                string.Equals(subscription.Owner, owner, StringComparison.Ordinal)
                && string.Equals(subscription.Topic, topic, StringComparison.OrdinalIgnoreCase));
        }

        public static void UnsubscribeOwner(string owner)
        {
            if (string.IsNullOrEmpty(owner))
                return;

            Subscriptions.RemoveAll(subscription => string.Equals(subscription.Owner, owner, StringComparison.Ordinal));
        }

        public static int Publish(string topic, string source, object payload = null)
        {
            return Deliver(new BusMessage(topic, source, payload));
        }

        // Publish compte les plugins qui ont recu le message, pas ceux qui y ont donne suite : une demande qui peut
        // etre refusee passe par ici, et le plugin qui y repond appelle BusMessage.Accept.
        public static bool Request(string topic, string source, object payload = null)
        {
            BusMessage message = new BusMessage(topic, source, payload);

            Deliver(message);
            return message.IsAccepted;
        }

        private static int Deliver(BusMessage message)
        {
            string topic = message.Topic;

            if (string.IsNullOrEmpty(topic) || Subscriptions.Count == 0)
                return 0;

            List<Subscription> targets = null;

            foreach (Subscription subscription in Subscriptions)
            {
                if (!string.Equals(subscription.Topic, topic, StringComparison.OrdinalIgnoreCase))
                    continue;

                targets ??= new List<Subscription>(4);
                targets.Add(subscription);
            }

            if (targets is null)
                return 0;

            int delivered = 0;

            foreach (Subscription subscription in targets)
            {
                long start = Stopwatch.GetTimestamp();

                try
                {
                    subscription.Handler(message);
                    delivered++;
                }
                catch (Exception e)
                {
                    Logger.Error($"PluginBus: {subscription.Owner} sur \"{topic}\" : {e}");
                }

                Record(subscription.Owner, Stopwatch.GetTimestamp() - start);
            }

            return delivered;
        }

        private static void Record(string owner, long ticks)
        {
            if (!Costs.TryGetValue(owner, out Cost cost))
            {
                cost = new Cost();
                Costs[owner] = cost;
            }

            cost.Calls++;
            cost.TotalTicks += ticks;

            if (ticks > cost.MaxTicks)
                cost.MaxTicks = ticks;
        }

        public static void Clear()
        {
            Subscriptions.Clear();
            Costs.Clear();
        }

        private static double Millis(long ticks) => ticks * 1000.0 / Stopwatch.Frequency;

        // Synergies actives : un sujet par ligne, avec ses abonnes.
        public static string DescribeTopics()
        {
            if (Subscriptions.Count == 0)
                return "  aucun abonne";

            SortedDictionary<string, SortedSet<string>> byTopic =
                new SortedDictionary<string, SortedSet<string>>(StringComparer.OrdinalIgnoreCase);

            foreach (Subscription subscription in Subscriptions)
            {
                if (!byTopic.TryGetValue(subscription.Topic, out SortedSet<string> owners))
                {
                    owners = new SortedSet<string>(StringComparer.Ordinal);
                    byTopic[subscription.Topic] = owners;
                }

                owners.Add(subscription.Owner);
            }

            StringBuilder builder = new StringBuilder(256);

            foreach (KeyValuePair<string, SortedSet<string>> pair in byTopic)
                builder.AppendLine($"  {pair.Key} <- {string.Join(", ", pair.Value)}");

            return builder.ToString().TrimEnd();
        }

        // Cout des handlers du bus par plugin : seul point commun mesurable sans toucher a chaque plugin.
        public static string DescribeCosts()
        {
            if (Costs.Count == 0)
                return "  aucun message livre";

            StringBuilder builder = new StringBuilder(256);

            foreach (KeyValuePair<string, Cost> pair in Costs)
            {
                Cost cost = pair.Value;
                builder.AppendLine($"  {pair.Key} : {cost.Calls} appel(s), moyenne {Millis(cost.TotalTicks) / cost.Calls:0.00} ms, max {Millis(cost.MaxTicks):0.00} ms");
            }

            return builder.ToString().TrimEnd();
        }

        public static string Describe()
        {
            if (Subscriptions.Count == 0)
                return "aucun abonne";

            HashSet<string> topics = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> owners = new HashSet<string>(StringComparer.Ordinal);

            foreach (Subscription subscription in Subscriptions)
            {
                topics.Add(subscription.Topic);
                owners.Add(subscription.Owner);
            }

            return $"{Subscriptions.Count} abonnement(s), {topics.Count} sujet(s), {owners.Count} plugin(s)";
        }
    }
}
