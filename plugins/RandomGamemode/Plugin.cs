using System;
using System.Collections.Generic;
using System.Linq;
using AugatonLib.Bus;
using AugatonLib.Caching;
using AugatonLib.Integrations;
using AugatonLib.Runtime;
using AugatonLib.Spawning;
using LabApi.Events.Handlers;
using LabApi.Features.Console;
using LabApi.Features.Enums;
using LabApi.Features.Wrappers;
using MapGeneration;
using PlayerRoles;
using RandomGamemode.API;
using RandomGamemode.Handlers;

namespace RandomGamemode
{
    public sealed class Plugin : AugatonPlugin<Config, Translation>
    {
        private const int MaxInventoryItems = 8;

        public override string Name => "RandomGamemode";

        public override string Description => "Modes de jeu speciaux tires au hasard au debut d'un round.";

        public override string Author => "Zone-Shilari (base: OPGman)";

        public static Plugin Instance { get; private set; }

        public GamemodeRegistry Registry { get; private set; }

        public CooldownTracker VoteCooldowns { get; } = new CooldownTracker();

        public UncomplicatedBridge Bridge { get; private set; }

        private GamemodeHandlers gamemodeHandlers;

        public override void Enable()
        {
            Instance = this;


            Bridge = new UncomplicatedBridge();
            Bridge.Initialise();

            Registry = new GamemodeRegistry(this);
            Registry.Build();

            gamemodeHandlers = new GamemodeHandlers(Registry);

            // ServerEvents.RoundStarted part avant l'attribution des roles.
            CharacterClassManager.OnRoundStarted += gamemodeHandlers.OnRoundStarted;
            ServerEvents.RoundEnded += gamemodeHandlers.OnRoundEnded;
            ServerEvents.RoundRestarted += gamemodeHandlers.OnRoundRestarted;
            ServerEvents.WaitingForPlayers += gamemodeHandlers.OnWaitingForPlayers;
            ServerEvents.RoundEndingConditionsCheck += gamemodeHandlers.OnEndingRound;
            ServerEvents.WaveRespawning += gamemodeHandlers.OnRespawningTeam;
            ServerEvents.LczDecontaminationStarting += gamemodeHandlers.OnDecontaminating;

            PlayerEvents.Joined += gamemodeHandlers.OnJoined;
            PlayerEvents.Left += gamemodeHandlers.OnLeft;
            PlayerEvents.Death += gamemodeHandlers.OnPlayerDied;
            PlayerEvents.Dying += gamemodeHandlers.OnPlayerDying;
            PlayerEvents.SpawningRagdoll += gamemodeHandlers.OnSpawningRagdoll;
            PlayerEvents.Hurting += gamemodeHandlers.OnPlayerHurting;
            PlayerEvents.Escaped += gamemodeHandlers.OnPlayerEscaped;
            PlayerEvents.ChangedRole += gamemodeHandlers.OnPlayerSpawned;
            PlayerEvents.ThrewProjectile += gamemodeHandlers.OnThrownProjectile;
            PlayerEvents.DroppingItem += gamemodeHandlers.OnDroppingItem;
            PlayerEvents.DeactivatingGenerator += gamemodeHandlers.OnStoppingGenerator;
            PlayerEvents.InteractingDoor += gamemodeHandlers.OnInteractingDoor;

            PluginBus.Subscribe(Name, BusTopics.WarmupSpawned, Registry.OnWarmupSpawned);

            SelfCheck.Register(Name, "salles du Roi de la salle", () => Room.Get(FacilityZone.Entrance).Any(room => room.Name != RoomName.Unnamed) ? null : "introuvables");
            SelfCheck.Register(Name, "point d'apparition des gardes", () => RoleSpawn.TryGetPosition(RoleTypeId.FacilityGuard, out _) ? null : "introuvable");
            SelfCheck.Register(Name, "portes de La vie selon Larry", () => Door.Get(DoorName.Lcz173Bottom) is null || Door.Get(DoorName.Lcz173Gate) is null ? "introuvables" : null);

            PluginDirectory.Register(
                this,
                Capability.Hints,
                Capability.FriendlyFire,
                Capability.Scale,
                Capability.Light,
                Capability.DoorLock,
                Capability.Genocide,
                Capability.Bus);
        }

