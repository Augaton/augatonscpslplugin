using System.Collections.Generic;
using AugatonLib.Random;
using AugatonLib.Spawning;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Features.Wrappers;
using MEC;
using PlayerRoles;
using RandomGamemode.API;
using UnityEngine;

namespace RandomGamemode.Gamemodes
{
    public sealed class CaptureTheFlag : GamemodeBase
    {
        private const RoleTypeId BlueRole = RoleTypeId.NtfSergeant;
        private const RoleTypeId RedRole = RoleTypeId.ChaosRifleman;
        private const float TouchRange = 2.5f;
        private const float PollSeconds = 0.5f;

        private readonly HashSet<string> blue = new HashSet<string>();
        private readonly Pickup[] flags = new Pickup[2];
        private readonly Vector3[] homes = new Vector3[2];
        private readonly string[] carriers = new string[2];
        private readonly int[] scores = new int[2];

        public override string Key => "capturetheflag";

        public override string DisplayName => "Capture du drapeau";

        public override bool CanStart(int playerCount) => playerCount >= 4;

        public override bool HumansOnly => true;

        protected override RoleTypeId HumanRole => BlueRole;

        public override IEnumerator<float> Run()
        {
            yield return Timing.WaitForSeconds(3f);

            if (!RoleSpawn.TryGetPosition(BlueRole, out homes[0]) || !RoleSpawn.TryGetPosition(RedRole, out homes[1]))
            {
                Abort();
                yield break;
            }

            KeepRoundOpen = true;

            List<Player> players = ReadyPlayers();
            Chance.Shuffle(players);

            for (int i = 0; i < players.Count; i++)
            {
                if (i % 2 == 0)
                    blue.Add(players[i].UserId);

                Deploy(players[i]);

                if ((i + 1) % RoleChangesPerFrame == 0)
                    yield return Timing.WaitForOneFrame;
            }

            ReturnFlag(0);
            ReturnFlag(1);
            Announce(Settings.Description);

            while (scores[0] < Config.CaptureTheFlagTarget && scores[1] < Config.CaptureTheFlagTarget)
            {
                yield return Timing.WaitForSeconds(PollSeconds);
                Poll();
            }

            KeepRoundOpen = false;
            EndRound(scores[0] >= Config.CaptureTheFlagTarget ? Text.CaptureTheFlagBlueWon : Text.CaptureTheFlagRedWon);
        }

        public override void Stop()
        {
            for (int i = 0; i < 2; i++)
            {
                flags[i]?.Destroy();
                flags[i] = null;
                carriers[i] = null;
                scores[i] = 0;
            }

            blue.Clear();
        }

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
            string userId = ev?.Player?.UserId;

            if (string.IsNullOrEmpty(userId) || !KeepRoundOpen)
                return;

            for (int i = 0; i < 2; i++)
            {
                if (carriers[i] == userId)
                    ReturnFlag(i);
            }

            Delay(Config.CaptureTheFlagRespawnSeconds, () =>
            {
                Player player = Player.Get(userId);

                if (player is not null && !player.IsDestroyed && !player.IsAlive)
                    Deploy(player);
            });
        }

        public override void OnPlayerLeft(string userId)
        {
            if (string.IsNullOrEmpty(userId))
                return;

            blue.Remove(userId);

            for (int i = 0; i < 2; i++)
            {
                if (carriers[i] == userId)
                    ReturnFlag(i);
            }
        }

        // Indice 0 = bleu, 1 = rouge. Un drapeau n'est pris que par l'autre camp, et se rapporte a la base du porteur,
        // a condition que son propre drapeau y soit.
        private void Poll()
        {
            foreach (Player player in Player.ReadyList)
            {
                if (player is null || player.IsDestroyed || !player.IsAlive)
                    continue;

                int own = blue.Contains(player.UserId) ? 0 : 1;
                int enemy = 1 - own;

                if (carriers[enemy] is null && flags[enemy] is not null && Near(player, flags[enemy].Position))
                {
                    carriers[enemy] = player.UserId;
                    flags[enemy].Destroy();
                    flags[enemy] = null;
                    Announce(own == 0 ? Text.CaptureTheFlagRedFlagTaken : Text.CaptureTheFlagBlueFlagTaken, 4);
                    continue;
                }

                if (carriers[enemy] == player.UserId && flags[own] is not null && Near(player, homes[own]))
                {
                    scores[own]++;
                    carriers[enemy] = null;
                    ReturnFlag(enemy);
                    Announce(Text.CaptureTheFlagScore
                        .Replace("%BLUE%", scores[0].ToString())
                        .Replace("%RED%", scores[1].ToString()), 4);
                }
            }
        }

        private static bool Near(Player player, Vector3 point) => (player.Position - point).sqrMagnitude <= TouchRange * TouchRange;

        private void ReturnFlag(int team)
        {
            carriers[team] = null;
            flags[team]?.Destroy();
            flags[team] = Pickup.Create(team == 0 ? ItemType.KeycardMTFCaptain : ItemType.KeycardChaosInsurgency, homes[team] + Vector3.up * 0.3f, Quaternion.identity);

            if (flags[team] is not null)
                flags[team].IsLocked = true;
        }

        private void Deploy(Player player)
        {
            bool isBlue = blue.Contains(player.UserId);

            player.SetRole(isBlue ? BlueRole : RedRole);
            MoveToSpawn(player, isBlue ? BlueRole : RedRole);
        }
    }
}
