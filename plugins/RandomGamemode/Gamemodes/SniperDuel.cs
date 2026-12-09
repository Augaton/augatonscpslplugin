using System.Collections.Generic;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Wrappers;
using MEC;
using PlayerRoles;
using RandomGamemode.API;

namespace RandomGamemode.Gamemodes
{
    public sealed class SniperDuel : GamemodeBase
    {
        public override string Key => "sniperduel";

        public override string DisplayName => "Duel de snipers";

        protected override bool PlaysToLastStanding => true;

        public override bool HumansOnly => true;

        protected override RoleTypeId HumanRole => RoleTypeId.ClassD;

        public override IEnumerator<float> Run()
        {
            yield return Timing.WaitForSeconds(3f);

            ConvertScpsToHumans();

            yield return Timing.WaitForSeconds(1f);

            int served = 0;

            foreach (Player player in ReadyPlayers())
            {
                if (!player.IsAlive)
                    continue;

                player.ClearInventory();
                player.AddItem(Config.SniperDuelWeapon);
                player.SetAmmo(ItemType.Ammo762x39, 200);
                player.SetAmmo(ItemType.Ammo556x45, 200);
                MoveToSpawn(player, RoleTypeId.NtfCaptain);

                if (++served % RoleChangesPerFrame == 0)
                    yield return Timing.WaitForOneFrame;
            }

            yield return Timing.WaitForSeconds(2f);
            Announce(Settings.Description);
        }

        // Un tir au but du fusil tue d'un coup : la precision decide, pas la quantite de balles.
        public override void OnPlayerHurting(PlayerHurtingEventArgs ev)
        {
            if (ev?.Player is null || ev.Attacker is null || ev.Attacker == ev.Player)
                return;

            if (ev.Attacker.CurrentItem?.Type != Config.SniperDuelWeapon)
                return;

            ev.IsAllowed = false;
            ev.Player.Kill();
        }
    }
}
