using AugatonLib.Caching;
using AugatonLib.Effects;
using System;
using System.Collections.Generic;
using AugatonLib.Arbitration;
using AugatonLib.Bus;
using AugatonLib.Runtime;
using AugatonLib.Text;
using Cassie;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.Handlers;
using LabApi.Features.Wrappers;
using MEC;
using SCP500s.API;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;

namespace SCP500s
{
    public sealed partial class Plugin : AugatonPlugin<Config, Translation>
    {
        public override string Name => "SCP500s";

        public override string Description => "44 pilules SCP-500 personnalisees et une roulette d'effets.";

        public override string Author => "Zone-Shilari (base: VividZap, Lumi)";

        public static Plugin Instance { get; private set; }

        public int RoundId { get; private set; }

        public GlowService Glow { get; private set; }

        public ScaleTracker Scales { get; private set; }

        public RoomTinter Tints { get; private set; }

        public DelayedRunner Delayed { get; private set; }

        public AugatonLib.Caching.RoomCache Rooms { get; private set; }

        public TargetPicker Targets { get; private set; }

        public RegenerationService Regeneration { get; private set; }

        public CooldownTracker SiteRequests { get; } = new CooldownTracker();

        public PillRegistry Registry => registry;

        private PillRegistry registry;
        private LootReplacementService lootReplacement;
        private ContinuousSpawnService continuousSpawn;
        private CoroutineHandle spawnHandle;
        private bool spawnScheduled;
        private bool cassieLinesChecked;

        public override void Enable()
        {
            Instance = this;


            Scales = new ScaleTracker();
            Tints = new RoomTinter();
            Delayed = new DelayedRunner();
            Rooms = new AugatonLib.Caching.RoomCache();
            Targets = new TargetPicker();
            Regeneration = new RegenerationService();
            registry = new PillRegistry();
            Glow = new GlowService(registry);
            lootReplacement = new LootReplacementService(registry);
            continuousSpawn = new ContinuousSpawnService(registry, lootReplacement);

            BuildPills();

            registry.Start();
            Glow.Start();

            // ServerEvents.RoundStarted part avant l'attribution des roles.
            CharacterClassManager.OnRoundStarted += OnRoundStarted;
            ServerEvents.RoundEnded += OnRoundEnded;
            ServerEvents.RoundRestarted += OnRoundRestarted;
            PlayerEvents.ChangedRole += OnChangedRole;
            PlayerEvents.Left += OnLeft;

            PluginBus.Subscribe(Interop.Owner, BusTopics.PillSpawnRequested, OnPillSpawnRequested);
            PluginBus.Subscribe(Interop.Owner, BusTopics.PillConsumed, OnPillConsumed);
            PluginBus.Subscribe(Interop.Owner, BusTopics.PillGiveRequested, OnPillGiveRequested);

            SelfCheck.Register(Name, "mots de C.A.S.S.I.E", CheckCassieWords);

            PluginDirectory.Register(
                this,
                Capability.Hints,
                Capability.Scale,
                Capability.Light,
                Capability.Bus);

            Logger.Info($"{registry.Pills.Count} pilules SCP-500 enregistrees, mode de spawn {Config.SpawnMode}.");
        }

        public override void Disable()
        {
            CharacterClassManager.OnRoundStarted -= OnRoundStarted;
            ServerEvents.RoundEnded -= OnRoundEnded;
            ServerEvents.RoundRestarted -= OnRoundRestarted;
            PlayerEvents.ChangedRole -= OnChangedRole;
            PlayerEvents.Left -= OnLeft;

            KillPendingSpawn();

            registry?.Stop();
            Glow?.Stop();
            Hints.Clear();
            continuousSpawn?.Stop();
            Regeneration?.Clear();
            SiteRequests.Clear();
            lootReplacement?.Reset();
            Delayed?.Clear();
            Tints?.Clear();
            Scales?.Clear();
            Rooms?.Clear();
            Targets?.Clear();

            LightArbiter.ReleaseOwner(Interop.Owner);
            PluginBus.UnsubscribeOwner(Interop.Owner);
            PluginDirectory.Unregister(this);

            registry = null;
            lootReplacement = null;
            continuousSpawn = null;
            Glow = null;
            Delayed = null;
            Tints = null;
            Scales = null;
            Rooms = null;
            Targets = null;
            Regeneration = null;
            Instance = null;
        }

        private void BuildPills()
        {
            HashSet<uint> seenIds = new HashSet<uint>();
            HashSet<string> seenKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            HashSet<string> seenNames = new HashSet<string>(StringComparer.Ordinal);
            HashSet<uint> seenColors = new HashSet<uint>();

            foreach (PillDefinition definition in Config.Pills)
            {
                if (definition is null || !definition.IsEnabled)
                    continue;

                if (string.IsNullOrEmpty(definition.Key))
                {
                    Logger.Warn($"Pilule id {definition.Id} sans cle, ignoree.");
                    continue;
                }

                if (!seenIds.Add(definition.Id))
                {
                    Logger.Warn($"Identifiant {definition.Id} en double ({definition.Key}), pilule ignoree.");
                    continue;
                }

                if (!seenKeys.Add(definition.Key))
                {
                    Logger.Warn($"Cle {definition.Key} en double, pilule ignoree.");
                    continue;
                }

                if (definition.DisplayName is null || !seenNames.Add(definition.DisplayName))
                {
                    Logger.Warn($"Nom affiche \"{definition.DisplayName}\" vide ou en double ({definition.Key}), pilule ignoree.");
                    continue;
                }

                if (!ColorUtility.TryParseHtmlString(definition.GlowColor, out Color color))
                {
                    Logger.Warn($"Couleur {definition.GlowColor} invalide pour {definition.Key}, blanc utilise.");
                    color = Color.white;
                }

                if (!seenColors.Add((uint)color.GetHashCode()))
                    Logger.Warn($"La couleur {definition.GlowColor} de {definition.Key} est deja utilisee par une autre pilule.");

                PillBase pill = CreatePill(definition, color);

                if (Config.SpawnMode == SpawnMode.LootReplacement)
                    pill.ClearSpawnPoints();
                else
                    pill.BuildSpawnPoints();

                registry.Add(pill);
            }

            if (registry.Find(Config.RandomPillKey) is null)
                Logger.Warn($"Aucune pilule enregistree avec la cle {Config.RandomPillKey}, la part de pilules aleatoires ne sera pas appliquee.");
        }