        public override void Disable()
        {
            if (gamemodeHandlers is not null)
            {
                CharacterClassManager.OnRoundStarted -= gamemodeHandlers.OnRoundStarted;
                ServerEvents.RoundEnded -= gamemodeHandlers.OnRoundEnded;
                ServerEvents.RoundRestarted -= gamemodeHandlers.OnRoundRestarted;
                ServerEvents.WaitingForPlayers -= gamemodeHandlers.OnWaitingForPlayers;
                ServerEvents.RoundEndingConditionsCheck -= gamemodeHandlers.OnEndingRound;
                ServerEvents.WaveRespawning -= gamemodeHandlers.OnRespawningTeam;
                ServerEvents.LczDecontaminationStarting -= gamemodeHandlers.OnDecontaminating;

                PlayerEvents.Joined -= gamemodeHandlers.OnJoined;
                PlayerEvents.Left -= gamemodeHandlers.OnLeft;
                PlayerEvents.Death -= gamemodeHandlers.OnPlayerDied;
                PlayerEvents.Dying -= gamemodeHandlers.OnPlayerDying;
                PlayerEvents.SpawningRagdoll -= gamemodeHandlers.OnSpawningRagdoll;
                PlayerEvents.Hurting -= gamemodeHandlers.OnPlayerHurting;
                PlayerEvents.Escaped -= gamemodeHandlers.OnPlayerEscaped;
                PlayerEvents.ChangedRole -= gamemodeHandlers.OnPlayerSpawned;
                PlayerEvents.ThrewProjectile -= gamemodeHandlers.OnThrownProjectile;
                PlayerEvents.DroppingItem -= gamemodeHandlers.OnDroppingItem;
                PlayerEvents.DeactivatingGenerator -= gamemodeHandlers.OnStoppingGenerator;
                PlayerEvents.InteractingDoor -= gamemodeHandlers.OnInteractingDoor;
            }

            PluginBus.UnsubscribeOwner(Name);
            Registry?.End(false);
            Hints.Clear();

            PluginDirectory.Unregister(this);

            gamemodeHandlers = null;
            Registry = null;
            Bridge = null;
            Instance = null;
        }

