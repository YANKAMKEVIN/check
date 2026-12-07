using System;
using Check.Core;
using Check.Game.UI.Theme;
using Check.Game.Visuals;
using UnityEngine;
using UnityEngine.UI;

namespace Check.Game.UI
{
    /// <summary>
    /// Palette et fabriques d'éléments uGUI au style « toile cirée et capsules » (Theme/) : les panneaux sont des cartes
    /// à jouer crème posées sur la table, les boutons des cartes, les compteurs des capsules de bière.
    /// Les noms historiques des couleurs restent (les écrans les utilisent), leurs teintes suivent la nouvelle palette.
    /// </summary>
    public static class UIKit
    {
        /// <summary>Accent froid (ex-laiton) : vert de la toile cirée.</summary>
        public static readonly Color Cyan = TableKit.Green;
        /// <summary>Accent vif (ex-pétrole clair) : rouge capsule (Check, Quitter).</summary>
        public static readonly Color Magenta = TableKit.Red;
        /// <summary>Fond des panneaux (ex-verre sombre) : crème de carte, presque opaque.</summary>
        public static readonly Color Glass = TableKit.Of(TablePalette.Cream, 0.97f);
        public static readonly Color GlassStrong = TableKit.Of(TablePalette.Cream, 1f);
        /// <summary>Texte courant : encre (sur crème et sur jaune).</summary>
        public static readonly Color Text = TableKit.Ink;
        public static readonly Color TextDim = TableKit.InkSoft;
        public static readonly Color Danger = TableKit.Red;
        /// <summary>Accent principal (ex-or) : rouge capsule, lisible sur crème (4,5:1).</summary>
        public static readonly Color Gold = TableKit.Red;
        public static readonly Color Copper = TableKit.Red;
        public static readonly Color Amber = TableKit.Red;
        /// <summary>Liserés (ex-pétrole) : vert de la toile.</summary>
        public static readonly Color Indigo = TableKit.Green;
        public static readonly Color Success = TableKit.Green;
        /// <summary>Rouge des cœurs / carreaux, sur crème.</summary>
        public static readonly Color SuitRed = TableKit.Red;
        /// <summary>Jaune capsule : sélection (fond seulement, jamais en texte sur crème).</summary>
        public static readonly Color Yellow = TableKit.Yellow;
        /// <summary>Crème des cartes, pour un texte posé sur rouge ou sur vert.</summary>
        public static readonly Color Cream = TableKit.Cream;

        static Font font;
        static Sprite rounded, roundedOutline, glow, circle, triangle;

        public static Font Font
        {
            get
            {
                if (font == null) font = OsFontWithSuits() ?? Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
                return font;
            }
        }

        static Font displayFont;
        static bool displayLoaded;

        /// <summary>
        /// Police de titre (Dela Gothic One, OFL, sous-ensemble latin dans Resources) pour les titres, les boutons et
        /// les écrans de fin ; les textes longs gardent <see cref="Font"/>. Repli sur celle-ci si absente.
        /// Elle n'a pas les symboles ♠ ♥ ♦ ♣ : ne pas l'utiliser pour un texte qui en contient.
        /// </summary>
        public static Font DisplayFont
        {
            get
            {
                if (!displayLoaded)
                {
                    displayLoaded = true;
                    displayFont = Resources.Load<Font>(TableType.Display);
                }
                return displayFont != null ? displayFont : Font;
            }
        }

        /// <summary>Passe un texte en police d'affichage (titres).</summary>
        public static Text Display(Text t)
        {
            t.font = DisplayFont;
            t.fontStyle = FontStyle.Normal; // la police est déjà grasse : pas de faux gras
            return t;
        }

        public static bool HasSuitSymbol(string text) =>
            text != null && text.IndexOfAny(new[] { '♠', '♥', '♦', '♣' }) >= 0;

        /// <summary>
        /// Sur mobile, la police intégrée n'a pas les symboles ♠ ♥ ♦ ♣ (et les polices système varient d'un
        /// téléphone à l'autre) : on embarque Noto Sans Symbols 2, qui ne contient que des symboles, et
        /// les lettres passent par son repli sur la police système (Roboto, Helvetica…), réglé à l'import.
        /// </summary>
        static Font OsFontWithSuits()
        {
            if (!Application.isMobilePlatform) return null;
            return Resources.Load<Font>("CheckSuits");
        }

