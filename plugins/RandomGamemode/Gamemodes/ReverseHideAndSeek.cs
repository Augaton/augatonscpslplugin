using System.Collections.Generic;
using AugatonLib.Arbitration;
using AugatonLib.Random;
using AugatonLib.Text;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Wrappers;
using MEC;
using PlayerRoles;
using RandomGamemode.API;
using UnityEngine;

namespace RandomGamemode.Gamemodes
{
    public sealed class ReverseHideAndSeek : GamemodeBase
    {
        private string hiderUserId;
        private bool hunting;

        public override string Key => "reversehideandseek";

        public override string DisplayName => "Cache-cache inverse";

        public override bool CanStart(int playerCount) => playerCount >= 4;

        public override bool PausesWorldEvents => true;

        public override IEnumerator<float> Run()
        {
            yield return Timing.WaitForSeconds(3f);

            List<Player> players = ReadyPlayers();

            if (players.Count < 3)
            {
                Abort();
                yield break;
            }

            Player hider = Chance.Pick(players);
            hiderUserId = hider.UserId;
            players.Remove(hider);

            KeepRoundOpen = true;

            hider.SetRole(RoleTypeId.ClassD);

            int changed = 0;

            foreach (Player hunter in players)
            {
                hunter.SetRole(RoleTypeId.Spectator);

                if (++changed % RoleChangesPerFrame == 0)
                    yield return Timing.WaitForOneFrame;
            }

            yield return Timing.WaitForSeconds(1f);

            if (!hider.IsDestroyed && hider.IsAlive)
            {
                hider.ClearInventory();
                hider.AddItem(ItemType.Flashlight);
                ScaleArbiter.Request(hider, Interop.Owner, Vector3.one * 0.7f);
            }

            Announce(Text.ReverseHideAndSeekHider.Replace("%PLAYER%", SafeText.Nickname(hider)));

            yield return Timing.WaitForSeconds(Config.HideAndSeekHideSeconds);

            changed = 0;
            hunting = true;

            foreach (Player hunter in players)
            {
                if (hunter.IsDestroyed)
                    continue;

                hunter.SetRole(Config.HideAndSeekSeekerRole);
                MoveToSpawn(hunter, RoleTypeId.ClassD);

                if (++changed % RoleChangesPerFrame == 0)
                    yield return Timing.WaitForOneFrame;
            }

            Announce(Text.ReverseHideAndSeekReleased);

            yield return Timing.WaitForSeconds(Config.HideAndSeekHuntSeconds);

            KeepRoundOpen = false;
            EndRound(Text.ReverseHideAndSeekSurvived);
        }

        public override void Stop()
        {
            hiderUserId = null;
            hunting = false;
        }

        public override void OnPlayerDied(PlayerDeathEventArgs ev)
        {
            if (!hunting || ev?.Player is null || ev.Player.UserId != hiderUserId)
                return;

            KeepRoundOpen = false;
            hunting = false;
            EndRound(Text.ReverseHideAndSeekCaught);
        }
    }
}
