using System.Collections.Generic;

namespace SCP500s.API
{
    public static partial class DefaultPills
    {
        private static void AddUtilities(List<PillDefinition> pills)
        {
            pills.Add(new PillDefinition
            {
                Id = 60,
                Key = "bouclier",
                DisplayName = "SCP500-Bouclier",
                Description = "Vous entoure de points de vie artificiels qui s'erodent lentement.",
                GlowColor = "#5F9EA0",
                SpawnWeight = 12,
                MaxPerRound = 3,
                Message = Messages.Shield,
                ArtificialHealth = 60f,
            });
            pills.Add(new PillDefinition
            {
                Id = 61,
                Key = "munitions",
                DisplayName = "SCP500-Munitions",
                Description = "Remplit vos reserves de munitions pour vos armes, ou de tous calibres sans arme.",
                GlowColor = "#CD853F",
                SpawnWeight = 10,
                MaxPerRound = 3,
                Message = Messages.Ammo,
                Behaviour = PillBehaviour.AmmoRefill,
            });
            pills.Add(new PillDefinition
            {
                Id = 62,
                Key = "recensement",
                DisplayName = "SCP500-Recensement",
                Description = "Revele combien de survivants compte chaque camp.",
                GlowColor = "#87CEFA",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = string.Empty,
                Behaviour = PillBehaviour.Census,
            });
            pills.Add(new PillDefinition
            {
                Id = 63,
                Key = "radar",
                DisplayName = "SCP500-Radar",
                Description = "Indique a quelle distance se trouvent les SCP encore en vie.",
                GlowColor = "#FF6347",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = string.Empty,
                Behaviour = PillBehaviour.ScpRadar,
            });
            pills.Add(new PillDefinition
            {
                Id = 64,
                Key = "promotion",
                DisplayName = "SCP500-Promotion",
                Description = "Remplace votre meilleure carte d'acces par la suivante.",
                GlowColor = "#AFEEEE",
                SpawnWeight = 6,
                MaxPerRound = 2,
                Message = Messages.Promotion,
                Behaviour = PillBehaviour.KeycardUpgrade,
            });
            pills.Add(new PillDefinition
            {
                Id = 65,
                Key = "infirmier",
                DisplayName = "SCP500-Infirmier",
                Description = "Donne une trousse de soins et des antidouleurs.",
                GlowColor = "#FF7F7F",
                SpawnWeight = 10,
                MaxPerRound = 3,
                Message = Messages.Medic,
                GrantedItems = new List<ItemType>
                {
                    ItemType.Medkit,
                    ItemType.Painkillers,
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 66,
                Key = "sourdine",
                DisplayName = "SCP500-Sourdine",
                Description = "Rend vos pas silencieux pendant une minute.",
                GlowColor = "#778899",
                SpawnWeight = 10,
                MaxPerRound = 2,
                Message = Messages.Silence,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "SilentWalk", Intensity = 10, Duration = 60f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 67,
                Key = "camouflage",
                DisplayName = "SCP500-Camouflage",
                Description = "Rend votre silhouette translucide pendant trente secondes.",
                GlowColor = "#E6E6FA",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Camouflage,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Fade", Intensity = 180, Duration = 30f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 68,
                Key = "vaccin",
                DisplayName = "SCP500-Vaccin",
                Description = "Guerit vos maux et vous protege des effets negatifs pendant une minute.",
                GlowColor = "#00FA9A",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Vaccine,
                CureNegativeEffects = true,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Vitality", Intensity = 1, Duration = 60f },
                    new EffectEntry { Type = "RainbowTaste", Intensity = 3, Duration = 60f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 69,
                Key = "ration",
                DisplayName = "SCP500-Ration",
                Description = "Petit soin immediat et quelques points de vie artificiels.",
                GlowColor = "#F4A460",
                SpawnWeight = 16,
                MaxPerRound = 5,
                Message = Messages.Ration,
                Heal = 40f,
                ArtificialHealth = 20f,
            });
            pills.Add(new PillDefinition
            {
                Id = 70,
                Key = "marathon",
                DisplayName = "SCP500-Marathon",
                Description = "Endurance infinie et foulee allongee pendant une minute.",
                GlowColor = "#32CD32",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Marathon,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "Invigorated", Intensity = 1, Duration = 60f },
                    new EffectEntry { Type = "MovementBoost", Intensity = 10, Duration = 60f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 71,
                Key = "pieces",
                DisplayName = "SCP500-Tirelire",
                Description = "Deux pieces pour tenter votre chance a pile ou face.",
                GlowColor = "#DB7093",
                SpawnWeight = 8,
                MaxPerRound = 3,
                Message = Messages.Coins,
                GrantedItems = new List<ItemType>
                {
                    ItemType.Coin,
                    ItemType.Coin,
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 72,
                Key = "bonbons",
                DisplayName = "SCP500-Friandise",
                Description = "Un sachet de bonbons SCP-330.",
                GlowColor = "#F0E68C",
                SpawnWeight = 6,
                MaxPerRound = 2,
                Message = Messages.Candy,
                GrantedItems = new List<ItemType>
                {
                    ItemType.SCP330,
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 73,
                Key = "radio",
                DisplayName = "SCP500-Talkie",
                Description = "Une radio pour rester en contact.",
                GlowColor = "#6495ED",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Radio,
                GrantedItems = new List<ItemType>
                {
                    ItemType.Radio,
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 74,
                Key = "lampe",
                DisplayName = "SCP500-Lanterne",
                Description = "Une lampe torche pour les zones sans lumiere.",
                GlowColor = "#FFFACD",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Lamp,
                GrantedItems = new List<ItemType>
                {
                    ItemType.Flashlight,
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 75,
                Key = "clairvoyance",
                DisplayName = "SCP500-Clairvoyance",
                Description = "Dissipe le brouillard a vos yeux pendant une minute : vous voyez bien plus loin.",
                GlowColor = "#BC8F8F",
                SpawnWeight = 8,
                MaxPerRound = 2,
                Message = Messages.Clairvoyance,
                Effects = new List<EffectEntry>
                {
                    new EffectEntry { Type = "FogControl", Intensity = 1, Duration = 60f },
                },
            });
            pills.Add(new PillDefinition
            {
                Id = 76,
                Key = "incident",
                DisplayName = "SCP500-Incident",
                Description = "Provoque un incident de site, avec SiteIncidents.",
                GlowColor = "#FA8072",
                SpawnWeight = 6,
                MaxPerRound = 1,
                Message = Messages.Incident,
                Behaviour = PillBehaviour.TriggerIncident,
            });
            pills.Add(new PillDefinition
            {
                Id = 77,
                Key = "largage",
                DisplayName = "SCP500-Largage",
                Description = "Appelle un largage de ravitaillement, avec SupplyDrop.",
                GlowColor = "#66CDAA",
                SpawnWeight = 4,
                MaxPerRound = 1,
                Message = Messages.SurpriseDrop,
                Behaviour = PillBehaviour.SurpriseDrop,
            });
        }
    }
}
