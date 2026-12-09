using System.Collections.Generic;

namespace SCP500s.API
{
    public static partial class DefaultPills
    {
        private static void AddBoosts(List<PillDefinition> pills)
        {
            pills.Add(new PillDefinition
            {
                Id = 1,
                Key = "shadow",
                DisplayName = "SCP500-Shadow",
                Description = "Traverse les portes, silhouette d'ombre, pendant dix secondes.",
                GlowColor = "#FFA500",
                SpawnWeight = 10,
                MaxPerRound = 2,
                Message = Messages.Shadow,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Ghostly", Intensity = 1, Duration = 10f },
                    new EffectEntry { Type = "Fade", Intensity = 150, Duration = 10f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 2,
                Key = "sonic",
                DisplayName = "SCP500-Sonic",
                Description = "Bonus de vitesse extreme de courte duree.",
                GlowColor = "#FF00FF",
                SpawnWeight = 10,
                MaxPerRound = 2,
                Message = Messages.Sonic,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "MovementBoost", Intensity = 30, Duration = 10f },
                    new EffectEntry { Type = "Invigorated", Intensity = 1, Duration = 10f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 3,
                Key = "traker",
                DisplayName = "SCP500-Traker",
                Description = "Permet de voir tous les joueurs a travers les murs.",
                GlowColor = "#8E7CC3",
                SpawnWeight = 8,
                MaxPerRound = 1,
                Message = Messages.Traker,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Scp1344", Intensity = 1, Duration = 15f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 4,
                Key = "super",
                DisplayName = "Super SCP500",
                Description = "Invisible, rapide et silencieux.",
                GlowColor = "#00FFFF",
                SpawnWeight = 5,
                MaxPerRound = 1,
                Message = Messages.Super,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Invisible", Intensity = 1, Duration = 7f },
                    new EffectEntry { Type = "SilentWalk", Intensity = 10, Duration = 7f },
                    new EffectEntry { Type = "MovementBoost", Intensity = 20, Duration = 7f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 5,
                Key = "santa",
                DisplayName = "SCP500-Santa",
                Description = "Offre un objet tire au hasard.",
                GlowColor = "#FF69B4",
                SpawnWeight = 8,
                MaxPerRound = 1,
                Message = Messages.Santa,
                GrantOneRandomItem = true,
                GrantedItems = new List<ItemType>
                {
                    ItemType.ArmorHeavy,
                    ItemType.ArmorLight,
                    ItemType.GunAK,
                    ItemType.GunE11SR,
                    ItemType.Adrenaline,
                    ItemType.KeycardO5,
                    ItemType.SCP330,
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 8,
                Key = "yamato",
                DisplayName = "SCP500-Yamato",
                Description = "Augmente durablement votre vie maximale.",
                GlowColor = "#00FF00",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Yamato,
                MinimumMaxHealth = 150f,
                Heal = 150f,
            });
            pills.Add(new PillDefinition
            {
                Id = 13,
                Key = "vitality",
                DisplayName = "SCP500-Vitalite",
                Description = "Immunite aux effets negatifs pendant trente secondes.",
                GlowColor = "#7CFC00",
                SpawnWeight = 12,
                MaxPerRound = 3,
                Message = Messages.Vitality,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Vitality", Intensity = 1, Duration = 30f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 14,
                Key = "adrenaline",
                DisplayName = "SCP500-Adrenaline",
                Description = "Resistance aux degats et vitesse accrue.",
                GlowColor = "#FF4500",
                SpawnWeight = 10,
                MaxPerRound = 2,
                Message = Messages.Adrenaline,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "DamageReduction", Intensity = 50, Duration = 15f },
                    new EffectEntry { Type = "MovementBoost", Intensity = 15, Duration = 15f },
                    new EffectEntry { Type = "Invigorated", Intensity = 1, Duration = 15f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 15,
                Key = "stamina",
                DisplayName = "SCP500-Endurance",
                Description = "Endurance illimitee pendant trente secondes.",
                GlowColor = "#ADFF2F",
                SpawnWeight = 12,
                MaxPerRound = 3,
                Message = Messages.Stamina,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Invigorated", Intensity = 1, Duration = 30f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 17,
                Key = "surgeon",
                DisplayName = "SCP500-Chirurgien",
                Description = "Soins, rechargement et maniement des armes acceleres pendant 45 secondes.",
                GlowColor = "#40E0D0",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Surgeon,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Scp1853", Intensity = 1, Duration = 45f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 18,
                Key = "armor",
                DisplayName = "SCP500-Blindage",
                Description = "Vous equipe d'un gilet lourd.",
                GlowColor = "#708090",
                SpawnWeight = 6,
                MaxPerRound = 1,
                Message = Messages.Armor,
                GrantedItems = new List<ItemType>
                {
                    ItemType.ArmorHeavy,
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 19,
                Key = "arsenal",
                DisplayName = "SCP500-Arsenal",
                Description = "Une arme tiree au hasard.",
                GlowColor = "#B8860B",
                SpawnWeight = 4,
                MaxPerRound = 1,
                Message = Messages.Arsenal,
                GrantOneRandomItem = true,
                GrantedItems = new List<ItemType>
                {
                    ItemType.GunCOM18,
                    ItemType.GunFSP9,
                    ItemType.GunCrossvec,
                    ItemType.GunE11SR,
                    ItemType.GunAK,
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 20,
                Key = "panacea",
                DisplayName = "SCP500-Panacee",
                Description = "Dissipe tous vos effets et vous soigne entierement.",
                GlowColor = "#98FB98",
                SpawnWeight = 6,
                MaxPerRound = 1,
                Message = Messages.Panacea,
                CureNegativeEffects = true,
                Heal = 200f,
            });
            pills.Add(new PillDefinition
            {
                Id = 21,
                Key = "juggernaut",
                DisplayName = "SCP500-Juggernaut",
                Description = "Vie maximale portee a 200 et degats reduits pendant une minute.",
                GlowColor = "#4682B4",
                SpawnWeight = 3,
                MaxPerRound = 1,
                Message = Messages.Juggernaut,
                MinimumMaxHealth = 200f,
                Heal = 200f,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "BodyshotReduction", Intensity = 4, Duration = 60f },
                    new EffectEntry { Type = "DamageReduction", Intensity = 40, Duration = 60f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 38,
                Key = "nightvision",
                DisplayName = "SCP500-Nyctalope",
                Description = "Vision nocturne et visee stabilisee.",
                GlowColor = "#7FFF00",
                SpawnWeight = 10,
                MaxPerRound = 2,
                Message = Messages.NightVision,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "NightVision", Intensity = 50, Duration = 60f },
                    new EffectEntry { Type = "FocusedVision", Intensity = 1, Duration = 60f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 39,
                Key = "passepartout",
                DisplayName = "SCP500-Passe-partout",
                Description = "Vous remet une carte O5.",
                GlowColor = "#FFDAB9",
                SpawnWeight = 4,
                MaxPerRound = 1,
                Message = Messages.Passepartout,
                GrantedItems = new List<ItemType>
                {
                    ItemType.KeycardO5,
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 40,
                Key = "feather",
                DisplayName = "SCP500-Plume",
                Description = "Vous ne pesez presque plus rien.",
                GlowColor = "#F0FFFF",
                SpawnWeight = 10,
                MaxPerRound = 2,
                Message = Messages.Feather,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Lightweight", Intensity = 60, Duration = 30f },
                    new EffectEntry { Type = "MovementBoost", Intensity = 10, Duration = 30f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 41,
                Key = "regeneration",
                DisplayName = "SCP500-Regeneration",
                Description = "Regenere 3 points de vie par seconde pendant vingt secondes.",
                GlowColor = "#90EE90",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Regeneration,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "AnomalousRegeneration", Intensity = 1, Duration = 20f },
                },
                RegenerationPerSecond = 3f,
                RegenerationSeconds = 20f,
            });
            pills.Add(new PillDefinition
            {
                Id = 16,
                Key = "cola",
                DisplayName = "SCP500-Cola",
                Description = "Vitesse et endurance infinie de SCP-207, qui ronge la vie en courant, jusqu'au prochain SCP-500. Ne pas boire d'Anti-SCP-207 par-dessus.",
                GlowColor = "#FF1493",
                SpawnWeight = 10,
                MaxPerRound = 2,
                Message = Messages.Cola,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Scp207", Intensity = 1, Duration = 0f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 30,
                Key = "anticola",
                DisplayName = "SCP500-AntiCola",
                Description = "Regeneration et bouclier d'Anti-SCP-207 jusqu'au prochain SCP-500. Ne pas boire de SCP-207 par-dessus.",
                GlowColor = "#C71585",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.AntiCola,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "AntiScp207", Intensity = 1, Duration = 0f },
                },
            });
        }
    }
}
