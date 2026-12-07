using System;
using System.IO;
using System.Linq;
using Check.Game.UI.Theme;
using NUnit.Framework;

namespace Check.Tests.Theme
{
    /// <summary>Identité « toile cirée et capsules » (docs/tech/identite-visuelle.md).</summary>
    public class TableThemeTests
    {
        static string Root => Path.GetFullPath(Path.Combine(TestContext.CurrentContext.TestDirectory, "../../../../.."));
        static string Resources => Path.Combine(Root, "Assets/Check/Game/UI/Resources");
        static string FontPath => Path.Combine(Resources, TableType.Display + ".ttf");

        [Test]
        public void Palette_QuatreCouleursImposees()
        {
            Assert.That(TablePalette.Colors.Select(c => c.ToHex()), Is.EqualTo(new[] { "#0F6B4A", "#D7262B", "#F6C431", "#FAF4E3" }));
            Assert.That(TableRgb.Hex("#0f6b4a"), Is.EqualTo(TablePalette.Green));
            Assert.Throws<ArgumentException>(() => TableRgb.Hex("#123"));
        }

        [TestCase(TableRole.Card)]
        [TestCase(TableRole.Green)]
        [TestCase(TableRole.Red)]
        [TestCase(TableRole.Yellow)]
        [TestCase(TableRole.Ink)]
        public void TexteCourant_LisibleSurChaqueSurface(TableRole role)
        {
            var fill = TablePalette.Fill(role);
            Assert.That(TablePalette.Contrast(TablePalette.TextOn(fill), fill), Is.GreaterThanOrEqualTo(TablePalette.BodyContrast), role.ToString());
        }

        [Test]
        public void Encre_SurCremeEtSurJaune()
        {
            Assert.That(TablePalette.TextOn(TableRole.Card), Is.EqualTo(TablePalette.Ink));
            Assert.That(TablePalette.TextOn(TableRole.Yellow), Is.EqualTo(TablePalette.Ink));
            Assert.That(TablePalette.TextOn(TableRole.Red), Is.EqualTo(TablePalette.Cream));
            Assert.That(TablePalette.Contrast(TablePalette.InkSoft, TablePalette.Cream), Is.GreaterThanOrEqualTo(TablePalette.BodyContrast));
            Assert.That(TablePalette.Contrast(TablePalette.InkSoft, TablePalette.Yellow), Is.GreaterThanOrEqualTo(TablePalette.BodyContrast));
        }

        [Test]
        public void Accents_SurLaCreme_JamaisDeJauneEnTexte()
        {
            foreach (var role in new[] { TableRole.Green, TableRole.Red, TableRole.Yellow, TableRole.Ink })
                Assert.That(TablePalette.Contrast(TablePalette.AccentOnCard(role), TablePalette.Cream), Is.GreaterThanOrEqualTo(TablePalette.BodyContrast), role.ToString());
            Assert.That(TablePalette.AccentOnCard(TableRole.Yellow), Is.EqualTo(TablePalette.Ink));
        }

        [Test]
        public void CouleursHeritees_RameneesALaPalette()
        {
            // Verre sombre de l'ancienne interface : une carte crème.
            Assert.That(TablePalette.RoleOf(new TableRgb(0.035f, 0.03f, 0.08f), false), Is.EqualTo(TableRole.Card));
            // Texte clair sur verre : de l'encre.
            Assert.That(TablePalette.RoleOf(new TableRgb(0.90f, 0.95f, 1f), true), Is.EqualTo(TableRole.Ink));
            // Or et laiton : rouge en texte, jaune en fond.
            Assert.That(TablePalette.RoleOf(new TableRgb(1f, 0.80f, 0.36f), true), Is.EqualTo(TableRole.Red));
            Assert.That(TablePalette.RoleOf(new TableRgb(1f, 0.80f, 0.36f), false), Is.EqualTo(TableRole.Yellow));
            // Rose des cœurs : rouge ; pétrole et cyan : vert.
            Assert.That(TablePalette.RoleOf(new TableRgb(1f, 0.36f, 0.45f), true), Is.EqualTo(TableRole.Red));
            Assert.That(TablePalette.RoleOf(new TableRgb(0.47f, 0.78f, 0.80f), false), Is.EqualTo(TableRole.Green));
            // Les couleurs de la palette gardent leur rôle.
            Assert.That(TablePalette.RoleOf(TablePalette.Red, false), Is.EqualTo(TableRole.Red));
            Assert.That(TablePalette.RoleOf(TablePalette.Green, false), Is.EqualTo(TableRole.Green));
            Assert.That(TablePalette.RoleOf(TablePalette.Yellow, false), Is.EqualTo(TableRole.Yellow));
            Assert.That(TablePalette.RoleOf(TablePalette.Cream, false), Is.EqualTo(TableRole.Card));
        }

