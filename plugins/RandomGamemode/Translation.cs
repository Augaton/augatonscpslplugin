using System.ComponentModel;

namespace RandomGamemode
{
    public sealed class Translation
    {
        [Description("Reponse quand la cle de mode demandee n'existe pas. %KEY% est remplace par la cle saisie.")]
        public string UnknownGamemode { get; set; } = "Mode \"%KEY%\" inconnu. Utilisez gamemode list pour voir les cles disponibles.";

        [Description("Reponse quand un mode est force pour le prochain round. %KEY% est remplace par la cle du mode.")]
        public string GamemodeForced { get; set; } = "Le mode \"%KEY%\" sera active au prochain round.";

        [Description("Reponse quand le forcage de mode est annule.")]
        public string GamemodeCleared { get; set; } = "Le forcage de mode a ete annule.";

        [Description("Reponse quand un mode est demarre immediatement. %KEY% est remplace par la cle du mode.")]
        public string GamemodeStarted { get; set; } = "Le mode \"%KEY%\" a ete demarre immediatement.";

        [Description("Reponse quand le mode en cours est arrete.")]
        public string GamemodeStopped { get; set; } = "Le mode en cours a ete arrete.";

        [Description("Reponse quand aucun mode n'est actif.")]
        public string NoActiveGamemode { get; set; } = "Aucun mode n'est actif.";

        [Description("Reponse quand un mode tourne deja.")]
        public string AlreadyRunning { get; set; } = "Un mode est deja en cours. Utilisez gamemode stop d'abord.";

        [Description("Reponse quand la commande exige un round en cours.")]
        public string RoundNotStarted { get; set; } = "Le round n'a pas commence.";

        [Description("Broadcast d'annonce du Juggernaut. %PLAYER% est remplace par son pseudo.")]
        public string JuggernautAnnouncement { get; set; } = "<size=30><color=red>%PLAYER% est le Juggernaut. Abattez-le.</color></size>";

        [Description("Broadcast a la mort du Juggernaut. %PLAYER% est remplace par son pseudo.")]
        public string JuggernautDefeated { get; set; } = "<size=30><color=green>Le Juggernaut %PLAYER% est tombe.</color></size>";

        [Description("Dernier joueur en vie d'un mode comme Dodgeball ou Randomizer. %PLAYER% est son pseudo.")]
        public string LastStandingWinner { get; set; } = "<size=30><color=green>%PLAYER% est le dernier debout.</color></size>";

        [Description("Broadcast du vainqueur du Gun Game. %PLAYER% est remplace par son pseudo.")]
        public string GunGameWinner { get; set; } = "<size=35><color=yellow>%PLAYER% a termine le Gun Game.</color></size>";

        [Description("Hint de passage de palier au Gun Game. %TIER% est remplace par le numero du palier.")]
        public string GunGameTier { get; set; } = "<color=yellow>Palier %TIER%</color>";

        [Description("Chacun pour soi : vainqueur. %PLAYER% est son pseudo.")]
        public string FreeForAllWinner { get; set; } = "<size=35><color=yellow>%PLAYER% remporte le Chacun pour soi.</color></size>";

        [Description("Chacun pour soi : hint d'elimination. %KILLS% et %TARGET% sont le score et l'objectif.")]
        public string FreeForAllScore { get; set; } = "<color=yellow>%KILLS% / %TARGET% eliminations</color>";

        [Description("Anges pleureurs : victoire des anges quand il ne reste aucun humain.")]
        public string WeepingAngelWon { get; set; } = "<size=30><color=red>Plus aucun humain. Les anges ont gagne.</color></size>";

        [Description("Cache-cache inverse : annonce du cache. %PLAYER% est son pseudo.")]
        public string ReverseHideAndSeekHider { get; set; } = "<size=30><color=yellow>%PLAYER% se cache. Les autres arrivent bientot.</color></size>";

        [Description("Cache-cache inverse : lacher des chasseurs.")]
        public string ReverseHideAndSeekReleased { get; set; } = "<size=30><color=red>Les chasseurs sont laches.</color></size>";

        [Description("Cache-cache inverse : le cache a tenu jusqu'au bout.")]
        public string ReverseHideAndSeekSurvived { get; set; } = "<size=30><color=green>Le cache a survecu.</color></size>";

        [Description("Cache-cache inverse : le cache est tombe.")]
        public string ReverseHideAndSeekCaught { get; set; } = "<size=30><color=red>Les chasseurs ont eu le cache.</color></size>";