        protected override void ValidateConfig()
        {
            Config.VoteOptions = Math.Min((int)AtLeast("vote_options", Config.VoteOptions, 2f), 9);
            Config.PillPartyCount = Math.Min((int)AtLeast("pill_party_count", Config.PillPartyCount, 1f), MaxInventoryItems);
            Config.CoinRoyaleCount = Math.Min((int)AtLeast("coin_royale_count", Config.CoinRoyaleCount, 1f), MaxInventoryItems);
            Config.CustomItemRushCount = Math.Min((int)AtLeast("custom_item_rush_count", Config.CustomItemRushCount, 1f), MaxInventoryItems);
            Config.HeldRoundLimitSeconds = AtLeast("held_round_limit_seconds", Config.HeldRoundLimitSeconds, 60f);
            Config.VoteReminderSeconds = AtLeast("vote_reminder_seconds", Config.VoteReminderSeconds, 5f);
            Config.VoteCommandCooldownSeconds = AtLeast("vote_command_cooldown_seconds", Config.VoteCommandCooldownSeconds, 0.5f);

            if (Config.GamemodeChance < 0 || Config.GamemodeChance > 100)
            {
                Logger.Warn($"GamemodeChance ({Config.GamemodeChance}) hors bornes 0-100, remis a 10.");
                Config.GamemodeChance = 10;
            }

            if (!IsValidFormat(Config.StartText))
            {
                Logger.Warn("StartText n'est pas un format valide ({0} attendu), remis par defaut.");
                Config.StartText = new Config().StartText;
            }

            if (!IsValidFormat(Config.EndText))
            {
                Logger.Warn("EndText n'est pas un format valide ({0} attendu), remis par defaut.");
                Config.EndText = new Config().EndText;
            }

            if (Config.Gamemodes is null)
            {
                Logger.Warn("Gamemodes est vide, reglages par defaut appliques.");
                Config.Gamemodes = new Config().Gamemodes;
            }

            if (!(Config.BlackoutDuration >= 5f))
            {
                Logger.Warn($"BlackoutDuration ({Config.BlackoutDuration}) trop bas, remis a 60.");
                Config.BlackoutDuration = 60f;
            }

            if (Config.RandomizerItemCount < 0)
            {
                Logger.Warn($"RandomizerItemCount ({Config.RandomizerItemCount}) negatif, ramene a 0.");
                Config.RandomizerItemCount = 0;
            }

            if (Config.RandomizerItemCount > 7)
            {
                Logger.Warn($"RandomizerItemCount ({Config.RandomizerItemCount}) depasse la taille d'inventaire, ramene a 7.");
                Config.RandomizerItemCount = 7;
            }

            if (Config.GunGameLadder is null)
                Config.GunGameLadder = new List<ItemType>();

            if (Config.GunGameLadder.Count == 0)
                Logger.Warn("GunGameLadder est vide, le mode Gun Game ne pourra pas demarrer.");

            if (Config.RandomizerItemPool is null)
                Config.RandomizerItemPool = new List<ItemType>();

            if (Config.RandomizerItemPool.Count == 0)
                Logger.Warn("RandomizerItemPool est vide, le mode Randomiseur ne donnera aucun objet.");

            if (Config.PillPartyCustomChance < 0 || Config.PillPartyCustomChance > 100)
            {
                Logger.Warn($"PillPartyCustomChance ({Config.PillPartyCustomChance}) hors bornes 0-100, remis a 70.");
                Config.PillPartyCustomChance = 70;
            }

            Config.HideAndSeekHideSeconds = AtLeast("hide_and_seek_hide_seconds", Config.HideAndSeekHideSeconds, 5f);
            Config.HideAndSeekHuntSeconds = AtLeast("hide_and_seek_hunt_seconds", Config.HideAndSeekHuntSeconds, 30f);
            Config.EvacuationDelaySeconds = AtLeast("evacuation_delay_seconds", Config.EvacuationDelaySeconds, 5f);
            Config.GeneratorRaceSeconds = AtLeast("generator_race_seconds", Config.GeneratorRaceSeconds, 30f);
            Config.ClosingZoneSeconds = AtLeast("closing_zone_seconds", Config.ClosingZoneSeconds, 10f);
            Config.ClosingZoneDamagePercent = AtLeast("closing_zone_damage_percent", Config.ClosingZoneDamagePercent, 0.1f);
            Config.EscortRoundSeconds = AtLeast("escort_round_seconds", Config.EscortRoundSeconds, 30f);
            Config.KingOfTheHillTarget = (int)AtLeast("king_of_the_hill_target", Config.KingOfTheHillTarget, 10f);
            Config.KingOfTheHillRespawnSeconds = AtLeast("king_of_the_hill_respawn_seconds", Config.KingOfTheHillRespawnSeconds, 1f);
            Config.TraitorRoundSeconds = AtLeast("traitor_round_seconds", Config.TraitorRoundSeconds, 30f);
            Config.HotPotatoFuseSeconds = AtLeast("hot_potato_fuse_seconds", Config.HotPotatoFuseSeconds, 5f);
            Config.HotPotatoPauseSeconds = AtLeast("hot_potato_pause_seconds", Config.HotPotatoPauseSeconds, 1f);
            Config.FreeForAllKillTarget = (int)AtLeast("free_for_all_kill_target", Config.FreeForAllKillTarget, 3f);
            Config.FreeForAllRespawnSeconds = AtLeast("free_for_all_respawn_seconds", Config.FreeForAllRespawnSeconds, 1f);
            Config.DodgeballBalls = (int)AtLeast("dodgeball_balls", Config.DodgeballBalls, 1f);
            Config.DodgeballBallScale = AtLeast("dodgeball_ball_scale", Config.DodgeballBallScale, 0.5f);
            Config.PeanutRaidScale = AtLeast("peanut_raid_scale", Config.PeanutRaidScale, 0.1f);
            Config.InfectionRespawnSeconds = AtLeast("infection_respawn_seconds", Config.InfectionRespawnSeconds, 1f);
            Config.BlueScreenLevel = Math.Max(2, Math.Min(5, Config.BlueScreenLevel));
            Config.TntRunGridSize = (int)AtLeast("tnt_run_grid_size", Config.TntRunGridSize, 4f);
            Config.TntRunTileSeconds = AtLeast("tnt_run_tile_seconds", Config.TntRunTileSeconds, 0.2f);
            Config.RussianRouletteSeconds = AtLeast("russian_roulette_seconds", Config.RussianRouletteSeconds, 8f);
            Config.CaptureTheFlagTarget = (int)AtLeast("capture_the_flag_target", Config.CaptureTheFlagTarget, 1f);
            Config.CaptureTheFlagRespawnSeconds = AtLeast("capture_the_flag_respawn_seconds", Config.CaptureTheFlagRespawnSeconds, 1f);
            Config.WeepingAngelPlayersPerAngel = (int)AtLeast("weeping_angel_players_per_angel", Config.WeepingAngelPlayersPerAngel, 2f);
            Config.WeepingAngelDarkSeconds = AtLeast("weeping_angel_dark_seconds", Config.WeepingAngelDarkSeconds, 5f);

            if (Config.FreeForAllWeapons is null)
                Config.FreeForAllWeapons = new List<ItemType>();

            if (Config.FreeForAllWeapons.Count == 0)
                Logger.Warn("FreeForAllWeapons est vide, le mode Chacun pour soi ne pourra pas demarrer.");

            if (!(Config.JuggernautHealth >= 1f))
            {
                Logger.Warn($"JuggernautHealth ({Config.JuggernautHealth}) trop bas, remis a 2500.");
                Config.JuggernautHealth = 2500f;
            }
        }

        private static bool IsValidFormat(string text)
        {
            if (text is null)
                return false;

            try
            {
                _ = string.Format(text, string.Empty);
                return true;
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
