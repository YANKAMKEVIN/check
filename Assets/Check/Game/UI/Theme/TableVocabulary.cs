namespace Check.Game.UI.Theme
{
    /// <summary>
    /// Vocabulaire du café : on ne « joue » pas, on distribue, on pose, on reprend la donne. Libellés des boutons lettrés
    /// en police de titre (Dela Gothic One).
    /// </summary>
    public static class TableVocabulary
    {
        /// <summary>Verbe principal de l'accueil, à la place de « Jouer ».</summary>
        public const string DealVerb = "Distribuer !";
        /// <summary>Lancement d'une partie réglée.</summary>
        public const string DealStart = "On distribue !";
        public const string ResumeDeal = "Reprendre la donne";
        public const string NewDeal = "Nouvelle donne";
        public const string Rules = "Règles";
        public const string Notebook = "Mon carnet";
        public const string DailyDeal = "Donne du jour";
        public const string Quit = "Quitter";
        public const string Tagline = "Le jeu de cartes du Cameroun";

        /// <summary>Boutons lettrés en police de titre.</summary>
        public static readonly string[] ButtonLabels = { DealVerb, DealStart, ResumeDeal, NewDeal, Rules, Notebook, DailyDeal, Quit };

        /// <summary>Plus long libellé qui tient dans un bouton de l'accueil au corps prévu.</summary>
        public const int MaxButtonLength = 20;

        /// <summary>Glyphes du sous-ensemble embarqué de Dela Gothic One (latin + accents français).</summary>
        public const string DisplayGlyphs = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 !?.,:;'’-+()«»…×/" +
                                            "ÀÂÇÉÈÊËÎÏÔŒÙÛÜàâçéèêëîïôœùûü";
    }

    /// <summary>Police de titre (Resources) : Dela Gothic One, SIL OFL 1.1, sous-ensemble latin, licence jointe.</summary>
    public static class TableType
    {
        public const string Display = "DelaGothicOne-Regular";
        public const string Licence = "DelaGothicOne-OFL.txt";
    }
}
