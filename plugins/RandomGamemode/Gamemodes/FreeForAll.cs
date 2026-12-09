using System.Collections.Generic;
using AugatonLib.Random;
using AugatonLib.Text;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Wrappers;
using MEC;
using PlayerRoles;
using RandomGamemode.API;

namespace RandomGamemode.Gamemodes
{
    public sealed class FreeForAll : GamemodeBase
    {
        private readonly Dictionary<string, int> kills = new Dictionary<string, int>();

        public override string Key => "freeforall";

        public override string DisplayName => "Chacun pour soi";

        public override bool CanStart(int playerCount) => Config.FreeForAllWeapons.Count > 0;

        public override bool HumansOnly => true;

        protected override RoleTypeId HumanRole => RoleTypeId.ClassD;

        public override IEnumerator<float> Run()
        {
            yield return Timing.WaitForSeconds(3f);

            kills.Clear();
            KeepRoundOpen = true;

            int served = 0;

            foreach (Player player in ReadyPlayers())
            {
                kills[player.UserId] = 0;
                Deploy(player);

                if (++served % RoleChangesPerFrame == 0)
                    yield return Timing.WaitForOneFrame;
            }

            yield return Timing.WaitForSeconds(2f);
            Announce(Settings.Description);
        }

        public override void Stop() => kills.Clear();

        // Ce mode fait reapparaitre sans fin : sans cela chaque mort laisserait une arme et un corps au sol.
        public override void OnPlayerDying(PlayerDyingEventArgs ev)
        {
            if (KeepRoundOpen)
                ev?.Player?.ClearInventory();
        }

        public override void OnSpawningRagdoll(PlayerSpawningRagdollEventArgs ev)
        {
            if (KeepRoundOpen && ev is not null)
                ev.IsAllowed = false;
        }

        public override void OnPlayerDied(PlayerDeathEventArgs ev)
        {
            if (ev?.Player is null || !KeepRoundOpen)
                return;

            string victimId = ev.Player.UserId;

            if (ev.Attacker is not null && ev.Attacker != ev.Player && kills.TryGetValue(ev.Attacker.UserId, out int score))
            {
                kills[ev.Attacker.UserId] = ++score;

                if (score >= Config.FreeForAllKillTarget)
                {
                    KeepRoundOpen = false;
                    Plugin.Instance.Registry.DeclareWinner(ev.Attacker);
                    EndRound(Text.FreeForAllWinner.Replace("%PLAYER%", SafeText.Nickname(ev.Attacker)));
                    return;
                }

                Plugin.Instance.Hints.Show(ev.Attacker, Text.FreeForAllScore
                    .Replace("%KILLS%", score.ToString())
                    .Replace("%TARGET%", Config.FreeForAllKillTarget.ToString()), 3f);
            }

            if (string.IsNullOrEmpty(victimId) || !kills.ContainsKey(victimId))
                return;

            Delay(Config.FreeForAllRespawnSeconds, () =>
            {
                Player player = Player.Get(victimId);

                if (player is not null && !player.IsDestroyed && !player.IsAlive)
                    Deploy(player);
            });
        }

        public override void OnPlayerLeft(string userId)
        {
            if (!string.IsNullOrEmpty(userId))
                kills.Remove(userId);
        }

        private void Deploy(Player player)
        {
            player.SetRole(RoleTypeId.ClassD);
            MoveToSpawn(player, RoleTypeId.FacilityGuard);

            string userId = player.UserId;

            Delay(0.6f, () =>
            {
                Player target = Player.Get(userId);

                if (target is null || target.IsDestroyed || !target.IsAlive)
                    return;

                target.ClearInventory();
                target.AddItem(Chance.Pick(Config.FreeForAllWeapons));
                target.AddItem(ItemType.Medkit);
                target.SetAmmo(ItemType.Ammo556x45, 200);
                target.SetAmmo(ItemType.Ammo762x39, 200);
                target.SetAmmo(ItemType.Ammo9x19, 200);
                target.SetAmmo(ItemType.Ammo12gauge, 60);
                target.SetAmmo(ItemType.Ammo44cal, 60);
            });
        }
    }
}
