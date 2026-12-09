using System.Collections.Generic;
using LabApi.Features.Wrappers;
using MEC;
using PlayerRoles;
using RandomGamemode.API;
using UnityEngine;

namespace RandomGamemode.Gamemodes
{
    public sealed class TntRun : GamemodeBase
    {
        // Loin au-dessus de la zone legere : ni salle, ni sol du jeu a cet endroit.
        private static readonly Vector3 Origin = new Vector3(0f, 500f, 0f);

        private const float TileSize = 4f;
        private const float TileThickness = 0.5f;
        private const float KillDepth = 6f;
        private const float PollSeconds = 0.2f;

        private readonly Dictionary<int, PrimitiveObjectToy> tiles = new Dictionary<int, PrimitiveObjectToy>();
        private readonly HashSet<int> crumbling = new HashSet<int>();

        private int size;

        public override string Key => "tntrun";

        public override string DisplayName => "TNT Run";

        protected override bool PlaysToLastStanding => true;

        public override bool CanStart(int playerCount) => playerCount >= 3;

        public override bool HumansOnly => true;

        protected override RoleTypeId HumanRole => RoleTypeId.ClassD;

        public override IEnumerator<float> Run()
        {
            yield return Timing.WaitForSeconds(3f);

            ConvertScpsToHumans();

            size = Mathf.Clamp(Config.TntRunGridSize, 4, 20);

            for (int x = 0; x < size; x++)
            {
                for (int z = 0; z < size; z++)
                {
                    PrimitiveObjectToy tile = PrimitiveObjectToy.Create(TilePosition(x, z), Quaternion.identity, new Vector3(TileSize, TileThickness, TileSize));
                    tile.Type = PrimitiveType.Cube;
                    tile.Color = (x + z) % 2 == 0 ? Color.red : Color.yellow;
                    tiles[x * size + z] = tile;
                }

                yield return Timing.WaitForOneFrame;
            }

            yield return Timing.WaitForSeconds(1f);

            int served = 0;

            foreach (Player player in ReadyPlayers())
            {
                if (!player.IsAlive)
                    continue;

                player.ClearInventory();
                player.Position = TilePosition(Random.Range(0, size), Random.Range(0, size)) + Vector3.up * 2f;

                if (++served % RoleChangesPerFrame == 0)
                    yield return Timing.WaitForOneFrame;
            }

            Announce(Settings.Description);

            yield return Timing.WaitForSeconds(3f);

            while (true)
            {
                Poll();
                yield return Timing.WaitForSeconds(PollSeconds);
            }
        }

        public override void Stop()
        {
            foreach (PrimitiveObjectToy tile in tiles.Values)
            {
                if (tile is not null && !tile.IsDestroyed)
                    tile.Destroy();
            }

            tiles.Clear();
            crumbling.Clear();
        }

        private void Poll()
        {
            foreach (Player player in Player.ReadyList)
            {
                if (player is null || player.IsDestroyed || !player.IsAlive || player.IsTutorial || player.IsDummy)
                    continue;

                Vector3 position = player.Position;

                if (position.y < Origin.y - KillDepth)
                {
                    player.Kill();
                    continue;
                }

                int x = Mathf.FloorToInt((position.x - Origin.x) / TileSize + size / 2f);
                int z = Mathf.FloorToInt((position.z - Origin.z) / TileSize + size / 2f);

                if (x < 0 || z < 0 || x >= size || z >= size)
                    continue;

                int index = x * size + z;

                if (!tiles.ContainsKey(index) || !crumbling.Add(index))
                    continue;

                Delay(Config.TntRunTileSeconds, () => Crumble(index));
            }
        }

        private void Crumble(int index)
        {
            if (!tiles.TryGetValue(index, out PrimitiveObjectToy tile))
                return;

            tiles.Remove(index);

            if (tile is not null && !tile.IsDestroyed)
                tile.Destroy();
        }

        private Vector3 TilePosition(int x, int z)
        {
            return Origin + new Vector3((x - size / 2f + 0.5f) * TileSize, 0f, (z - size / 2f + 0.5f) * TileSize);
        }
    }
}
