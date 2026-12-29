using System;
using System.Collections.Generic;
using System.Linq;
using CustomPlayerEffects;
using InventorySystem.Items;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Handlers;
using LabApi.Features;
using LabApi.Features.Wrappers;
using LabApi.Loader.Features.Plugins;
using PlayerRoles;
using UnityEngine;

namespace CoinGambling
{
    public class CoinGamblingPlugin : Plugin<Config>
    {
        public override string Name => "CoinGambling";
        public override string Description => "Adds 20 positive, 5 negative, and 1 SCP teleport outcome to coin flips.";
        public override string Author => "YourName";
        public override Version Version => new Version(1, 0, 0);
        public override Version RequiredApiVersion => new Version(LabApiProperties.CompiledVersion);

        private readonly System.Random _rng = new System.Random();
        private readonly Dictionary<int, DateTime> _flipCooldowns = new Dictionary<int, DateTime>();

        public override void Enable()
        {
            PlayerEvents.FlippedCoin += OnFlippedCoin;
        }

        public override void Disable()
        {
            PlayerEvents.FlippedCoin -= OnFlippedCoin;
            _flipCooldowns.Clear();
        }

        private void OnFlippedCoin(PlayerFlippedCoinEventArgs ev)
        {
            if (!Config.IsEnabled || ev.Player == null || !ev.Player.IsAlive)
                return;

            Player player = ev.Player;

            if (_flipCooldowns.TryGetValue(player.PlayerId, out DateTime lastFlip) &&
                (DateTime.UtcNow - lastFlip).TotalMilliseconds < 500)
            {
                return;
            }
            _flipCooldowns[player.PlayerId] = DateTime.UtcNow;

            int totalWeight = Config.PositiveWeight + Config.NegativeWeight + Config.ScpTeleportWeight;
            if (totalWeight <= 0)
                return;

            int roll = _rng.Next(totalWeight);

            if (roll < Config.PositiveWeight)
            {
                TriggerPositive(player);
            }
            else if (roll < Config.PositiveWeight + Config.NegativeWeight)
            {
                TriggerNegative(player);
            }
            else
            {
                TriggerScpTeleport(player);
            }

            if (ev.CoinItem != null && _rng.Next(100) < Config.BreakCoinChance)
            {
                player.RemoveItem(ev.CoinItem);
            }
        }

