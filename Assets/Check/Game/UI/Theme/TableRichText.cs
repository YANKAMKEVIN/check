using System;
using System.Collections.Generic;

namespace Check.Game.UI.Theme
{
    /// <summary>
    /// Les textes riches du jeu (règles, journal, bilans, dont ceux du Core) portent des balises de couleur choisies pour
    /// un fond sombre. Sur la crème des cartes, elles sont ramenées à la palette : or et orange au rouge capsule, cyan au
    /// vert de la toile, gris bleuté à l'encre adoucie, rose au rouge. Code pur, testé.
    /// </summary>
    public static class TableRichText
    {
        static readonly Dictionary<string, string> Map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            ["#FFCC5C"] = TablePalette.Red.ToHex(),
            ["#FFA22E"] = TablePalette.Red.ToHex(),
            ["#FF5C73"] = TablePalette.Red.ToHex(),
            ["#FF5A6E"] = TablePalette.Red.ToHex(),
            ["#4DEBFF"] = TablePalette.Green.ToHex(),
            ["#9EADD1"] = TablePalette.InkSoft.ToHex(),
        };

        /// <summary>Le texte, ses balises &lt;color=#RRVVBB&gt; héritées remplacées par les couleurs de la palette.</summary>
        public static string Recolor(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf("<color=#", StringComparison.Ordinal) < 0) return text;
            foreach (var pair in Map)
                if (text.IndexOf(pair.Key, StringComparison.OrdinalIgnoreCase) >= 0)
                    text = text.Replace("<color=" + pair.Key, "<color=" + pair.Value, StringComparison.OrdinalIgnoreCase);
            return text;
        }

        /// <summary>Les couleurs héritées connues (pour les tests).</summary>
        public static IEnumerable<string> LegacyColors => Map.Keys;
    }
}