        [Test]
        public void TextesRiches_BalisesHeriteesRecolorees()
        {
            string before = "<b><color=#FFCC5C>But</color></b> · <color=#ff5c73>♥ ♦</color> · <color=#4DEBFF>Check !</color>";
            string after = TableRichText.Recolor(before);
            Assert.That(after, Does.Contain("<color=" + TablePalette.Red.ToHex() + ">But"));
            Assert.That(after, Does.Contain("<color=" + TablePalette.Green.ToHex() + ">Check !"));
            foreach (var legacy in TableRichText.LegacyColors)
                Assert.That(after.IndexOf("<color=" + legacy, StringComparison.OrdinalIgnoreCase), Is.LessThan(0), legacy);
            Assert.That(TableRichText.Recolor("sans balise"), Is.EqualTo("sans balise"));
            Assert.That(TableRichText.Recolor(null), Is.Null);
        }

        [Test]
        public void TextesDuCore_ToutesLeursCouleursSontConnues()
        {
            // Toute balise <color=#…> des règles et du journal doit être recolorée, sinon elle resterait faite pour un fond sombre.
            var sources = Directory.GetFiles(Path.Combine(Root, "Assets/Check"), "*.cs", SearchOption.AllDirectories)
                .Where(f => !f.Contains("/Theme/"));
            var known = TableRichText.LegacyColors.Select(c => c.ToUpperInvariant()).ToHashSet();
            foreach (var file in sources)
                foreach (System.Text.RegularExpressions.Match m in System.Text.RegularExpressions.Regex.Matches(File.ReadAllText(file), "<color=(#[0-9A-Fa-f]{6})>"))
                    Assert.That(known, Does.Contain(m.Groups[1].Value.ToUpperInvariant()), $"{Path.GetFileName(file)} : {m.Value}");
        }

        [Test]
        public void Vocabulaire_DistribuerPasJouer()
        {
            Assert.That(TableVocabulary.DealVerb, Is.EqualTo("Distribuer !"));
            foreach (var label in TableVocabulary.ButtonLabels)
            {
                Assert.That(label, Does.Not.Contain("Jouer").IgnoreCase, label);
                Assert.That(label.Length, Is.LessThanOrEqualTo(TableVocabulary.MaxButtonLength), label);
                Assert.That(label, Does.Not.Contain("—"), label);
                foreach (char c in label)
                    Assert.That(TableVocabulary.DisplayGlyphs, Does.Contain(c.ToString()), $"« {c} » dans « {label} »");
            }
        }

        [Test]
        public void Police_EmbarqueeAvecSaLicenceOFL()
        {
            Assert.That(File.Exists(FontPath), Is.True, FontPath);
            Assert.That(File.ReadAllText(Path.Combine(Resources, TableType.Licence)), Does.Contain("SIL Open Font License"));
        }

        [Test]
        public void Police_DessineTousLesGlyphesAutorises()
        {
            var cmap = TrueTypeCmap.CodePoints(FontPath);
            foreach (char c in TableVocabulary.DisplayGlyphs)
                Assert.That(cmap, Does.Contain((int)c), $"« {c} » (U+{(int)c:X4}) absent de Dela Gothic One");
        }

        [Test]
        public void Capsule_ImmobilePuisPichenette()
        {
            Assert.That(TableMotion.Width(TableMotion.Spin + TableMotion.Settle + 0.5f), Is.EqualTo(1f));
            Assert.That(TableMotion.Wobble(TableMotion.Spin + TableMotion.Settle + 0.5f), Is.EqualTo(0f));
            // Pendant la toupie, la capsule passe par la tranche (largeur minimale) sans jamais disparaître.
            float min = 1f;
            for (float t = 0f; t < TableMotion.Spin; t += 0.005f) min = Math.Min(min, TableMotion.Width(t));
            Assert.That(min, Is.EqualTo(0.08f).Within(0.02f));
            Assert.That(TableMotion.Width(TableMotion.Spin - 0.0001f), Is.GreaterThan(0.9f), "retombe de face");
            // Retombée : vibration amortie, bornée.
            float max = 0f;
            for (float t = TableMotion.Spin; t < TableMotion.Spin + TableMotion.Settle; t += 0.005f) max = Math.Max(max, Math.Abs(TableMotion.Wobble(t)));
            Assert.That(max, Is.InRange(2f, 10f));
            Assert.That(TableMotion.Width(TableMotion.Period + 3f), Is.EqualTo(TableMotion.Width(3f)), "périodique");
            Assert.That(TableMotion.Width(-TableMotion.Period + 3f), Is.EqualTo(TableMotion.Width(3f)), "temps négatif");
        }
    }
}
