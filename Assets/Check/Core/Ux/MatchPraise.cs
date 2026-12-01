using System;

namespace Check.Core
{
    /// <summary>Titre d'une victoire : le mot change selon la manière dont la partie a été gagnée.</summary>
    public enum VictoryTitle { FirstWin, Flawless, CheckMaster, Survivor, OnFire, TableBoss, Duel, Classic }

    /// <summary>
    /// Fin de partie racontée : un titre de victoire qui varie, une phrase qui nomme la performance,
    /// une élimination expliquée en une phrase utile, et le prochain objectif annoncé.
    /// </summary>
    public static class MatchPraise
    {
        /// <summary>À partir de combien de cartes de pénalité une victoire devient un exploit de survie.</summary>
        public const int SurvivorPenalty = 8;
        /// <summary>Table assez grande pour en être le patron.</summary>
        public const int BigTable = 6;
        /// <summary>Série de victoires annoncée à l'avance.</summary>
        public static readonly int[] StreakMilestones = { 3, 5, 10, 20 };

        /// <summary>Le titre de la victoire (le carnet <paramref name="stats"/> compte déjà cette partie).</summary>
        public static VictoryTitle Title(MatchRecap recap, PlayerStats stats)
        {
            if (stats != null && stats.Won <= 1) return VictoryTitle.FirstWin;
            if (stats != null && stats.CurrentStreak >= StreakMilestones[0]) return VictoryTitle.OnFire;
            if (recap.PenaltyCards == 0) return VictoryTitle.Flawless;
            if (recap.PenaltyCards >= SurvivorPenalty) return VictoryTitle.Survivor;
            if (recap.Players >= BigTable) return VictoryTitle.TableBoss;
            if (recap.ChecksSaid >= 2 && recap.ChecksForgotten == 0) return VictoryTitle.CheckMaster;
            if (recap.Players == 2) return VictoryTitle.Duel;
            return VictoryTitle.Classic;
        }

        public static string TitleText(VictoryTitle title) => title switch
        {
            VictoryTitle.FirstWin => "PREMIÈRE VICTOIRE !",
            VictoryTitle.Flawless => "MAIN PROPRE !",
            VictoryTitle.CheckMaster => "ROI DU CHECK !",
            VictoryTitle.Survivor => "INCREVABLE !",
            VictoryTitle.OnFire => "SÉRIE EN FEU !",
            VictoryTitle.TableBoss => "PATRON DE LA TABLE !",
            VictoryTitle.Duel => "DUEL GAGNÉ !",
            _ => "VICTOIRE !",
        };

        /// <summary>La phrase qui nomme la performance, sous le titre.</summary>
        public static string Phrase(VictoryTitle title, MatchRecap recap, PlayerStats stats)
        {
            switch (title)
            {
                case VictoryTitle.FirstWin: return "Ta première partie gagnée : ton carnet s'ouvre.";
                case VictoryTitle.Flawless: return "Pas une seule carte de pénalité de toute la partie.";
                case VictoryTitle.CheckMaster: return $"{recap.ChecksSaid} Checks annoncés, aucun oublié.";
                case VictoryTitle.Survivor: return $"{recap.PenaltyCards} cartes de pénalité encaissées, et tu gagnes quand même.";
                case VictoryTitle.OnFire: return $"{stats?.CurrentStreak ?? StreakMilestones[0]} victoires d'affilée.";
                case VictoryTitle.TableBoss: return $"Seul debout sur {recap.Players} joueurs.";
                case VictoryTitle.Duel: return "Un contre un, et c'est toi qui restes.";
            }
            return recap.Players > 2 ? $"Tu as fait tomber tes {recap.Players - 1} adversaires, un par un." : "Bien joué.";
        }

        /// <summary>Titre d'une élimination : la place obtenue, jamais un simple « perdu ».</summary>
        public static string DefeatTitle(MatchRecap recap)
        {
            if (recap.Rank == 2) return "SI PRÈS DU BUT";
            return recap.Rank > 0 ? $"{recap.Rank}e SUR {recap.Players}" : "PARTIE FINIE";
        }

        /// <summary>Ce qui a coûté la partie, et quoi faire la prochaine fois : une seule phrase.</summary>
        public static string DefeatReason(MatchRecap recap)
        {
            if (recap.ChecksForgotten > 0)
                return $"{Plural(recap.ChecksForgotten, "Check oublié", "Checks oubliés")} : {recap.ForgottenCheckCards} cartes de pénalité. " +
                       "Touche CHECK ! avant de poser ton avant-dernière carte.";
            if (recap.BiggestPenalty >= 4)
                return $"Une pénalité de {recap.BiggestPenalty} cartes d'un coup : garde un 7 pour contrer le prochain cumul.";
            if (recap.PenaltyCards > 0)
                return $"{recap.PenaltyCards} cartes de pénalité piochées : pose tes 7 et tes jokers avant qu'on te les fasse payer.";
            if (recap.Rank == 2) return "Il ne restait que toi et le vainqueur : la revanche est à un toucher.";
            return "Tu es resté avec trop de cartes : pose plusieurs cartes de même valeur d'un coup dès que tu peux.";
        }

        /// <summary>Le prochain objectif, annoncé au moment de la victoire (null s'il n'y en a pas).</summary>
        public static string NextGoal(PlayerStats stats, int level)
        {
            if (stats == null) return null;
            foreach (int m in StreakMilestones)
            {
                if (stats.CurrentStreak >= m) continue;
                int left = m - stats.CurrentStreak;
                return $"Encore {Plural(left, "victoire", "victoires")} pour une série de {m}.";
            }
            return level < PlayerStats.Levels - 1 ? "Série au sommet : essaie le niveau au-dessus." : null;
        }

        static string Plural(int n, string one, string many) => n + " " + (n > 1 ? many : one);
    }
}
