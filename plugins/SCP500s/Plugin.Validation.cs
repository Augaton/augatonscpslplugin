using AugatonLib.Caching;
using AugatonLib.Effects;
using System;
using System.Collections.Generic;
using AugatonLib.Arbitration;
using AugatonLib.Bus;
using AugatonLib.Runtime;
using AugatonLib.Text;
using Cassie;
using LabApi.Events.Arguments.PlayerEvents;
using LabApi.Events.Arguments.ServerEvents;
using LabApi.Events.Handlers;
using LabApi.Features.Wrappers;
using MEC;
using SCP500s.API;
using UnityEngine;
using Logger = LabApi.Features.Console.Logger;


namespace SCP500s
{
    public sealed partial class Plugin
    {
        protected override void ValidateConfig()
        {
            EnsureLists();
            Config.SiteRequestCooldownSeconds = AtLeast("site_request_cooldown_seconds", Config.SiteRequestCooldownSeconds, 1f);

            ClampPercent(nameof(Config.ReplacementChancePercent), Config.ReplacementChancePercent, v => Config.ReplacementChancePercent = v);
            ClampPercent(nameof(Config.CoinSharePercent), Config.CoinSharePercent, v => Config.CoinSharePercent = v);
            ClampPercent(nameof(Config.RandomPillSharePercent), Config.RandomPillSharePercent, v => Config.RandomPillSharePercent = v);
            ClampUnit(nameof(Config.CassieGlitchChance), Config.CassieGlitchChance, v => Config.CassieGlitchChance = v);
            ClampUnit(nameof(Config.CassieJamChance), Config.CassieJamChance, v => Config.CassieJamChance = v);

            if (string.IsNullOrEmpty(Config.RandomPillKey))
            {
                Logger.Warn("RandomPillKey est vide, remis a chaos.");
                Config.RandomPillKey = "chaos";
            }

            if (!(Config.ChaosGoodWeight >= 0f && Config.ChaosBadWeight >= 0f && Config.ChaosNeutralWeight >= 0f))
            {
                Logger.Warn("Un poids de categorie de la pilule aleatoire est negatif, les trois sont remis a 33.");
                Config.ChaosGoodWeight = 33f;
                Config.ChaosBadWeight = 33f;
                Config.ChaosNeutralWeight = 33f;
            }

            if (!(Config.HintDuration > 0f))
            {
                Logger.Warn($"HintDuration ({Config.HintDuration}) invalide, remis a 5.");
                Config.HintDuration = 5f;
            }

            if (!(Config.RakunScale > 0f && Config.RakunScale <= 1f))
            {
                Logger.Warn($"RakunScale ({Config.RakunScale}) hors bornes, remis a 0.5.");
                Config.RakunScale = 0.5f;
            }

            if (!(Config.GiantScale >= 1f && Config.GiantScale <= 3f))
            {
                Logger.Warn($"GiantScale ({Config.GiantScale}) hors bornes, remis a 1.4.");
                Config.GiantScale = 1.4f;
            }

            if (!(Config.MaxEffectDuration > 0f))
            {
                Logger.Warn($"MaxEffectDuration ({Config.MaxEffectDuration}) invalide, remis a 300.");
                Config.MaxEffectDuration = 300f;
            }

            if (Config.MaxActiveGlows < 0)
            {
                Logger.Warn($"MaxActiveGlows ({Config.MaxActiveGlows}) negatif, remis a 60.");
                Config.MaxActiveGlows = 60;
            }

            if (Config.MaxInventorySlots < 1 || Config.MaxInventorySlots > 8)
            {
                Logger.Warn($"MaxInventorySlots ({Config.MaxInventorySlots}) hors bornes, remis a 8.");
                Config.MaxInventorySlots = 8;
            }

            Config.PillCooldownSeconds = AtLeast("pill_cooldown_seconds", Config.PillCooldownSeconds, 0.5f);

            if (!(Config.SpawnDelaySeconds >= 0f))
            {
                Logger.Warn($"SpawnDelaySeconds ({Config.SpawnDelaySeconds}) negatif, remis a 0.");
                Config.SpawnDelaySeconds = 0f;
            }

            if (!(Config.HintYCoordinate >= 0f && Config.HintYCoordinate <= 1080f))
            {
                Logger.Warn($"HintYCoordinate ({Config.HintYCoordinate}) hors de l'ecran, remis a 700.");
                Config.HintYCoordinate = 700f;
            }

            if (Config.HintFontSize < 10 || Config.HintFontSize > 60)
            {
                Logger.Warn($"HintFontSize ({Config.HintFontSize}) hors bornes 10-60, remis a 20.");
                Config.HintFontSize = 20;
            }

            if (!(Config.ContinuousSpawnIntervalSeconds >= 30f))
            {
                Logger.Warn($"ContinuousSpawnIntervalSeconds ({Config.ContinuousSpawnIntervalSeconds}) trop bas, remis a 30.");
                Config.ContinuousSpawnIntervalSeconds = 30f;
            }

            Config.MaxPillsOnGround = Mathf.Clamp(Config.MaxPillsOnGround, 1, 200);

            Config.RenewalDelaySeconds = Mathf.Max(0f, Config.RenewalDelaySeconds);

            if (Config.ContinuousSpawnTarget < 0)
            {
                Logger.Warn($"ContinuousSpawnTarget ({Config.ContinuousSpawnTarget}) negatif, remis a 0.");
                Config.ContinuousSpawnTarget = 0;
            }

            if (Config.ContinuousSpawnBatch < 1)
            {
                Logger.Warn($"ContinuousSpawnBatch ({Config.ContinuousSpawnBatch}) invalide, remis a 1.");
                Config.ContinuousSpawnBatch = 1;
            }

            if (!(Config.ContinuousSpawnPlayerDistance >= 0f))
            {
                Logger.Warn($"ContinuousSpawnPlayerDistance ({Config.ContinuousSpawnPlayerDistance}) negatif, remis a 0.");
                Config.ContinuousSpawnPlayerDistance = 0f;
            }

            if (!(Config.ContinuousSpawnSpacing >= 0f))
            {
                Logger.Warn($"ContinuousSpawnSpacing ({Config.ContinuousSpawnSpacing}) negatif, remis a 0.");
                Config.ContinuousSpawnSpacing = 0f;
            }

            if (Config.RadarMaxEntries < 1)
            {
                Logger.Warn($"RadarMaxEntries ({Config.RadarMaxEntries}) invalide, remis a 1.");
                Config.RadarMaxEntries = 1;
            }

            if (!(Config.ContagionRadius > 0f))
            {
                Logger.Warn($"ContagionRadius ({Config.ContagionRadius}) invalide, remis a 12.");
                Config.ContagionRadius = 12f;
            }

            if (Config.Pills.Count == 0)
                Logger.Warn("Le catalogue de pilules est vide, aucune pilule ne sera enregistree.");

            if (Config.SpawnMode != SpawnMode.SpawnPoints && Config.ReplaceableSourceItems.Count == 0)
                Logger.Warn("ReplaceableSourceItems est vide, le remplacement du loot ne fera rien.");

            ValidateEffects();
            ValidateCassieLines();
        }