        private void TriggerPositive(Player player)
        {
            if (Config.EnabledPositiveIds == null || Config.EnabledPositiveIds.Count == 0)
                return;

            int pick = Config.EnabledPositiveIds[_rng.Next(Config.EnabledPositiveIds.Count)];
            string msg = string.Empty;

            switch (pick)
            {
                case 1:
                    player.Heal(50f);
                    msg = "<color=#55FF55>+50 HP!</color>";
                    break;
                case 2:
                    player.Health = player.MaxHealth;
                    msg = "<color=#55FF55>Full Heal!</color>";
                    break;
                case 3:
                    player.ArtificialHealth = Mathf.Min(player.MaxArtificialHealth, player.ArtificialHealth + 50f);
                    msg = "<color=#55FF55>+50 AHP Shield!</color>";
                    break;
                case 4:
                    player.EnableEffect<MovementBoost>(25, 15f);
                    msg = "<color=#55FF55>Speed Boost (15s)!</color>";
                    break;
                case 5:
                    player.EnableEffect<Scp207>(1, 20f);
                    msg = "<color=#55FF55>Cola Rush (20s)!</color>";
                    break;
                case 6:
                    player.EnableEffect<Invisible>(1, 10f);
                    msg = "<color=#55FF55>Invisibility (10s)!</color>";
                    break;
                case 7:
                    player.EnableEffect<DamageReduction>(30, 20f);
                    msg = "<color=#55FF55>30% Damage Reduction (20s)!</color>";
                    break;
                case 8:
                    player.EnableEffect<Invigorated>(1, 25f);
                    msg = "<color=#55FF55>Infinite Stamina (25s)!</color>";
                    break;
                case 9:
                    player.EnableEffect<Vitality>(1, 30f);
                    msg = "<color=#55FF55>Vitality Immunity (30s)!</color>";
                    break;
                case 10:
                    player.EnableEffect<RainbowTaste>(1, 20f);
                    msg = "<color=#55FF55>Rainbow Taste (20s)!</color>";
                    break;
                case 11:
                    player.AddItem(ItemType.Medkit);
                    msg = "<color=#55FF55>Free Medkit!</color>";
                    break;
                case 12:
                    player.AddItem(ItemType.Adrenaline);
                    msg = "<color=#55FF55>Free Adrenaline!</color>";
                    break;
                case 13:
                    player.AddItem(ItemType.Painkillers);
                    msg = "<color=#55FF55>Free Painkillers!</color>";
                    break;
                case 14:
                    player.AddItem(ItemType.SCP500);
                    msg = "<color=#55FF55>Jackpot: SCP-500!</color>";
                    break;
                case 15:
                    player.AddItem(ItemType.SCP207);
                    msg = "<color=#55FF55>Free SCP-207 Cola!</color>";
                    break;
                case 16:
                    player.AddItem(ItemType.KeycardGuard);
                    msg = "<color=#55FF55>Free Guard Keycard!</color>";
                    break;
                case 17:
                    player.AddItem(ItemType.KeycardFacilityManager);
                    msg = "<color=#55FF55>Facility Manager Keycard!</color>";
                    break;
                case 18:
                    player.AddItem(ItemType.Flashlight);
                    msg = "<color=#55FF55>Tactical Flashlight!</color>";
                    break;
                case 19:
                    player.AddItem(ItemType.Radio);
                    msg = "<color=#55FF55>Free Radio!</color>";
                    break;
                case 20:
                    player.AddItem(ItemType.GrenadeFlash);
                    msg = "<color=#55FF55>Free Flashbang!</color>";
                    break;
            }

            if (!string.IsNullOrEmpty(msg))
                player.SendBroadcast(msg, Config.BroadcastDuration);
        }

        private void TriggerNegative(Player player)
        {
            if (Config.EnabledNegativeIds == null || Config.EnabledNegativeIds.Count == 0)
                return;

            int pick = Config.EnabledNegativeIds[_rng.Next(Config.EnabledNegativeIds.Count)];
            string msg = string.Empty;

            switch (pick)
            {
                case 1:
                    player.Damage(35f, "Unlucky coin flip.");
                    msg = "<color=#FF5555>Bad Luck: -35 HP!</color>";
                    break;
                case 2:
                    player.EnableEffect<Sinkhole>(1, 10f);
                    msg = "<color=#FF5555>Slowed by Sinkhole (10s)!</color>";
                    break;
                case 3:
                    player.EnableEffect<Flashed>(1, 8f);
                    msg = "<color=#FF5555>Blinded (8s)!</color>";
                    break;
                case 4:
                    player.EnableEffect<Deafened>(1, 12f);
                    msg = "<color=#FF5555>Deafened (12s)!</color>";
                    break;
                case 5:
                    player.EnableEffect<Concussed>(1, 10f);
                    msg = "<color=#FF5555>Concussed (10s)!</color>";
                    break;
            }

            if (!string.IsNullOrEmpty(msg))
                player.SendBroadcast(msg, Config.BroadcastDuration);
        }

        private void TriggerScpTeleport(Player player)
        {
            List<Player> activeScps = Player.List
                .Where(p => p.IsAlive && p.Team == Team.SCPs && p.Role != RoleTypeId.Scp079)
                .ToList();

            if (activeScps.Count == 0)
            {
                player.SendBroadcast("<color=#FFFF55>You rolled SCP Teleport, but no ground SCPs are alive!</color>", Config.BroadcastDuration);
                return;
            }

            Player targetScp = activeScps[_rng.Next(activeScps.Count)];
            player.Position = targetScp.Position + Vector3.up * 0.5f;
            player.SendBroadcast($"<color=#FF0000>CURSED COIN: Teleported to {targetScp.Role}!</color>", Config.BroadcastDuration);
        }
    }
}
