namespace Check.Core
{
    /// <summary>
    /// La toute première partie : pas d'écran de réglages, pas de prénom à saisir. Un seul adversaire, facile,
    /// et les règles expliquées au fil du jeu par les bulles de <see cref="FirstGameTips"/>.
    /// </summary>
    public static class FirstGamePlan
    {
        /// <summary>Un duel : un tour suffit pour finir la partie et comprendre le but.</summary>
        public const int Players = 2;
        /// <summary>Adversaire le plus facile.</summary>
        public const int Level = 0;

        /// <summary>Vrai tant que le joueur n'a terminé aucune partie et n'en a aucune en cours.</summary>
        public static bool Applies(PlayerStats stats, bool hasSavedGame) => !hasSavedGame && (stats == null || stats.Played == 0);
    }
}