        [Description("Capture du drapeau : le drapeau rouge est pris par le camp bleu.")]
        public string CaptureTheFlagRedFlagTaken { get; set; } = "<size=26><color=#3399ff>Le drapeau rouge est pris.</color></size>";

        [Description("Capture du drapeau : le drapeau bleu est pris par le camp rouge.")]
        public string CaptureTheFlagBlueFlagTaken { get; set; } = "<size=26><color=green>Le drapeau bleu est pris.</color></size>";

        [Description("Capture du drapeau : score. %BLUE% et %RED% sont les captures de chaque camp.")]
        public string CaptureTheFlagScore { get; set; } = "<size=26>Bleu %BLUE% - %RED% Rouge</size>";

        [Description("Capture du drapeau : victoire du camp bleu.")]
        public string CaptureTheFlagBlueWon { get; set; } = "<size=30><color=#3399ff>Le camp bleu gagne.</color></size>";

        [Description("Capture du drapeau : victoire du camp rouge.")]
        public string CaptureTheFlagRedWon { get; set; } = "<size=30><color=green>Le camp rouge gagne.</color></size>";

        [Description("Roulette russe : le revolver est tendu. %PLAYER% est le joueur designe.")]
        public string RussianRouletteSpin { get; set; } = "<size=30><color=yellow>%PLAYER% prend le revolver...</color></size>";

        [Description("Roulette russe : la balle part. %PLAYER% est le joueur touche.")]
        public string RussianRouletteBang { get; set; } = "<size=30><color=red>BANG. %PLAYER% est mort.</color></size>";

        [Description("Roulette russe : chambre vide. %PLAYER% est le joueur epargne.")]
        public string RussianRouletteClick { get; set; } = "<size=30><color=green>Clic. %PLAYER% survit.</color></size>";

        [Description("Zones condamnees : fin du mode, quand toutes les zones sont fermees et que la surface tient encore.")]
        public string ClosingZoneSurvivors { get; set; } = "<size=30><color=green>Les survivants de la surface ont tenu.</color></size>";

        [Description("Course aux generateurs : progression. %ENGAGED% sur %TOTAL%, %SECONDS% secondes restantes.")]
        public string GeneratorRaceProgress { get; set; } = "<size=26>Generateurs %ENGAGED%/%TOTAL% - %SECONDS% s</size>";

        [Description("Zones condamnees : avertissement. %ZONE% est la zone, %SECONDS% le delai.")]
        public string ClosingZoneWarning { get; set; } = "<size=26><color=orange>%ZONE% sera condamnee dans %SECONDS% s.</color></size>";

        [Description("Cache-cache : fin de la traque. %COUNT% est le nombre de survivants.")]
        public string HideAndSeekSurvivorCount { get; set; } = "<size=26>Survivants : %COUNT%</size>";

        [Description("Broadcast du vote. %OPTIONS% est remplace par la liste numerotee des modes.")]
        public string VoteBroadcast { get; set; } = "<size=28><color=yellow>Mode special au prochain round ! Console (~) : .votemode numero</color>\n%OPTIONS%</size>";

        [Description("Reponse quand aucun vote n'est ouvert.")]
        public string VoteClosed { get; set; } = "Aucun vote n'est ouvert.";

        [Description("Reponse a un numero invalide.")]
        public string VoteInvalid { get; set; } = "Numero invalide. Tapez .votemode pour voir les choix.";

        [Description("Reponse quand le joueur vote trop vite.")]
        public string VoteTooFast { get; set; } = "Attendez un instant avant de revoter.";

        [Description("Reponse quand la commande ne vient pas d'un joueur.")]
        public string VotePlayerOnly { get; set; } = "Commande reservee aux joueurs.";

        [Description("Cache-cache : le chasseur entre en jeu.")]
        public string HideAndSeekReleased { get; set; } = "<size=30><color=red>Le chasseur est lache.</color></size>";

        [Description("Cache-cache : les survivants ont tenu.")]
        public string HideAndSeekSurvived { get; set; } = "<size=30><color=green>Les survivants ont tenu jusqu'au bout.</color></size>";

        [Description("Patate chaude : nouveau porteur de la bombe. %PLAYER% est son pseudo.")]
        public string HotPotatoCarrier { get; set; } = "<size=30><color=orange>%PLAYER% a la bombe !</color></size>";

        [Description("Patate chaude : le dernier survivant. %PLAYER% est son pseudo.")]
        public string HotPotatoWinner { get; set; } = "<size=30><color=green>%PLAYER% remporte la partie.</color></size>";