        /// <summary>Rectangle arrondi blanc (9-slice), teinté par Image.color.</summary>
        public static Sprite Rounded => rounded != null ? rounded : (rounded = MakeRounded(64, 22, false));
        public static Sprite RoundedOutline => roundedOutline != null ? roundedOutline : (roundedOutline = MakeRounded(64, 22, true));
        public static Sprite Glow => glow != null ? glow : (glow = MakeGlow(64));
        /// <summary>Disque plein antialiasé (avatars, pastilles).</summary>
        public static Sprite Circle => circle != null ? circle : (circle = MakeRounded(128, 64, false));

        /// <summary>Triangle plein pointé vers la droite (pictogramme « lecture » / vitesse).</summary>
        public static Sprite Triangle => triangle != null ? triangle : (triangle = MakeTriangle(64));

        static Sprite MakeTriangle(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[size * size];
            float x0 = size * 0.18f, x1 = size * 0.86f;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float fx = x + 0.5f, fy = y + 0.5f;
                    float half = (x1 - fx) / (x1 - x0) * size * 0.38f; // demi-hauteur du triangle à cette abscisse
                    float d = Mathf.Min(fx - x0, half - Mathf.Abs(fy - size * 0.5f));
                    float a = Mathf.Clamp01(d + 0.5f);
                    px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        static Sprite MakeRounded(int size, int radius, bool outlineOnly)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp, filterMode = FilterMode.Bilinear };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = Mathf.Max(radius - x - 0.5f, x + 0.5f - (size - radius), 0f);
                    float dy = Mathf.Max(radius - y - 0.5f, y + 0.5f - (size - radius), 0f);
                    float d = Mathf.Sqrt(dx * dx + dy * dy) - radius; // < 0 à l'intérieur
                    float a = Mathf.Clamp01(0.5f - d);
                    if (outlineOnly) a *= Mathf.Clamp01(d + 3.5f);
                    px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
                new Vector4(radius, radius, radius, radius));
        }

        static Sprite MakeGlow(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp };
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float u = (x + 0.5f) / size * 2f - 1f, v = (y + 0.5f) / size * 2f - 1f;
                    float a = Mathf.Clamp01(1f - Mathf.Sqrt(u * u + v * v));
                    px[y * size + x] = new Color32(255, 255, 255, (byte)(a * a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5; // UI
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            return rt;
        }

        public static RectTransform Stretch(RectTransform rt, float left = 0, float bottom = 0, float right = 0, float top = 0)
        {
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = new Vector2(left, bottom);
            rt.offsetMax = new Vector2(-right, -top);
            return rt;
        }

        public static RectTransform Anchor(RectTransform rt, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        /// <summary>
        /// Panneau = carte à jouer posée sur la table : face crème (ou la couleur de la palette qui joue le rôle de
        /// <paramref name="color"/> : un verre sombre hérité devient une carte), double filet intérieur de la couleur
        /// d'accent, ombre portée. Le filet est l'enfant « Outline » (les écrans le recolorent).
        /// </summary>
        public static Image Panel(string name, Transform parent, Color color, bool outline = true, Color? outlineColor = null)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = TableKit.Face;
            img.type = Image.Type.Sliced;
            var face = TableKit.Remap(color, false);
            // Une carte reste opaque : un verre translucide hérité laisserait voir la table à travers le crème.
            if (TablePalette.RoleOf(TableKit.ToRgb(color), false) == TableRole.Card) face.a = color.a <= 0.01f ? 0f : Mathf.Max(color.a, 0.96f);
            img.color = face;
            if (outline && face.a > 0f)
            {
                TableKit.AddShadow(rt, 6f, 0.28f * face.a);
                var ol = Rect("Outline", rt);
                Stretch(ol);
                var oi = ol.gameObject.AddComponent<Image>();
                oi.sprite = TableKit.Frame;
                oi.type = Image.Type.Sliced;
                var frame = TableKit.Remap(outlineColor ?? Cyan, false);
                if (frame == face || TablePalette.RoleOf(TableKit.ToRgb(frame), false) == TableRole.Card) frame = Cyan;
                if (face != GlassStrong && face != Glass && TablePalette.RoleOf(TableKit.ToRgb(face), false) != TableRole.Card) frame = Cream;
                oi.color = new Color(frame.r, frame.g, frame.b, 0.85f);
                oi.raycastTarget = false;
                // Le filet ne doit pas compter comme un élément des layout groups du panneau.
                ol.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            }
            return img;
        }

        public static Text Label(string name, Transform parent, string text, int size, Color color, TextAnchor align = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Normal)
        {
            var rt = Rect(name, parent);
            var t = rt.gameObject.AddComponent<TableText>();
            t.font = Font;
            t.text = text;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.fontStyle = style;
            t.raycastTarget = false;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            return t;
        }

        /// <summary>
        /// Bouton = carte posée sur la table, légèrement de travers (inclinaison stable tirée du nom). Accent rouge (ex-or,
        /// action principale) : carte rouge, lettrage crème ; sinon carte crème, lettrage encre, filet de la couleur
        /// d'accent. Libellé en police de titre.
        /// </summary>
        public static Button Button(string name, Transform parent, string text, Action onClick, Color? accent = null, int fontSize = 40)
        {
            var color = accent ?? Cyan;
            bool primary = TablePalette.RoleOf(TableKit.ToRgb(color), false) == TableRole.Red;
            var img = Panel(name, parent, primary ? Gold : GlassStrong, true, primary ? Cream : color);
            img.rectTransform.localEulerAngles = new Vector3(0f, 0f, TableKit.TiltOf(name + text, 1.6f));
            var btn = img.gameObject.AddComponent<Button>();
            var colors = btn.colors;
            colors.normalColor = Color.white;
            colors.highlightedColor = new Color(0.96f, 0.96f, 0.92f);
            colors.pressedColor = new Color(0.86f, 0.86f, 0.80f);
            colors.disabledColor = new Color(1f, 1f, 1f, 0.45f);
            colors.fadeDuration = 0.08f;
            btn.colors = colors;
            btn.targetGraphic = img;
            var label = Label("Label", img.transform, text, fontSize, primary ? Cream : Text, TextAnchor.MiddleCenter);
            // Police de titre pour les boutons ; les petits libellés (onglets, corps ≤ 26) restent en police de texte
            // grasse : la police de titre, très large, les couperait en deux lignes.
            if (!HasSuitSymbol(text) && fontSize > 26) Display(label);
            else label.fontStyle = FontStyle.Bold;
            Stretch(label.rectTransform, 16, 6, 16, 6);
            label.resizeTextForBestFit = true;
            label.resizeTextMinSize = 16;
            label.resizeTextMaxSize = fontSize;
            if (onClick != null) btn.onClick.AddListener(() => onClick());
            return btn;
        }

        /// <summary>
        /// Marque un bouton-carte comme choisi : face jaune capsule et lettrage encre ; sinon crème (ou rouge pour une
        /// action principale) avec son lettrage d'origine.
        /// </summary>
        public static void MarkCard(Button b, bool selected)
        {
            var img = b.GetComponent<Image>();
            var label = b.GetComponentInChildren<Text>();
            img.color = selected ? Yellow : GlassStrong;
            if (label != null) label.color = selected ? Text : TextDim;
        }

        /// <summary>Petite carte dessinée avec la vraie face de l'atlas des cartes.</summary>
        public static RawImage MiniCard(string name, Transform parent, Card card)
        {
            var rt = Rect(name, parent);
            var img = rt.gameObject.AddComponent<RawImage>();
            img.texture = CardAtlas.Atlas;
            img.uvRect = CardAtlas.FaceUv(card);
            img.raycastTarget = false;
            return img;
        }

        public static void SetMiniCard(RawImage img, Card card)
        {
            img.texture = CardAtlas.Atlas;
            img.uvRect = CardAtlas.FaceUv(card);
        }

        /// <summary>
        /// Réglage oui / non : un libellé fixe et un interrupteur de comptoir (une capsule dans une rainure) qui dit l'état.
        /// Tout le bandeau se touche ; l'état s'affiche avec <see cref="SetSwitch"/>.
        /// </summary>
        public static Button Switch(string name, Transform parent, string text, Action onClick, int fontSize = 32)
        {
            var b = Button(name, parent, text, onClick, Cyan, fontSize);
            var label = b.GetComponentInChildren<Text>();
            label.alignment = TextAnchor.MiddleLeft;
            // Libellé d'interrupteur en police de texte : la police de titre, plus large, ne tient pas à côté de la rainure.
            label.font = Font;
            label.fontStyle = FontStyle.Bold;
            Stretch(label.rectTransform, 24, 4, 128, 4);
            var track = Panel("Track", b.transform, TableKit.CreamShade, false);
            track.raycastTarget = false;
            Anchor(track.rectTransform, new Vector2(1f, 0.5f), new Vector2(1f, 0.5f), new Vector2(-20, 0), new Vector2(92, 46));
            var knob = new GameObject("Knob", typeof(RectTransform)).AddComponent<Image>();
            knob.transform.SetParent(track.transform, false);
            knob.sprite = TableKit.Cap;
            knob.raycastTarget = false;
            Anchor(knob.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(46, 46));
            var rim = new GameObject("Rim", typeof(RectTransform)).AddComponent<Image>();
            rim.transform.SetParent(knob.transform, false);
            rim.sprite = TableKit.CapRim;
            rim.raycastTarget = false;
            Stretch(rim.rectTransform);
            var sw = b.gameObject.AddComponent<BrassSwitch>();
            sw.Track = track;
            sw.Knob = knob;
            sw.Set(false, true);
            return b;
        }

        public static void SetSwitch(Button b, bool on)
        {
            if (b != null && b.TryGetComponent<BrassSwitch>(out var sw)) sw.Set(on, false);
        }

        /// <summary>Remplace le texte d'un bouton par un pictogramme (barres du menu, triangles de vitesse).</summary>
        public static RectTransform Pictogram(Button b)
        {
            var label = b.GetComponentInChildren<Text>();
            if (label != null) label.enabled = false;
            var holder = Rect("Pictogram", b.transform);
            Stretch(holder);
            return holder;
        }

        public static Image PictoPart(RectTransform holder, Sprite sprite, Vector2 pos, Vector2 size, Color color)
        {
            var img = new GameObject("Part", typeof(RectTransform)).AddComponent<Image>();
            img.transform.SetParent(holder, false);
            img.sprite = sprite;
            img.type = sprite == Rounded ? Image.Type.Sliced : Image.Type.Simple;
            img.color = color;
            img.raycastTarget = false;
            Anchor(img.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), pos, size);
            return img;
        }

        public static void SetButtonText(Button b, string text)
        {
            var t = b.GetComponentInChildren<Text>();
            if (t != null) t.text = text;
        }

        public static VerticalLayoutGroup VStack(RectTransform rt, float spacing, int padding = 0)
        {
            var v = rt.gameObject.AddComponent<VerticalLayoutGroup>();
            v.spacing = spacing;
            v.padding = new RectOffset(padding, padding, padding, padding);
            v.childAlignment = TextAnchor.MiddleCenter;
            v.childControlWidth = true;
            v.childControlHeight = true;
            v.childForceExpandWidth = true;
            v.childForceExpandHeight = false;
            return v;
        }

        public static HorizontalLayoutGroup HStack(RectTransform rt, float spacing, int padding = 0)
        {
            var h = rt.gameObject.AddComponent<HorizontalLayoutGroup>();
            h.spacing = spacing;
            h.padding = new RectOffset(padding, padding, padding, padding);
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlWidth = true;
            h.childControlHeight = true;
            h.childForceExpandWidth = true;
            h.childForceExpandHeight = true;
            return h;
        }

        public static LayoutElement Size(Component c, float preferredHeight = -1, float preferredWidth = -1, float flexibleWidth = -1)
        {
            // Pas de « ?? » sur un objet Unity : GetComponent peut renvoyer un faux null dans l'éditeur.
            if (!c.TryGetComponent<LayoutElement>(out var le)) le = c.gameObject.AddComponent<LayoutElement>();
            if (preferredHeight >= 0) { le.preferredHeight = preferredHeight; le.minHeight = preferredHeight; }
            if (preferredWidth >= 0) le.preferredWidth = preferredWidth;
            if (flexibleWidth >= 0) le.flexibleWidth = flexibleWidth;
            return le;
        }
    }
}