        private PillBase CreatePill(PillDefinition definition, Color color)
        {
            if (string.Equals(definition.Key, Config.RandomPillKey, StringComparison.OrdinalIgnoreCase))
            {
                ChaosPill chaos = new ChaosPill(definition, color, Config.ChaosOutcomes);

                if (chaos.OutcomeCount == 0)
                    Logger.Warn("chaos_outcomes est vide, la pilule aleatoire ne fera rien.");

                return chaos;
            }

            return new EffectPill(definition, color);
        }

        public override void LoadConfigs()
        {
            base.LoadConfigs();

            if (registry is null)
                return;

            // bySerial n'y passe pas : les pilules deja en jeu gardent leur definition jusqu'a leur consommation.
            registry.ClearDefinitions();
            BuildPills();
        }

        private void OnRoundStarted()
        {
            try
            {
                StartRound();
            }
            catch (Exception e)
            {
                Logger.Error($"OnRoundStarted: {e}");
            }
        }

        private void StartRound()
        {
            ValidateCassieLines();
            RoundId++;
            Delayed.Clear();
            Tints.Clear();
            Scales.Clear();
            LightArbiter.ReleaseOwner(Interop.Owner);
            Rooms.Rebuild();
            registry.ClearCooldowns();
            continuousSpawn.Stop();
            Regeneration.Clear();
            lootReplacement.Reset();

            KillPendingSpawn();
            spawnScheduled = true;
            spawnHandle = Timing.CallDelayed(Config.SpawnDelaySeconds, () =>
            {
                spawnScheduled = false;

                try
                {
                    if (Config.SpawnMode != SpawnMode.SpawnPoints && !(Config.PauseDuringGamemodes && WorldEvents.IsPaused))
                        lootReplacement.Run();

                    continuousSpawn.Start();
                }
                catch (Exception e)
                {
                    Logger.Error($"StartRound (apparition des pilules): {e}");
                }
            });
        }

        private void OnRoundEnded(RoundEndedEventArgs ev) => Cleanup();

        private void OnRoundRestarted() => Cleanup();

        private void Cleanup()
        {
            try
            {
                ResetState();
            }
            catch (Exception e)
            {
                Logger.Error($"Cleanup: {e}");
            }
        }

        private void ResetState()
        {
            RoundId++;
            KillPendingSpawn();
            Hints.Clear();
            Delayed.Clear();
            Tints.Clear();
            Scales.Clear();
            LightArbiter.ReleaseOwner(Interop.Owner);
            Glow.ClearAll();
            Rooms.Clear();
            Targets.Clear();
            registry.ClearCooldowns();
            continuousSpawn.Stop();
            Regeneration.Clear();
            lootReplacement.Reset();
        }

        private void KillPendingSpawn()
        {
            if (!spawnScheduled)
                return;

            Timing.KillCoroutines(spawnHandle);
            spawnScheduled = false;
        }

        // PlayerEvents.Spawned ne part que pour les roles FPC : un joueur tue passerait au spectateur
        // sans liberer sa taille.
        private void OnChangedRole(PlayerChangedRoleEventArgs ev)
        {
            try
            {
                Scales.Restore(ev?.Player);
            }
            catch (Exception e)
            {
                Logger.Error($"OnChangedRole: {e}");
            }
        }

        private void OnPillConsumed(BusMessage message) => continuousSpawn.OnPillConsumed();

        private void OnPillGiveRequested(BusMessage message)
        {
            if (!message.TryGet(out Player player) || lootReplacement.GiveTo(player))
                return;

            // Le demandeur tient la pilule pour livree des qu'un plugin repond : sans pilule active ou
            // sans place dans l'inventaire, elle tombe au sol plutot que de disparaitre.
            if (lootReplacement.SpawnAt(player.Position) is null)
                Pickup.Create(ItemType.SCP500, player.Position, Quaternion.identity);
        }

        private void OnPillSpawnRequested(BusMessage message)
        {
            if (message.TryGet(out Vector3 position))
                lootReplacement.SpawnAt(position);
        }

        private void OnLeft(PlayerLeftEventArgs ev)
        {
            try
            {
                Scales.Remove(ev?.Player);
                Regeneration.Remove(ev?.Player);
                Hints.Remove(ev?.Player);
            }
            catch (Exception e)
            {
                Logger.Error($"OnLeft: {e}");
            }
        }
    }
}
