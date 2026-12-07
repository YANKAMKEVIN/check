using System;

namespace Check.Game.UI.Theme
{
    /// <summary>Couleur RVB (0..1) du thème, sans UnityEngine pour être testée hors Unity.</summary>
    public readonly struct TableRgb : IEquatable<TableRgb>
    {
        public readonly float R, G, B;

        public TableRgb(float r, float g, float b)
        {
            R = Math.Clamp(r, 0f, 1f);
            G = Math.Clamp(g, 0f, 1f);
            B = Math.Clamp(b, 0f, 1f);
        }

        public static TableRgb Hex(string hex)
        {
            hex = hex.TrimStart('#');
            if (hex.Length != 6) throw new ArgumentException("couleur #RRVVBB attendue", nameof(hex));
            int v = Convert.ToInt32(hex, 16);
            return new TableRgb(((v >> 16) & 255) / 255f, ((v >> 8) & 255) / 255f, (v & 255) / 255f);
        }

        public string ToHex() =>
            "#" + Byte(R).ToString("X2") + Byte(G).ToString("X2") + Byte(B).ToString("X2");

        static int Byte(float c) => (int)Math.Round(c * 255f);

        /// <summary>Luminance relative WCAG 2.1.</summary>
        public float Luminance => 0.2126f * Lin(R) + 0.7152f * Lin(G) + 0.0722f * Lin(B);

        static float Lin(float c) => c <= 0.04045f ? c / 12.92f : (float)Math.Pow((c + 0.055f) / 1.055f, 2.4f);

        public bool Equals(TableRgb o) => Byte(R) == Byte(o.R) && Byte(G) == Byte(o.G) && Byte(B) == Byte(o.B);
        public override bool Equals(object obj) => obj is TableRgb o && Equals(o);
        public override int GetHashCode() => (Byte(R) << 16) | (Byte(G) << 8) | Byte(B);
        public override string ToString() => ToHex();
    }

    /// <summary>Rôle d'une surface ou d'un texte dans l'interface « toile cirée et capsules ».</summary>
    public enum TableRole
    {
        /// <summary>Crème de la carte à jouer : fiches, boutons secondaires, panneaux.</summary>
        Card,
        /// <summary>Vert de la toile cirée : accents, cadre des cartes, sélection froide.</summary>
        Green,
        /// <summary>Rouge capsule : action principale, Check, pénalités, couleurs rouges.</summary>
        Red,
        /// <summary>Jaune capsule : sélection, carte choisie, compteurs.</summary>
        Yellow,
        /// <summary>Encre : texte courant sur crème et sur jaune.</summary>
        Ink,
    }

    /// <summary>
    /// Palette « toile cirée et capsules » (docs/tech/identite-visuelle.md) : vert de la toile cirée, rouge et jaune des
    /// capsules de bière, crème des cartes. Code pur : couleurs, contrastes WCAG, texte par surface, et rôle d'une
    /// couleur héritée de l'ancienne interface.
    /// </summary>
    public static class TablePalette
    {
        public static readonly TableRgb Green = TableRgb.Hex("#0F6B4A");
        public static readonly TableRgb Red = TableRgb.Hex("#D7262B");
        public static readonly TableRgb Yellow = TableRgb.Hex("#F6C431");
        public static readonly TableRgb Cream = TableRgb.Hex("#FAF4E3");

        /// <summary>Les quatre couleurs imposées, dans l'ordre de la fiche.</summary>
        public static readonly TableRgb[] Colors = { Green, Red, Yellow, Cream };

        /// <summary>Encre des textes : le vert de la toile poussé au noir.</summary>
        public static readonly TableRgb Ink = Mix(Green, new TableRgb(0f, 0f, 0f), 0.78f);
        /// <summary>Encre adoucie (textes secondaires), encore à 4,5:1 sur crème et sur jaune.</summary>
        public static readonly TableRgb InkSoft = Mix(Ink, Cream, 0.27f);
        /// <summary>Vert sombre de la toile sous les carreaux (fond des écrans, ombres).</summary>
        public static readonly TableRgb GreenDeep = Mix(Green, new TableRgb(0f, 0f, 0f), 0.45f);
        /// <summary>Crème ombrée : bord des cartes, dos des capsules, éléments éteints.</summary>
        public static readonly TableRgb CreamShade = Mix(Cream, Green, 0.16f);

        public const float BodyContrast = 4.5f;
        public const float LargeContrast = 3f;

        public static TableRgb Fill(TableRole role) => role switch
        {
            TableRole.Green => Green,
            TableRole.Red => Red,
            TableRole.Yellow => Yellow,
            TableRole.Ink => Ink,
            _ => Cream,
        };

        public static float Contrast(TableRgb a, TableRgb b)
        {
            float la = a.Luminance, lb = b.Luminance;
            return (Math.Max(la, lb) + 0.05f) / (Math.Min(la, lb) + 0.05f);
        }

        /// <summary>Texte le plus lisible sur une surface : encre ou crème.</summary>
        public static TableRgb TextOn(TableRgb fill) => Contrast(Ink, fill) >= Contrast(Cream, fill) ? Ink : Cream;

        public static TableRgb TextOn(TableRole role) => TextOn(Fill(role));

        /// <summary>Couleur d'un texte d'accent posé sur la crème d'une carte (le jaune y est illisible : encre).</summary>
        public static TableRgb AccentOnCard(TableRole role) =>
            Contrast(Fill(role), Cream) >= BodyContrast ? Fill(role) : Ink;

        /// <summary>
        /// Rôle d'une couleur de l'ancienne interface « Dernier Métro » (verre sombre, laiton, pétrole) : les écrans
        /// passent encore des couleurs ; elles sont ramenées à la palette. Très sombre = carte (le verre devient carte),
        /// très clair et peu saturé = encre (texte clair sur verre devient encre sur carte), rouge / orange = rouge,
        /// jaune / or = rouge aussi pour un texte (le jaune n'est lisible que comme fond), vert / bleu = vert.
        /// </summary>
        public static TableRole RoleOf(TableRgb c, bool isText)
        {
            float max = Math.Max(c.R, Math.Max(c.G, c.B)), min = Math.Min(c.R, Math.Min(c.G, c.B));
            float sat = max <= 0f ? 0f : (max - min) / max;
            if (!isText && max < 0.35f) return TableRole.Card;
            if (sat < 0.30f) return isText ? TableRole.Ink : (max > 0.6f ? TableRole.Card : TableRole.Ink);
            float hue = Hue(c, max, min);
            if (hue < 20f || hue >= 330f) return TableRole.Red;
            if (hue < 70f) return isText ? TableRole.Red : TableRole.Yellow;
            return TableRole.Green;
        }

        static float Hue(TableRgb c, float max, float min)
        {
            float d = max - min;
            if (d <= 0f) return 0f;
            float h;
            if (max == c.R) h = 60f * (((c.G - c.B) / d) % 6f);
            else if (max == c.G) h = 60f * ((c.B - c.R) / d + 2f);
            else h = 60f * ((c.R - c.G) / d + 4f);
            return h < 0f ? h + 360f : h;
        }

        public static TableRgb Mix(TableRgb a, TableRgb b, float t)
        {
            t = Math.Clamp(t, 0f, 1f);
            return new TableRgb(a.R + (b.R - a.R) * t, a.G + (b.G - a.G) * t, a.B + (b.B - a.B) * t);
        }
    }
}
