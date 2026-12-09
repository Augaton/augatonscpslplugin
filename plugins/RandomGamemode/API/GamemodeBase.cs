using System.Collections.Generic;
using AugatonLib.Arbitration;
using AugatonLib.Integrations;
using AugatonLib.Spawning;
using AugatonLib.Text;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Features.Wrappers;
using MEC;
using PlayerRoles;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;

namespace RandomGamemode.API
{
    public abstract class GamemodeBase
    {
        // Un changement de role coute cher au serveur : les joueurs suivants passent a la frame d'apres.
        protected const int RoleChangesPerFrame = 5;

        private readonly List<CoroutineHandle> handles = new List<CoroutineHandle>(8);
        private readonly HashSet<string> boostedHealth = new HashSet<string>();

        public abstract string Key { get; }

        public abstract string DisplayName { get; }

        // Relu a chaque usage : LoadConfigs remplace l'objet Config au rechargement.
        public GamemodeSettings Settings
        {
            get
            {
                Dictionary<string, GamemodeSettings> entries = Config.Gamemodes;

                if (entries.TryGetValue(Key, out GamemodeSettings settings) && settings is not null)
                    return settings;

                // Un config.yml plus ancien que le mode ne le connait pas : il herite de ses vrais reglages.
                if (!new Config().Gamemodes.TryGetValue(Key, out settings))
                    settings = new GamemodeSettings { Description = DisplayName };

                entries[Key] = settings;
                return settings;
            }
        }

        protected static Config Config => Plugin.Instance.Config;

        protected static Translation Text => Plugin.Instance.Translation;

        protected static UncomplicatedBridge Bridge => Plugin.Instance.Bridge;

        // Vrai quand le mode decide seul de la fin du round : le jeu la declarerait des qu'un camp reste seul.
        protected bool KeepRoundOpen { get; set; }

        // Vrai pour un mode en chacun pour soi : le jeu n'y voit qu'un camp, et terminerait le round d'office.
        protected virtual bool PlaysToLastStanding => false;

        public virtual bool CanStart(int playerCount) => true;

        public virtual bool HumansOnly => false;

        public virtual bool PausesWorldEvents => HumansOnly;

        protected virtual RoleTypeId HumanRole => RoleTypeId.ClassD;

        public abstract IEnumerator<float> Run();

        public virtual void Stop()
        {
        }

        public virtual void OnPlayerHurting(PlayerHurtingEventArgs ev)
        {
        }

        public virtual void OnPlayerEscaped(PlayerEscapedEventArgs ev)
        {
        }

        public virtual void OnPlayerLeft(string userId)
        {
        }

        public virtual void OnPlayerDying(PlayerDyingEventArgs ev)
        {
        }

        public virtual void OnSpawningRagdoll(PlayerSpawningRagdollEventArgs ev)
        {
        }

        public virtual void OnPlayerDied(PlayerDeathEventArgs ev)
        {
        }

        public virtual void OnPlayerSpawned(PlayerChangedRoleEventArgs ev)
        {
        }

        public virtual void OnThrownProjectile(PlayerThrewProjectileEventArgs ev)
        {
        }

        public virtual void OnDroppingItem(PlayerDroppingItemEventArgs ev)
        {
        }

        public virtual void OnStoppingGenerator(PlayerDeactivatingGeneratorEventArgs ev)
        {
        }

        public virtual void OnInteractingDoor(PlayerInteractingDoorEventArgs ev)
        {
        }

        public virtual void OnDecontaminating(LczDecontaminationStartingEventArgs ev)
        {
        }

        public virtual void OnRespawningTeam(WaveRespawningEventArgs ev)
        {
        }

        // CanEnd et non RoundEnding.IsAllowed : annuler RoundEnding laisse RoundSummary.IsRoundEnded a vrai,
        // ce qui ferait passer le round pour termine aupres de tous les plugins.
        public virtual void OnEndingRound(RoundEndingConditionsCheckEventArgs ev)
        {
            if (ev is null)
                return;

            if (IsHoldingRound)
                ev.CanEnd = false;
            else if (PlaysToLastStanding && ev.CanEnd)
                NameLastStanding();
        }

