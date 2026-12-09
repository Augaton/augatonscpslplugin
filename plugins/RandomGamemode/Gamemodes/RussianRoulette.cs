using System.Collections.Generic;
using AugatonLib.Random;
using AugatonLib.Text;
using LabApi.Features.Wrappers;
using MEC;
using PlayerRoles;
using RandomGamemode.API;

namespace RandomGamemode.Gamemodes
{
    public sealed class RussianRoulette : GamemodeBase
    {
        private const int Chambers = 6;

        private int chamber;
        private int bulletAt;

        public override string Key => "russianroulette";

        public override string DisplayName => "Roulette russe";

        protected override bool PlaysToLastStanding => true;

        public override bool CanStart(int playerCount) => playerCount >= 3;

        public override bool HumansOnly => true;

        protected override RoleTypeId HumanRole => RoleTypeId.ClassD;

        public override IEnumerator<float> Run()
        {
            yield return Timing.WaitForSeconds(3f);

            ConvertScpsToHumans();
            Reload();

            int served = 0;

            foreach (Player player in ReadyPlayers())
            {
                if (!player.IsAlive)
                    continue;

                player.ClearInventory();
                player.AddItem(ItemType.Coin);

                if (++served % RoleChangesPerFrame == 0)
                    yield return Timing.WaitForOneFrame;
            }

            yield return Timing.WaitForSeconds(2f);
            Announce(Settings.Description);

            while (true)
            {
                yield return Timing.WaitForSeconds(Config.RussianRouletteSeconds);

                Player target = PickTarget();

                if (target is null)
                    continue;

                string name = SafeText.Nickname(target);
                string userId = target.UserId;

                Announce(Text.RussianRouletteSpin.Replace("%PLAYER%", name), 5, true);

                yield return Timing.WaitForSeconds(5f);

                target = Player.Get(userId);

                if (target is null || target.IsDestroyed || !target.IsAlive)
                    continue;

                if (chamber == bulletAt)
                {
                    Announce(Text.RussianRouletteBang.Replace("%PLAYER%", name), 5, true);
                    target.Kill();
                    Reload();
                }
                else
                {
                    Announce(Text.RussianRouletteClick.Replace("%PLAYER%", name), 5, true);
                    chamber++;
                }
            }
        }

        public override void Stop() => chamber = 0;

        private void Reload()
        {
            chamber = 0;
            bulletAt = UnityEngine.Random.Range(0, Chambers);
        }

        private static Player PickTarget()
        {
            List<Player> alive = new List<Player>(32);

            foreach (Player player in Player.ReadyList)
            {
                if (player is not null && !player.IsDestroyed && player.IsAlive && !player.IsTutorial && !player.IsDummy)
                    alive.Add(player);
            }

            return Chance.Pick(alive);
        }
    }
}
