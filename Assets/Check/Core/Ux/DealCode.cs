using System;
using System.Collections.Generic;
using System.Text;

namespace Check.Core
{
    /// <summary>
    /// Hasard vérifiable : chaque partie a un code de donne (sa graine, écrite en clair). Avec ce code, n'importe
    /// qui peut redistribuer exactement les mêmes cartes et vérifier que rien n'a été arrangé.
    /// </summary>
    public static class DealCode
    {
        // Alphabet de Crockford : pas de I, L, O ni U, pour un code qu'on peut dicter sans erreur.
        const string Alphabet = "0123456789ABCDEFGHJKMNPQRSTVWXYZ";
        const int Length = 7;
        const int Group = 4;

        /// <summary>« 3F7K-9QX » : la graine en sept caractères.</summary>
        public static string Format(int seed)
        {
            uint v = unchecked((uint)seed);
            var chars = new char[Length];
            for (int i = Length - 1; i >= 0; i--)
            {
                chars[i] = Alphabet[(int)(v & 31)];
                v >>= 5;
            }
            return new string(chars, 0, Group) + "-" + new string(chars, Group, Length - Group);
        }

        /// <summary>Relit un code (minuscules, espaces, tiret oublié, O pour 0 ou I/L pour 1 : tout est accepté).</summary>
        public static bool TryParse(string code, out int seed)
        {
            seed = 0;
            if (string.IsNullOrWhiteSpace(code)) return false;
            ulong v = 0;
            int digits = 0;
            foreach (char raw in code.Trim().ToUpperInvariant())
            {
                if (raw == '-' || raw == ' ') continue;
                char c = raw == 'O' ? '0' : raw == 'I' || raw == 'L' ? '1' : raw;
                int d = Alphabet.IndexOf(c);
                if (d < 0 || ++digits > Length) return false;
                v = (v << 5) | (uint)d;
            }
            if (digits != Length || v > uint.MaxValue) return false;
            seed = unchecked((int)(uint)v);
            return true;
        }

        /// <summary>Premier donneur d'une partie, tiré de la graine seule (donc vérifiable lui aussi).</summary>
        public static int FirstDealer(int seed, int players)
        {
            if (players <= 0) return 0;
            return new Random(unchecked(seed * 31 + 17)).Next(players);
        }

        /// <summary>
        /// Redistribue le premier tour d'une partie à partir de son code : la main de chaque joueur (dans l'ordre
        /// de la table) et la carte retournée. C'est exactement ce que le jeu a distribué.
        /// </summary>
        public static DealtRound FirstRound(RuleSet rules, int players, int seed)
        {
            var match = new Match(rules ?? RuleSet.Default, players, new SystemRandom(seed), FirstDealer(seed, players));
            match.StartRound();
            var round = match.Round;
            var hands = new List<IReadOnlyList<Card>>();
            for (int p = 0; p < players; p++) hands.Add(new List<Card>(round.Hand(round.SeatOf(p))));
            return new DealtRound(hands, round.Top, match.Dealer);
        }

        /// <summary>Résumé lisible d'une donne, pour la comparer d'un coup d'œil.</summary>
        public static string Describe(DealtRound deal)
        {
            var sb = new StringBuilder();
            for (int p = 0; p < deal.Hands.Count; p++)
                sb.Append(p == 0 ? "Toi : " : $"Joueur {p + 1} : ").Append(string.Join(" ", deal.Hands[p])).Append('\n');
            return sb.Append("Carte retournée : ").Append(deal.StartCard).ToString();
        }
    }

    /// <summary>Le premier tour tel qu'il a été distribué.</summary>
    public sealed class DealtRound
    {
        /// <summary>Main de chaque joueur, par identifiant (0 = le joueur humain).</summary>
        public readonly IReadOnlyList<IReadOnlyList<Card>> Hands;
        public readonly Card StartCard;
        public readonly int Dealer;

        public DealtRound(IReadOnlyList<IReadOnlyList<Card>> hands, Card startCard, int dealer)
        {
            Hands = hands;
            StartCard = startCard;
            Dealer = dealer;
        }
    }
}