        // Sans joueur connecte, plus rien ne pourrait terminer un mode qui retient le round.
        public bool IsHoldingRound => Player.Count > 0 && (KeepRoundOpen || (PlaysToLastStanding && CountAlive() > 1));

        // Le jeu termine seul un round a un survivant : aucun mode ne le nomme, et il peut deja avoir un vainqueur.
        private static void NameLastStanding()
        {
            foreach (Player player in Player.ReadyList)
            {
                if (!IsContender(player))
                    continue;

                if (Plugin.Instance.Registry.DeclareWinner(player))
                    Announce(Text.LastStandingWinner.Replace("%PLAYER%", SafeText.Nickname(player)));

                return;
            }
        }

        protected void ConvertScpsToHumans()
        {
            foreach (Player player in Player.ReadyList)
            {
                if (player is null || player.IsDestroyed || !player.IsSCP)
                    continue;

                player.SetRole(HumanRole);
            }
        }

        internal void EnforceHumanRole(Player player)
        {
            if (player is null || player.IsDestroyed || !player.IsSCP)
                return;

            string userId = player.UserId;

            if (string.IsNullOrEmpty(userId))
                return;

            Delay(0.5f, () =>
            {
                Player target = Player.Get(userId);

                if (target is null || target.IsDestroyed || !target.IsSCP)
                    return;

                target.SetRole(HumanRole);
            });
        }

        protected void Track(CoroutineHandle handle) => handles.Add(handle);

        protected CoroutineHandle Delay(float seconds, System.Action action)
        {
            CoroutineHandle handle = Timing.CallDelayed(seconds, () =>
            {
                try
                {
                    action();
                }
                catch (System.Exception e)
                {
                    Logger.Error($"Mode {Key} : {e}");
                }
            });

            handles.Add(handle);
            return handle;
        }

        internal void KillTrackedCoroutines()
        {
            KeepRoundOpen = false;

            foreach (CoroutineHandle handle in handles)
                Timing.KillCoroutines(handle);

            handles.Clear();
        }

        protected void BoostHealth(Player player, float health)
        {
            boostedHealth.Add(player.UserId);
            player.MaxHealth = health;
            player.Health = health;
        }

        internal void RestoreHealth()
        {
            foreach (string userId in boostedHealth)
            {
                Player player = Player.Get(userId);

                if (player is null || player.IsDestroyed || !(player.RoleBase is IHealthbarRole role))
                    continue;

                player.MaxHealth = role.MaxHealth;
            }

            boostedHealth.Clear();
        }

        protected static List<Player> ReadyPlayers()
        {
            List<Player> players = new List<Player>(32);

            foreach (Player player in Player.ReadyList)
            {
                if (player is not null && !player.IsDestroyed)
                    players.Add(player);
            }

            return players;
        }

        protected static int CountAlive()
        {
            int alive = 0;

            foreach (Player player in Player.ReadyList)
            {
                if (IsContender(player))
                    alive++;
            }

            return alive;
        }

        // Un membre du staff en Tutorial ou un dummy ne doit pas retenir un round a lui seul.
        protected static bool IsContender(Player player)
        {
            return player is not null && player.IsAlive && !player.IsTutorial && !player.IsDummy;
        }

        protected static void EndRound(string message)
        {
            Announce(message);
            Plugin.Instance.Registry.ForceRoundEnd();
        }

        protected static void MoveToSpawn(Player player, RoleTypeId role)
        {
            if (RoleSpawn.TryGetPosition(role, out Vector3 position))
                player.Position = position;
            else
                Logger.Debug($"Aucun point d'apparition pour {role}, {player.Nickname} reste sur place.", Config.Debug);
        }

        protected static void KillLights(float duration)
        {
            LightArbiter.Blackout(Interop.Owner, duration, LightArbiter.AllZones);
        }

        protected static void RestoreLights()
        {
            LightArbiter.Restore(Interop.Owner);
        }

        protected static void Announce(string message, ushort duration = 15, bool replacePrevious = false)
        {
            if (string.IsNullOrEmpty(message))
                return;

            Server.SendBroadcast(message, duration, Broadcast.BroadcastFlags.Normal, replacePrevious);
        }

        // Sans cela, un mode sans joueurs assez nombreux resterait actif : vagues et evenements coupes.
        protected static void Abort() => Plugin.Instance.Registry.End(false);
    }
}
