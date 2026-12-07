using System;
using UnityEngine;
using UnityEngine.UI;

namespace Check.Game.UI.Theme
{
    /// <summary>
    /// Matières de l'interface « toile cirée et capsules », générées une fois par code (aucune image importée) :
    /// face de carte à jouer (crème, coins arrondis, double filet), toile cirée à carreaux, capsule de bière à 21 dents,
    /// ombre portée douce. Plus les fabriques uGUI qui les posent : carte, capsule-compteur, toile.
    /// </summary>
    public static class TableKit
    {
        public static Color Of(TableRgb c, float a = 1f) => new Color(c.R, c.G, c.B, a);

        public static readonly Color Green = Of(TablePalette.Green);
        public static readonly Color Red = Of(TablePalette.Red);
        public static readonly Color Yellow = Of(TablePalette.Yellow);
        public static readonly Color Cream = Of(TablePalette.Cream);
        public static readonly Color Ink = Of(TablePalette.Ink);
        public static readonly Color InkSoft = Of(TablePalette.InkSoft);
        public static readonly Color GreenDeep = Of(TablePalette.GreenDeep);
        public static readonly Color CreamShade = Of(TablePalette.CreamShade);

        public static TableRgb ToRgb(Color c) => new TableRgb(c.r, c.g, c.b);

        /// <summary>Couleur de la palette qui joue le même rôle qu'une couleur héritée (alpha conservé).</summary>
        public static Color Remap(Color c, bool isText)
        {
            var role = TablePalette.RoleOf(ToRgb(c), isText);
            var rgb = isText && role == TableRole.Yellow ? TablePalette.Ink : TablePalette.Fill(role);
            return Of(rgb, c.a);
        }

        public static Color TextOn(Color fill) => Of(TablePalette.TextOn(ToRgb(fill)));

        static Sprite face, frame, cap, capRim, oilcloth;

        /// <summary>Face de carte : rectangle crème à coins arrondis (9 tranches), teinté par Image.color.</summary>
        public static Sprite Face => face != null ? face : (face = MakeRounded(96, 18, 0f));
        /// <summary>Double filet intérieur d'une carte à jouer (9 tranches), teinté par Image.color.</summary>
        public static Sprite Frame => frame != null ? frame : (frame = MakeFrame(96, 18));
        /// <summary>Capsule de bière vue de dessus (blanche, teintée) : couronne à 21 dents, cuvette, reflet.</summary>
        public static Sprite Cap => cap != null ? cap : (cap = MakeCap(128, false));
        /// <summary>Relief de la capsule (anneaux, dents ombrées) en gris, à superposer à la teinte.</summary>
        public static Sprite CapRim => capRim != null ? capRim : (capRim = MakeCap(128, true));
        /// <summary>Toile cirée à carreaux vichy vert et crème, motif répétable (Image.Type.Tiled).</summary>
        public static Sprite Oilcloth => oilcloth != null ? oilcloth : (oilcloth = MakeOilcloth(64));

        static Texture2D NewTexture(int w, int h, string name, TextureWrapMode wrap = TextureWrapMode.Clamp) =>
            new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                name = name, wrapMode = wrap, filterMode = FilterMode.Bilinear, hideFlags = HideFlags.DontSave,
            };

        static float RoundedDistance(float x, float y, int size, float radius)
        {
            float dx = Mathf.Max(radius - x, x - (size - radius), 0f);
            float dy = Mathf.Max(radius - y, y - (size - radius), 0f);
            return Mathf.Sqrt(dx * dx + dy * dy) - radius;
        }

