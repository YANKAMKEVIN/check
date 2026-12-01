using System;

namespace Check.Core
{
    /// <summary>
    /// Ce que le joueur a vécu pendant une partie : de quoi nommer sa victoire ou expliquer son élimination.
    /// Rempli au fil des événements du moteur (comme <see cref="PlayerStats"/>), remis à zéro à chaque partie.
    /// </summary>
    [Serializable]
    public sealed class MatchRecap
    {
        public int Players;
        /// <summary>Tours où le joueur a posé sa dernière carte (« Games »).</summary>
        public int RoundsSurvived;
        /// <summary>Cartes piochées en pénalité (7, joker, Check oublié).</summary>
        public int PenaltyCards;
        public int BiggestPenalty;
        public int ChecksSaid;
        public int ChecksForgotten;
        /// <summary>Cartes piochées pour des Checks oubliés.</summary>
        public int ForgottenCheckCards;
        public bool Won;
        /// <summary>Place finale (1 = vainqueur), 0 tant que le joueur est en course.</summary>
        public int Rank;
        /// <summary>Tour où le joueur a été éliminé (0 s'il ne l'a pas été).</summary>
        public int EliminatedAtRound;

        public bool IsOver => Rank > 0;

        public static MatchRecap Start(int players) => new MatchRecap { Players = players };

        /// <summary>
        /// Tient compte d'un événement. <paramref name="mine"/> : il concerne le joueur humain.
        /// <paramref name="aliveNow"/> : joueurs encore en course une fois l'événement appliqué.
        /// </summary>
        public void Record(GameEvent e, bool mine, int aliveNow, int roundNumber)
        {
            if (e == null || !mine || IsOver) return;
            switch (e.Kind)
            {
                case GameEventKind.CheckDeclared: ChecksSaid++; break;
                case GameEventKind.CheckForgotten:
                    ChecksForgotten++;
                    ForgottenCheckCards += e.Count;
                    AddPenalty(e.Count);
                    break;
                case GameEventKind.PenaltyDrawn: AddPenalty(e.Count); break;
                case GameEventKind.Finished: RoundsSurvived++; break;
                case GameEventKind.Eliminated:
                    Rank = Math.Max(2, aliveNow + 1);
                    EliminatedAtRound = roundNumber;
                    break;
                case GameEventKind.MatchWon:
                    Won = true;
                    Rank = 1;
                    break;
            }
        }

        void AddPenalty(int cards)
        {
            if (cards <= 0) return;
            PenaltyCards += cards;
            BiggestPenalty = Math.Max(BiggestPenalty, cards);
        }
    }
}
