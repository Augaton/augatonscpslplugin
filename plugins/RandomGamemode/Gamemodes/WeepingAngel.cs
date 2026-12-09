using System.Collections.Generic;
using AugatonLib.Random;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Wrappers;
using MEC;
using PlayerRoles;
using RandomGamemode.API;

namespace RandomGamemode.Gamemodes
{
    public sealed class WeepingAngel : GamemodeBase
    {
        private readonly HashSet<string> angels = new HashSet<string>();

        public override string Key => "weepingangel";

        public override string DisplayName => "Anges pleureurs";

        public override bool CanStart(int playerCount) => playerCount >= 4;

        public override IEnumerator<float> Run()
        {
            yield return Timing.WaitForSeconds(3f);

            angels.Clear();
            KeepRoundOpen = true;

            List<Player> players = ReadyPlayers();
            Chance.Shuffle(players);

            int angelCount = System.Math.Max(1, players.Count / Config.WeepingAngelPlayersPerAngel);

            for (int i = 0; i < players.Count; i++)
            {
                if (i < angelCount)
                {
                    angels.Add(players[i].UserId);
                    players[i].SetRole(RoleTypeId.Scp173);
                }
                else
                {
                    players[i].SetRole(RoleTypeId.ClassD);
                }

                if ((i + 1) % RoleChangesPerFrame == 0)
                    yield return Timing.WaitForOneFrame;
            }

            yield return Timing.WaitForSeconds(1f);

            foreach (Player player in Player.ReadyList)
            {
                if (player is null || player.IsDestroyed || !player.IsAlive || angels.Contains(player.UserId))
                    continue;

                player.ClearInventory();
                player.AddItem(ItemType.Flashlight);
            }

            KillLights(Config.WeepingAngelDarkSeconds);

            yield return Timing.WaitForSeconds(2f);
            Announce(Settings.Description);

            while (CountHumans() > 0)
                yield return Timing.WaitForSeconds(2f);

            KeepRoundOpen = false;
            EndRound(Text.WeepingAngelWon);
        }

        public override void Stop()
        {
            angels.Clear();
            RestoreLights();
        }

        // Toute mort rejoint les anges : le round n'a plus de survivant, ou il tient jusqu'a la limite de temps.
        public override void OnPlayerDied(PlayerDeathEventArgs ev)
        {
            string userId = ev?.Player?.UserId;

            if (string.IsNullOrEmpty(userId) || !KeepRoundOpen)
                return;

            Delay(2f, () =>
            {
                Player target = Player.Get(userId);

                if (target is null || target.IsDestroyed || target.IsAlive)
                    return;

                angels.Add(userId);
                target.SetRole(RoleTypeId.Scp173);
            });
        }

        public override void OnPlayerLeft(string userId)
        {
            if (!string.IsNullOrEmpty(userId))
                angels.Remove(userId);
        }

        private int CountHumans()
        {
            int humans = 0;

            foreach (Player player in Player.ReadyList)
            {
                if (player is not null && player.IsAlive && !player.IsTutorial && !player.IsDummy && !angels.Contains(player.UserId))
                    humans++;
            }

            return humans;
        }
    }
}