        static Sprite MakeRounded(int size, int radius, float blur)
        {
            var tex = NewTexture(size, size, "TableRounded");
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float d = RoundedDistance(x + 0.5f, y + 0.5f, size, radius);
                    float a = blur > 0f ? Mathf.Clamp01(0.5f - d / blur) : Mathf.Clamp01(0.5f - d);
                    if (blur > 0f) a *= a;
                    px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
                new Vector4(radius + 4, radius + 4, radius + 4, radius + 4));
        }

        static Sprite MakeFrame(int size, int radius)
        {
            var tex = NewTexture(size, size, "TableFrame");
            var px = new Color32[size * size];
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    // Deux filets : un épais à 7 px du bord, un fin à 12 px, comme le cadre d'une carte à jouer.
                    float d = -RoundedDistance(x + 0.5f, y + 0.5f, size, radius);
                    float a = Mathf.Max(Line(d, 7.5f, 1.6f), Line(d, 12f, 0.7f));
                    px[y * size + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect,
                new Vector4(radius + 4, radius + 4, radius + 4, radius + 4));
        }

        static float Line(float d, float at, float half) => Mathf.Clamp01(half + 0.5f - Mathf.Abs(d - at));

        static Sprite MakeCap(int size, bool rim)
        {
            var tex = NewTexture(size, size, rim ? "TableCapRim" : "TableCap");
            var px = new Color32[size * size];
            float c = size * 0.5f, outer = size * 0.47f, inner = size * 0.36f;
            const int teeth = 21;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    float dx = x + 0.5f - c, dy = y + 0.5f - c, r = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    // Couronne festonnée : le rayon du bord ondule avec les 21 dents.
                    float wave = 0.5f + 0.5f * Mathf.Cos(ang * teeth);
                    float edge = outer - wave * size * 0.035f;
                    float a = Mathf.Clamp01(edge - r + 0.5f);
                    if (a <= 0f) { px[y * size + x] = new Color32(255, 255, 255, 0); continue; }
                    if (!rim) { px[y * size + x] = new Color32(255, 255, 255, (byte)(a * 255)); continue; }
                    // Relief : dents plus sombres dans leurs creux, anneau de la cuvette, reflet en haut à gauche.
                    float shade = 0f;
                    if (r > inner) shade = 0.18f + 0.22f * (1f - wave);
                    shade = Mathf.Max(shade, Mathf.Clamp01(1.2f - Mathf.Abs(r - inner) * 0.6f) * 0.35f);
                    float light = Mathf.Clamp01(1f - Mathf.Sqrt((dx + size * 0.16f) * (dx + size * 0.16f) + (dy - size * 0.16f) * (dy - size * 0.16f)) / (size * 0.22f));
                    float v = light * 0.55f;
                    // Gris foncé pour l'ombre, blanc pour le reflet : alpha = intensité.
                    if (v > shade) px[y * size + x] = new Color32(255, 255, 255, (byte)(a * v * 255));
                    else px[y * size + x] = new Color32(0, 0, 0, (byte)(a * shade * 255));
                }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        }

        static Sprite MakeOilcloth(int size)
        {
            var tex = NewTexture(size, size, "TableOilcloth", TextureWrapMode.Repeat);
            var px = new Color32[size * size];
            var cream = (Color32)Cream;
            var green = (Color32)Green;
            var mid = (Color32)Color.Lerp(Cream, Green, 0.5f);
            int half = size / 2;
            for (int y = 0; y < size; y++)
                for (int x = 0; x < size; x++)
                {
                    // Vichy : bandes vertes horizontales et verticales ; leur croisement est plein, le reste crème.
                    bool bx = x < half, by = y < half;
                    px[y * size + x] = bx && by ? green : bx || by ? mid : cream;
                }
            tex.SetPixels32(px);
            tex.Apply(false, true);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        /// <summary>Inclinaison stable d'une carte posée, tirée de son nom (−max..+max degrés) : pas de hasard d'une image à l'autre.</summary>
        public static float TiltOf(string name, float max)
        {
            unchecked
            {
                int h = 17;
                foreach (char ch in name) h = h * 31 + ch;
                return ((h & 0xFF) / 255f * 2f - 1f) * max;
            }
        }

        /// <summary>
        /// Ombre portée d'une carte posée : effet <see cref="UnityEngine.UI.Shadow"/> sur l'image elle-même (copie décalée
        /// dessinée dessous, dans le même maillage). Un enfant serait dessiné par-dessus la face et la griserait.
        /// </summary>
        public static UnityEngine.UI.Shadow AddShadow(RectTransform rt, float offset = 7f, float alpha = 0.32f)
        {
            var shadow = rt.gameObject.AddComponent<UnityEngine.UI.Shadow>();
            shadow.effectColor = new Color(0f, 0.05f, 0.02f, alpha);
            shadow.effectDistance = new Vector2(offset * 0.4f, -offset);
            shadow.useGraphicAlpha = true;
            return shadow;
        }

        /// <summary>
        /// Capsule de bière avec un nombre ou un signe dessus (compteurs, jetons) : teinte, relief, texte. La capsule est
        /// un enfant « Cap » de <paramref name="parent"/> ; le texte est renvoyé.
        /// </summary>
        public static Text CapCounter(Transform parent, Color tint, string text, Font font, int fontSize, out Image capImage)
        {
            var go = new GameObject("Cap", typeof(RectTransform));
            go.layer = 5;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            capImage = go.AddComponent<Image>();
            capImage.sprite = Cap;
            capImage.color = tint;
            capImage.raycastTarget = false;
            var rimGo = new GameObject("Rim", typeof(RectTransform));
            rimGo.layer = 5;
            var rim = (RectTransform)rimGo.transform;
            rim.SetParent(rt, false);
            rim.anchorMin = Vector2.zero;
            rim.anchorMax = Vector2.one;
            rim.offsetMin = rim.offsetMax = Vector2.zero;
            var rimImg = rimGo.AddComponent<Image>();
            rimImg.sprite = CapRim;
            rimImg.raycastTarget = false;
            var labelGo = new GameObject("Value", typeof(RectTransform));
            labelGo.layer = 5;
            var lt = (RectTransform)labelGo.transform;
            lt.SetParent(rt, false);
            lt.anchorMin = new Vector2(0.14f, 0.14f);
            lt.anchorMax = new Vector2(0.86f, 0.86f);
            lt.offsetMin = lt.offsetMax = Vector2.zero;
            var t = labelGo.AddComponent<Text>();
            t.font = font;
            t.text = text;
            t.fontSize = fontSize;
            t.alignment = TextAnchor.MiddleCenter;
            t.color = TextOn(tint);
            t.raycastTarget = false;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 10;
            t.resizeTextMaxSize = fontSize;
            return t;
        }
    }

    /// <summary>
    /// Texte uGUI dont les balises de couleur héritées sont ramenées à la palette (<see cref="TableRichText"/>) à chaque
    /// affectation : les textes du Core et du journal restent lisibles sur la crème sans être réécrits.
    /// </summary>
    public sealed class TableText : Text
    {
        public override string text
        {
            get => base.text;
            set => base.text = TableRichText.Recolor(value);
        }
    }

    /// <summary>
    /// Mouvement signature : la capsule pichenettée (<see cref="TableMotion"/>). Ne touche que l'échelle et la rotation
    /// d'un RectTransform : aucune reconstruction de maillage d'interface.
    /// </summary>
    public sealed class CapFlick : MonoBehaviour
    {
        /// <summary>Décalage de phase (secondes), pour que deux capsules ne tournent pas ensemble.</summary>
        public float Offset;
        RectTransform rt;

        void Awake() => rt = (RectTransform)transform;

        float lastWidth = 1f, lastWobble;

        void Update()
        {
            float t = Time.unscaledTime + Offset;
            float w = TableMotion.Width(t), wob = TableMotion.Wobble(t);
            // Immobile la plupart du temps : rien n'est touché, le canevas n'est pas remis en lot.
            if (w == lastWidth && wob == lastWobble) return;
            lastWidth = w;
            lastWobble = wob;
            rt.localScale = new Vector3(w, 1f, 1f);
            rt.localEulerAngles = new Vector3(0f, 0f, wob);
        }
    }
}