        [Description("Un traitre parmi nous : message prive du traitre.")]
        public string TraitorSecret { get; set; } = "<size=30><color=red>Vous etes le traitre. Eliminez-les sans vous faire prendre.</color></size>";

        [Description("Un traitre parmi nous : message au tireur qui a tue un innocent.")]
        public string TraitorWrongTarget { get; set; } = "<size=30><color=yellow>C'etait un innocent : vous perdez votre equipement.</color></size>";

        [Description("Un traitre parmi nous : le traitre est tombe. %PLAYER% est son pseudo.")]
        public string TraitorCaught { get; set; } = "<size=30><color=green>%PLAYER% etait le traitre. Les innocents gagnent.</color></size>";

        [Description("Un traitre parmi nous : le traitre est le dernier en vie. %PLAYER% est son pseudo.")]
        public string TraitorWon { get; set; } = "<size=30><color=red>%PLAYER% etait le traitre, et il a gagne.</color></size>";

        [Description("Un traitre parmi nous : le traitre a quitte le serveur.")]
        public string TraitorLeft { get; set; } = "<size=30><color=yellow>Le traitre a fui le serveur. Les innocents gagnent.</color></size>";

        [Description("Un traitre parmi nous : le temps est ecoule. %PLAYER% est le pseudo du traitre.")]
        public string TraitorEscapedJustice { get; set; } = "<size=30><color=green>Fin de l'enquete, les survivants gagnent. %PLAYER% etait le traitre.</color></size>";

        [Description("Roi de la salle : annonce de la salle. %ROOM% est son nom.")]
        public string KingOfTheHillRoom { get; set; } = "<size=30><color=yellow>Prenez la salle eclairee en jaune : %ROOM%.</color></size>";

        [Description("Roi de la salle : score. %GUARDS% et %RAIDERS% sont les scores du NTF et du Chaos.")]
        public string KingOfTheHillProgress { get; set; } = "<size=26>NTF %GUARDS% - %RAIDERS% Chaos</size>";

        [Description("Roi de la salle : victoire du NTF.")]
        public string KingOfTheHillGuardsWon { get; set; } = "<size=30><color=#3399ff>Le NTF tient la salle et gagne.</color></size>";

        [Description("Roi de la salle : victoire du Chaos.")]
        public string KingOfTheHillRaidersWon { get; set; } = "<size=30><color=green>Le Chaos tient la salle et gagne.</color></size>";

        [Description("Escorte : annonce de depart. %PLAYER% est le pseudo du scientifique.")]
        public string EscortStart { get; set; } = "<size=30><color=#3399ff>NTF : escortez %PLAYER% jusqu'a la sortie. Chaos : abattez-le.</color></size>";

        [Description("Escorte : le scientifique est sorti.")]
        public string EscortSucceeded { get; set; } = "<size=30><color=#3399ff>Le scientifique est sorti : le NTF gagne.</color></size>";

        [Description("Escorte : le scientifique est mort, ou le temps est ecoule.")]
        public string EscortFailed { get; set; } = "<size=30><color=green>Le scientifique n'est pas sorti : le Chaos gagne.</color></size>";

        [Description("Zones condamnees : annonce d'une zone. %ZONE% est son nom.")]
        public string ClosingZoneCondemned { get; set; } = "<size=30><color=red>%ZONE% est condamnee. Partez immediatement.</color></size>";

        [Description("Zones condamnees : cause de mort.")]
        public string ClosingZoneDeath { get; set; } = "Zone condamnee";

        [Description("Zones condamnees : nom de la zone legere.")]
        public string ClosingZoneLight { get; set; } = "La zone de confinement legere";

        [Description("Zones condamnees : nom de la zone lourde.")]
        public string ClosingZoneHeavy { get; set; } = "La zone de confinement lourde";

        [Description("Zones condamnees : nom de la zone d'entree.")]
        public string ClosingZoneEntrance { get; set; } = "La zone d'entree";

        [Description("Course aux generateurs : tous les generateurs tournent.")]
        public string GeneratorRaceWon { get; set; } = "<size=30><color=green>Tous les generateurs tournent : les humains gagnent.</color></size>";

        [Description("Course aux generateurs : le temps est ecoule.")]
        public string GeneratorRaceLost { get; set; } = "<size=30><color=red>Temps ecoule : les SCP gagnent.</color></size>";

        [Description("Confirmation du vote. %MODE% est remplace par le mode choisi.")]
        public string VoteRegistered { get; set; } = "Vote enregistre pour %MODE%.";
    }
}