        private void ValidateEffects()
        {
            foreach (PillDefinition pill in Config.Pills)
            {
                if (pill is not null)
                    ValidateEffects(pill.Key, pill.Effects);
            }

            foreach (ChaosOutcome outcome in Config.ChaosOutcomes)
            {
                if (outcome is not null)
                    ValidateEffects(outcome.Key, outcome.Effects);
            }
        }

        private static void ValidateEffects(string owner, List<EffectEntry> effects)
        {
            if (effects is null)
                return;

            foreach (EffectEntry effect in effects)
            {
                if (effect is null || string.IsNullOrEmpty(effect.Type) || EffectLookup.IsKnown(effect.Type))
                    continue;

                Logger.Warn($"Effet inconnu \"{effect.Type}\" dans {owner}, il sera ignore.");
            }
        }

        private void EnsureLists()
        {
            Config.Pills = Replace(nameof(Config.Pills), Config.Pills);
            Config.ChaosOutcomes = Replace(nameof(Config.ChaosOutcomes), Config.ChaosOutcomes);
            Config.ReplaceableSourceItems = Replace(nameof(Config.ReplaceableSourceItems), Config.ReplaceableSourceItems);
            Config.IgnoredRoles = Replace(nameof(Config.IgnoredRoles), Config.IgnoredRoles);
            Config.ForceWaveFactions = Replace(nameof(Config.ForceWaveFactions), Config.ForceWaveFactions);
            Config.CassieLines = Replace(nameof(Config.CassieLines), Config.CassieLines);
            Config.PillIncidents = Replace(nameof(Config.PillIncidents), Config.PillIncidents);
            Config.PillDropProfiles = Replace(nameof(Config.PillDropProfiles), Config.PillDropProfiles);
            Config.RandomOnlyPills = Replace(nameof(Config.RandomOnlyPills), Config.RandomOnlyPills);
            Config.KeycardUpgradePath = Replace(nameof(Config.KeycardUpgradePath), Config.KeycardUpgradePath);
        }

        private static List<T> Replace<T>(string name, List<T> value)
        {
            if (value is not null)
                return value;

            Logger.Warn($"{name} est nul dans la config, liste vide utilisee.");
            return new List<T>();
        }

        private string CheckCassieWords()
        {
            string unknown = CassieLines.FindUnknownWord(Config.CassieLines);

            return unknown is null ? null : $"mot inconnu : {unknown}";
        }

        private void ValidateCassieLines()
        {
            if (cassieLinesChecked || Announcer.LineDatabase == null)
                return;

            cassieLinesChecked = true;

            foreach (string line in Config.CassieLines)
            {
                if (!string.IsNullOrEmpty(line) && Announcer.CalculateDuration(line, new CassiePlaybackModifiers()) > 0d)
                    continue;

                Logger.Warn($"Annonce Cassie refusee par le jeu, elle ne sera jamais jouee : \"{line}\".");
            }
        }

        private static void ClampPercent(string name, float value, Action<float> setter)
        {
            if (value >= 0f && value <= 100f)
                return;

            float clamped = value < 0f ? 0f : 100f;
            Logger.Warn($"{name} ({value}) hors bornes 0-100, borne a {clamped}.");
            setter(clamped);
        }

        private static void ClampUnit(string name, float value, Action<float> setter)
        {
            if (value >= 0f && value <= 1f)
                return;

            float clamped = value < 0f ? 0f : 1f;
            Logger.Warn($"{name} ({value}) hors bornes 0-1, borne a {clamped}.");
            setter(clamped);
        }
    }
}
