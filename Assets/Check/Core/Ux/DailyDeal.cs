using System;

namespace Check.Core
{
    /// <summary>
    /// La donne du jour : la même partie pour tout le monde (mêmes cartes, même table), tirée d'une graine
    /// publique, le jour lui-même. Un rendez-vous quotidien, et un hasard que chacun peut vérifier.
    /// </summary>
    public static class DailyDeal
    {
        /// <summary>Le 1er décembre 2026 : donne du jour n° 1.</summary>
        public static readonly DateTime FirstDate = new DateTime(2026, 12, 1);

        /// <summary>Table de la donne du jour : quatre joueurs, adversaires de niveau moyen.</summary>
        public const int Players = 4;
        public const int Level = 1;

        /// <summary>Jour du joueur (jours depuis le 1er janvier 1970, à son heure locale).</summary>
        public static int DayOf(DateTime localNow) => (int)Math.Floor((localNow.Date - new DateTime(1970, 1, 1)).TotalDays);

        /// <summary>Numéro affiché (« Donne du jour n° 12 »).</summary>
        public static int Number(int day) => Math.Max(1, day - DayOf(FirstDate) + 1);

        /// <summary>Graine de la donne d'un jour : un simple brassage du numéro du jour, recalculable par tous.</summary>
        public static int Seed(int day)
        {
            unchecked
            {
                uint x = (uint)day * 2654435761u;
                x ^= x >> 15;
                x *= 2246822519u;
                x ^= x >> 13;
                return (int)x;
            }
        }
    }

    /// <summary>
    /// Série quotidienne : elle grandit d'un jour chaque fois que la donne du jour est jouée jusqu'au bout
    /// (gagnée ou non), et retombe après un jour manqué. Champs publics simples pour la sérialisation JSON.
    /// </summary>
    [Serializable]
    public sealed class DailyLog
    {
        /// <summary>Paliers de série annoncés à l'avance.</summary>
        public static readonly int[] Milestones = { 3, 7, 14, 30, 60, 100 };

        /// <summary>Dernier jour où la donne du jour a été terminée (-1 : jamais).</summary>
        public int LastDay = -1;
        public int Streak;
        public int BestStreak;
        public int Played;
        public int Won;
        /// <summary>La donne du dernier jour joué a été gagnée.</summary>
        public bool LastWon;

        /// <summary>Série encore vivante aujourd'hui (0 si un jour a été manqué).</summary>
        public int Current(int today) => LastDay >= 0 && today - LastDay >= 0 && today - LastDay <= 1 ? Streak : 0;

        public bool DoneToday(int today) => LastDay == today;

        /// <summary>La donne du jour vient d'être terminée. Renvoie vrai si le carnet a changé (une seule fois par jour).</summary>
        public bool Record(int today, bool won)
        {
            if (DoneToday(today)) return false;
            Streak = Current(today) + 1;
            BestStreak = Math.Max(BestStreak, Streak);
            LastDay = today;
            LastWon = won;
            Played++;
            if (won) Won++;
            return true;
        }

        /// <summary>Prochain palier à atteindre, 0 au-delà du dernier.</summary>
        public static int NextMilestone(int streak)
        {
            foreach (int m in Milestones)
                if (m > streak) return m;
            return 0;
        }

        /// <summary>« Série : 3 jours · prochain palier : 7 », « Commence ta série aujourd'hui ».</summary>
        public string Describe(int today)
        {
            int s = Current(today);
            if (s <= 0) return "Commence ta série aujourd'hui";
            int next = NextMilestone(s);
            string head = $"Série : {s} jour{(s > 1 ? "s" : "")}";
            return next > 0 ? $"{head} · prochain palier : {next}" : head;
        }
    }
}
