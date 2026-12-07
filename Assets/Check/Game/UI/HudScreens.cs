using System;
using System.Collections;
using System.Linq;
using Check.Core;
using Check.Game.App;
using Check.Game.Audio;
using Check.Game.Match;
using Check.Game.UI.Theme;
using UnityEngine;
using UnityEngine.UI;

namespace Check.Game.UI
{
    /// <summary>Écrans plein cadre du HUD : accueil, nouvelle partie, règles, pause, Valet, fin de tour, fin de partie.</summary>
    public sealed partial class Hud
    {
        GameObject homeOverlay, setupOverlay, rulesOverlay, pauseOverlay, suitOverlay, roundOverlay, matchOverlay;
        bool rulesFromPause;
        Action<Suit?> suitCallback;
        GameSettings pending;

        Button resumeSavedButton, soundButton, hapticsButton, pauseSoundButton;
        Button[] pauseSpeedButtons, jackButtons;
        Button[] playerButtons, levelButtons, speedButtons, ambienceButtons;
        Text setupSummary, homePitch, pauseSavedLabel;
        RectTransform homeCard;
        Button[] ruleButtons;
        Text roundTitle, roundBody;
        Medallion roundLoserFace;
        readonly Text[] suitCounts = new Text[4];
        GameObject roundNextRow, roundOutRow;
        Text matchTitle, matchBody;
        Coroutine autoNext;

        // Accès pour la recette automatique (mêmes boutons que le toucher).
        public Button HomePlayButton { get; private set; }
        public Button ResumeSavedButton => resumeSavedButton;
        public Button SetupStartButton { get; private set; }
        public Button[] SetupPlayerButtons => playerButtons;
        public Button[] SuitButtons { get; private set; }
        public Button NextRoundButton { get; private set; }
        public Button WatchButton { get; private set; }
        public Button RoundReplayButton { get; private set; }
        public Button MatchReplayButton { get; private set; }
        public Button MatchMenuButton { get; private set; }
        public bool SuitPickerOpen => suitOverlay.activeSelf;
        public bool RoundScreenOpen => roundOverlay.activeSelf;
        public bool MatchScreenOpen => matchOverlay.activeSelf;
        public bool HomeOpen => homeOverlay.activeSelf;
        public bool IsBlockingRulesOpen => rulesOverlay.activeSelf;

        public bool IsBlockingOverlayOpen =>
            homeOverlay.activeSelf || setupOverlay.activeSelf || rulesOverlay.activeSelf || pauseOverlay.activeSelf ||
            suitOverlay.activeSelf || roundOverlay.activeSelf || matchOverlay.activeSelf || statsOverlay.activeSelf ||
            historyOverlay.activeSelf;

        void BuildScreens()
        {
            pending = GameSettings.Load();
            Haptics.Enabled = pending.Haptics;
            BuildHome();
            BuildSetup();
            BuildRules();
            BuildPause();
            BuildSuitPicker();
            BuildRoundEnd();
            BuildMatchEnd();
            BuildStats();
            BuildHistory();
        }

        GameObject Overlay(string name, out RectTransform card, float width, float height, Color accent, float dim = 0.62f)
        {
            var rt = UIKit.Rect(name, transform);
            UIKit.Stretch(rt);
            var shade = rt.gameObject.AddComponent<Image>();
            shade.color = TableKit.Of(TablePalette.GreenDeep, dim);
            rt.gameObject.AddComponent<CanvasGroup>();
            // La fenêtre est une grande carte crème posée sur la table, son cadre de la couleur d'accent.
            var panel = UIKit.Panel("Card", rt, UIKit.GlassStrong, true, accent);
            UIKit.Anchor(panel.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(width, height));
            card = panel.rectTransform;
            rt.gameObject.SetActive(false);
            return rt.gameObject;
        }

        void Show(GameObject overlay, bool visible)
        {
            if (overlay.activeSelf == visible) return;
            overlay.SetActive(visible);
            if (visible)
            {
                overlay.transform.SetAsLastSibling();
                StartCoroutine(FadeIn(overlay));
            }
        }

        static IEnumerator FadeIn(GameObject overlay)
        {
            var group = overlay.GetComponent<CanvasGroup>();
            var card = overlay.transform.Find("Card");
            for (float t = 0; t < 1f; t += Time.unscaledDeltaTime / 0.18f)
            {
                if (overlay == null) yield break;
                float e = 1f - (1f - t) * (1f - t);
                group.alpha = e;
                if (card != null) card.localScale = Vector3.one * Mathf.Lerp(0.94f, 1f, e);
                yield return null;
            }
            group.alpha = 1f;
            if (card != null) card.localScale = Vector3.one;
        }

        static Text Title(RectTransform parent, string text, int size, Color color, float height)
        {
            var t = UIKit.Display(UIKit.Label("Title", parent, text, size, color, TextAnchor.MiddleCenter, FontStyle.Bold));
            UIKit.Size(t, height);
            return t;
        }

        static RectTransform Row(RectTransform parent, float height, float spacing = 16f)
        {
            var row = UIKit.Rect("Row", parent);
            UIKit.HStack(row, spacing);
            UIKit.Size(row.gameObject.AddComponent<LayoutElement>(), height);
            return row;
        }

        /// <summary>Choix d'un sélecteur : la carte retenue passe au jaune capsule.</summary>
        static void Mark(Button b, bool selected, Color accent) => UIKit.MarkCard(b, selected);

        // ---------------------------------------------------------------- Accueil

        void BuildHome()
        {
            homeOverlay = Overlay("Home", out var card, 820, 960, UIKit.Gold, 0.45f);
            // L'accueil est posé sur la toile cirée du café : pas de fenêtre, des cartes jetées sur la table.
            var cloth = homeOverlay.GetComponent<Image>();
            cloth.sprite = TableKit.Oilcloth;
            cloth.type = Image.Type.Tiled;
            cloth.pixelsPerUnitMultiplier = 1.4f;
            cloth.color = Color.white;
            var window = card.GetComponent<Image>();
            window.color = Color.clear;
            foreach (Transform child in card) Destroy(child.gameObject);
            homeCard = card;
            UIKit.VStack(card, 20, 48);

            // Carte de titre : grande carte crème de travers, « CHECK » en rouge, deux capsules posées dessus.
            var titleCard = UIKit.Panel("TitleCard", card, UIKit.GlassStrong, true, UIKit.Gold);
            UIKit.Size(titleCard, 300);
            titleCard.GetComponent<LayoutElement>().flexibleHeight = 0;
            titleCard.rectTransform.localEulerAngles = new Vector3(0, 0, -2.2f);
            var titleStack = UIKit.Rect("Stack", titleCard.transform);
            UIKit.Stretch(titleStack, 24, 14, 24, 10);
            UIKit.VStack(titleStack, 2);
            var title = Title(titleStack, "CHECK", 132, UIKit.Gold, 170);
            title.horizontalOverflow = HorizontalWrapMode.Overflow;
            var shadow = title.gameObject.AddComponent<Shadow>();
            shadow.effectColor = UIKit.Yellow;
            shadow.effectDistance = new Vector2(5, -5);
            UIKit.Size(UIKit.Display(UIKit.Label("Subtitle", titleStack, TableVocabulary.Tagline, 32, UIKit.Cyan, TextAnchor.MiddleCenter)), 46);
            homePitch = UIKit.Label("Pitch", titleStack, HomePitch, 26, UIKit.TextDim);
            UIKit.Size(homePitch, 44);
            HomeCap(titleCard.transform, UIKit.Gold, "C", new Vector2(54, -52), 0f);
            HomeCap(titleCard.transform, UIKit.Yellow, "K", new Vector2(-54, -52), 2.7f, right: true);
            // Une seule ligne, quitte à réduire le corps : à 26, « » ! » partait seul à la ligne et sortait de son bloc.
            homePitch.resizeTextForBestFit = true;
            homePitch.resizeTextMinSize = 18;
            homePitch.resizeTextMaxSize = 26;
            homePitch.verticalOverflow = VerticalWrapMode.Truncate;   // sans quoi le corps n'est jamais réduit

            HomePlayButton = UIKit.Button("Play", card, TableVocabulary.DealVerb, () => { sfx.Play(Sfx.Click); PlayFromHome(); }, UIKit.Gold, 56);
            UIKit.Size(HomePlayButton, 124);
            resumeSavedButton = UIKit.Button("Resume", card, TableVocabulary.ResumeDeal, () =>
            {
                sfx.Play(Sfx.Click);
                if (game.Resume()) Show(homeOverlay, false);
                else
                {
                    resumeSavedButton.gameObject.SetActive(false);
                    Flash(game.LastResumeFailure != null
                        ? "Ta partie en cours n'a pas pu être reprise après la mise à jour"
                        : "Aucune partie à reprendre");
                }
            }, UIKit.Cyan, 40);
            UIKit.Size(resumeSavedButton, 104);
            var info = Row(card, 100);
            FixedHeight(info);
            // Largeurs selon la longueur du libellé : à parts égales, « Donne du jour » touchait presque ses bords.
            UIKit.Size(UIKit.Button("Rules", info, TableVocabulary.Rules, () => { sfx.Play(Sfx.Click); ShowRules(false); }, UIKit.Cyan, 30), -1, 180);
            UIKit.Size(UIKit.Button("Stats", info, TableVocabulary.Notebook, () => { sfx.Play(Sfx.Click); ShowStats(); }, UIKit.Cyan, 30), -1, 232);
            UIKit.Size(UIKit.Button("Daily", info, TableVocabulary.DailyDeal, () => { sfx.Play(Sfx.Click); StartDaily(); }, UIKit.Gold, 30), -1, 280);

            // Trois boutons de largeurs inégales : un interrupteur réserve 152 à sa manette, « Vibrations » a besoin
            // du reste pour tenir en corps 28 (à parts égales, le libellé tombait au corps minimal, illisible).
            var row = Row(card, 96);
            FixedHeight(row);
            soundButton = UIKit.Switch("Sound", row, "Son", () =>
            {
                sfx.Muted = !sfx.Muted;
                sfx.Play(Sfx.Click);
                RefreshToggles();
            }, 28);
            UIKit.Size(soundButton, -1, 210);
            hapticsButton = UIKit.Switch("Haptics", row, "Vibrations", () =>
            {
                pending.Haptics = !pending.Haptics;
                Haptics.Enabled = pending.Haptics;
                pending.Save();
                sfx.Play(Sfx.Click);
                Haptics.Light();
                RefreshToggles();
            }, 28);
            UIKit.Size(hapticsButton, -1, 320);

            // « Quitter » rejoint la rangée Son / Vibrations : avec « Reprendre la partie » affiché, une ligne de plus
            // faisait déborder la carte (huit blocs empilés pour 960 de haut).
            if (Application.platform != RuntimePlatform.IPhonePlayer)
                UIKit.Size(UIKit.Button("Quit", row, TableVocabulary.Quit, () => { game.Persist(); Application.Quit(); }, UIKit.Magenta, 30), -1, 162);
        }

        /// <summary>
        /// Capsule de bière posée dans un coin de la carte de titre (mouvement signature : une pichenette la fait tourner
        /// sur sa tranche de temps en temps). Hors mise en page.
        /// </summary>
        static void HomeCap(Transform parent, Color tint, string letter, Vector2 pos, float offset, bool right = false)
        {
            var holder = UIKit.Rect("CapHolder", parent);
            holder.gameObject.AddComponent<LayoutElement>().ignoreLayout = true;
            UIKit.Anchor(holder, new Vector2(right ? 1f : 0f, 1f), new Vector2(0.5f, 0.5f), pos, new Vector2(76, 76));
            var text = TableKit.CapCounter(holder, tint, letter, UIKit.DisplayFont, 34, out var cap);
            UIKit.Stretch(cap.rectTransform);
            text.color = TableKit.TextOn(tint);
            cap.gameObject.AddComponent<CapFlick>().Offset = offset;
        }

        /// <summary>
        /// Une rangée qui garde sa hauteur : sans cela, elle absorbe la place libre de la carte (sans « Reprendre la
        /// partie », les boutons de l'accueil gonflaient à 170 de haut).
        /// </summary>
        static void FixedHeight(RectTransform row) => row.GetComponent<LayoutElement>().flexibleHeight = 0;

        /// <summary>
        /// Contrôle de mise en page de l'accueil, pour la recette : tout le contenu tient dans la carte, et chaque
        /// libellé de bouton tient sur une ligne sans réduction de corps. Renvoie le premier défaut, ou null.
        /// </summary>
        public string HomeLayoutProblem()
        {
            Canvas.ForceUpdateCanvases();
            var corners = new Vector3[4];
            homeCard.GetWorldCorners(corners);
            float left = corners[0].x - 0.5f, bottom = corners[0].y - 0.5f, right = corners[2].x + 0.5f, top = corners[2].y + 0.5f;
            foreach (var g in homeCard.GetComponentsInChildren<Graphic>(false))
            {
                if (g.transform == homeCard) continue;
                g.rectTransform.GetWorldCorners(corners);
                if (corners[0].x < left || corners[0].y < bottom || corners[2].x > right || corners[2].y > top)
                    return $"« {g.transform.parent.name}/{g.name} » sort de la carte";
                if (g is Text t && t.resizeTextForBestFit)
                {
                    var gen = t.cachedTextGenerator;
                    if (gen.lineCount > 1) return $"« {t.text} » sur {gen.lineCount} lignes";
                    bool label = t.GetComponentInParent<Button>() != null;
                    if (label && gen.fontSizeUsedForBestFit / t.pixelsPerUnit < t.resizeTextMaxSize - 1.5f)
                        return $"« {t.text} » réduit au corps {gen.fontSizeUsedForBestFit / t.pixelsPerUnit:0}";
                }
            }
            return null;
        }

        void RefreshToggles()
        {
            UIKit.SetSwitch(soundButton, !sfx.Muted);
            UIKit.SetSwitch(hapticsButton, pending.Haptics);
            UIKit.SetSwitch(pauseSoundButton, !sfx.Muted);
            for (int i = 0; i < pauseSpeedButtons.Length; i++) Mark(pauseSpeedButtons[i], (int)game.Settings.Speed == i, UIKit.Cyan);
            for (int i = 0; i < ambienceButtons.Length; i++) Mark(ambienceButtons[i], sfx.AmbienceLevel == i, UIKit.Cyan);
        }

        const string HomePitch = "Débarrasse-toi de tes cartes… et n'oublie pas de dire « Check » !";

        /// <summary>
        /// Le gros bouton de l'accueil. Toute première partie : on joue tout de suite, en duel contre l'adversaire
        /// le plus facile, sans écran de réglages ni prénom à saisir. Ensuite : l'écran « Nouvelle partie ».
        /// </summary>
        void PlayFromHome()
        {
            if (AutoTest.Requested(out _) || !FirstGamePlan.Applies(game.Stats, SavedGame.Exists)) { ShowSetup(); return; }
            var first = GameSettings.Load();
            first.PlayerCount = FirstGamePlan.Players;
            first.Level = (OpponentLevel)FirstGamePlan.Level;
            first.Speed = AiSpeed.Normal;
            HideAll();
            Time.timeScale = 1f;
            game.NewGame(first);
        }

        /// <summary>La donne du jour : la même pour tout le monde (quatre joueurs, niveau moyen, règles par défaut), une fois par jour.</summary>
        void StartDaily()
        {
            int today = DailyDeal.DayOf(DateTime.Now);
            if (game.Daily.DoneToday(today)) { Flash("Donne du jour déjà jouée : reviens demain"); return; }
            if (SavedGame.Exists) { Flash("Termine d'abord ta partie en cours"); return; }
            var s = GameSettings.Load();
            s.PlayerCount = DailyDeal.Players;
            s.Level = (OpponentLevel)DailyDeal.Level;
            s.ForgotCheckPenalty = true;
            s.JackIsWild = true;
            s.JokerCountersSeven = true;
            HideAll();
            Time.timeScale = 1f;
            game.NewGame(s, DailyDeal.Seed(today), today);
        }

        public void ShowHome()
        {
            HideAll();
            resumeSavedButton.gameObject.SetActive(SavedGame.Exists);
            // Le rendez-vous quotidien s'annonce dès l'accueil : numéro de la donne, série, prochain palier.
            int today = DailyDeal.DayOf(DateTime.Now);
            bool known = game.Daily.Played > 0;
            homePitch.text = !known ? HomePitch
                : game.Daily.DoneToday(today) ? $"Donne du jour n° {DailyDeal.Number(today)} jouée · {game.Daily.Describe(today)}"
                : $"Donne du jour n° {DailyDeal.Number(today)} · {game.Daily.Describe(today)}";
            RefreshToggles();
            Show(homeOverlay, true);
        }

        void HideAll()
        {
            foreach (var o in new[] { homeOverlay, setupOverlay, rulesOverlay, pauseOverlay, suitOverlay, roundOverlay, matchOverlay, statsOverlay, historyOverlay })
                o.SetActive(false);
            if (suitCallback != null) { var cb = suitCallback; suitCallback = null; cb(null); }
            if (autoNext != null) { StopCoroutine(autoNext); autoNext = null; }
        }

        void HideGameScreens()
        {
            HideAll();
        }

        // ---------------------------------------------------------------- Nouvelle partie

        void BuildSetup()
        {
            setupOverlay = Overlay("Setup", out var card, 1240, 1040, UIKit.Cyan, 0.5f);
            UIKit.VStack(card, 12, 40);
            Title(card, TableVocabulary.NewDeal, 60, UIKit.Gold, 76);

            // Le joueur à table : prénom et portrait peint (repris dans son badge, le journal et le classement).
            UIKit.Size(UIKit.Label("YouLabel", card, "Ton prénom et ton portrait", 32, UIKit.TextDim), 42);
            var you = Row(card, 96, 8);
            you.GetComponent<HorizontalLayoutGroup>().childForceExpandWidth = false;
            nameField = BuildNameField(you);
            UIKit.Size(nameField, 84, 320);
            portraitChoices = new Medallion[Visuals.PaintedScene.PortraitCount + 1];
            for (int i = 0; i < portraitChoices.Length; i++)
            {
                int index = i;
                var slot = UIKit.Rect("Portrait" + i, you);
                UIKit.Size(slot.gameObject.AddComponent<LayoutElement>(), 80, 74);
                var m = BuildMedallion(slot, 70, UIKit.Gold);
                UIKit.Anchor(m.Root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(70, 70));
                m.Disc.raycastTarget = true;
                var b = m.Disc.gameObject.AddComponent<Button>();
                b.targetGraphic = m.Disc;
                b.onClick.AddListener(() => { sfx.Play(Sfx.Click); pending.PlayerPortrait = index; RefreshSetup(); });
                if (index == 0)
                {
                    m.Face.enabled = false;
                    m.Initial.text = "★";
                    m.Disc.color = new Color(0.30f, 0.14f, 0.05f);
                }
                else if (Visuals.PaintedScene.TryGetPortraitImage(index, out var tex, out var uv))
                {
                    m.Face.texture = tex;
                    m.Face.uvRect = uv;
                    m.Initial.enabled = false;
                }
                else m.Initial.text = index.ToString();
                portraitChoices[i] = m;
            }

            UIKit.Size(UIKit.Label("PlayersLabel", card, "Nombre de joueurs (toi compris)", 32, UIKit.TextDim), 46);
            var players = Row(card, 100, 10);
            playerButtons = new Button[RuleSet.MaxPlayers - RuleSet.MinPlayers + 1];
            for (int n = RuleSet.MinPlayers; n <= RuleSet.MaxPlayers; n++)
            {
                int count = n;
                playerButtons[n - RuleSet.MinPlayers] = UIKit.Button("P" + n, players, n.ToString(), () =>
                {
                    sfx.Play(Sfx.Click);
                    pending.PlayerCount = count;
                    RefreshSetup();
                }, UIKit.Cyan, 44);
            }

            UIKit.Size(UIKit.Label("LevelLabel", card, "Niveau des adversaires", 32, UIKit.TextDim), 46);
            var levels = Row(card, 96);
            levelButtons = new Button[4];
            for (int i = 0; i < 4; i++)
            {
                var level = (OpponentLevel)i;
                levelButtons[i] = UIKit.Button("L" + i, levels, GameSettings.LevelName(level), () =>
                {
                    sfx.Play(Sfx.Click);
                    pending.Level = level;
                    RefreshSetup();
                }, UIKit.Magenta, 36);
            }

            UIKit.Size(UIKit.Label("SpeedLabel", card, "Rythme des adversaires", 32, UIKit.TextDim), 46);
            var speeds = Row(card, 90);
            speedButtons = new Button[2];
            speedButtons[0] = UIKit.Button("Normal", speeds, "Normal", () => { sfx.Play(Sfx.Click); pending.Speed = AiSpeed.Normal; RefreshSetup(); }, UIKit.Gold, 34);
            speedButtons[1] = UIKit.Button("Fast", speeds, "Rapide", () => { sfx.Play(Sfx.Click); pending.Speed = AiSpeed.Fast; RefreshSetup(); }, UIKit.Gold, 34);

            setupSummary = UIKit.Label("Summary", card, "", 28, UIKit.Cyan);
            UIKit.Size(setupSummary, 52);

            var actions = Row(card, 116);
            UIKit.Button("Back", actions, "Retour", () =>
            {
                sfx.Play(Sfx.Click);
                Show(setupOverlay, false);
                if (game.HasGame && !game.Match.IsOver) ShowPause(); else ShowHome();
            }, UIKit.TextDim, 36);
            UIKit.Button("Rules", actions, "Règles", () => { sfx.Play(Sfx.Click); ShowRules(false); }, UIKit.Cyan, 36);
            SetupStartButton = UIKit.Button("Start", actions, TableVocabulary.DealStart, StartFromSetup, UIKit.Gold, 50);
            UIKit.Size(SetupStartButton, -1, -1, 1.6f);
        }

        InputField nameField;
        Medallion[] portraitChoices;

        InputField BuildNameField(Transform parent)
        {
            var bg = UIKit.Panel("Name", parent, new Color(0.03f, 0.03f, 0.08f, 0.9f), true, UIKit.Gold);
            var field = bg.gameObject.AddComponent<InputField>();
            field.targetGraphic = bg;
            var text = UIKit.Label("Text", bg.transform, "", 34, UIKit.Text, TextAnchor.MiddleLeft, FontStyle.Bold);
            UIKit.Stretch(text.rectTransform, 22, 6, 18, 6);
            text.supportRichText = false;
            text.horizontalOverflow = HorizontalWrapMode.Overflow;
            var placeholder = UIKit.Label("Placeholder", bg.transform, PlayerIdentity.DefaultName, 34, UIKit.TextDim, TextAnchor.MiddleLeft, FontStyle.Italic);
            UIKit.Stretch(placeholder.rectTransform, 22, 6, 18, 6);
            field.textComponent = text;
            field.placeholder = placeholder;
            field.characterLimit = PlayerIdentity.MaxLength;
            field.lineType = InputField.LineType.SingleLine;
            field.onEndEdit.AddListener(value =>
            {
                string clean = PlayerIdentity.Sanitize(value);
                pending.PlayerName = clean == PlayerIdentity.DefaultName ? "" : clean;
                field.SetTextWithoutNotify(pending.PlayerName);
            });
            return field;
        }

        void StartFromSetup()
        {
            sfx.Play(Sfx.Click);
            string typed = PlayerIdentity.Sanitize(nameField.text);
            pending.PlayerName = typed == PlayerIdentity.DefaultName ? "" : typed;
            pending.Save();
            HideAll();
            Time.timeScale = 1f;
            game.NewGame(pending);
        }

        public void ShowSetup()
        {
            HideAll();
            pending = GameSettings.Load();
            RefreshSetup();
            Show(setupOverlay, true);
        }

        void RefreshSetup()
        {
            for (int i = 0; i < playerButtons.Length; i++) Mark(playerButtons[i], pending.PlayerCount == i + RuleSet.MinPlayers, UIKit.Cyan);
            for (int i = 0; i < levelButtons.Length; i++) Mark(levelButtons[i], (int)pending.Level == i, UIKit.Magenta);
            for (int i = 0; i < speedButtons.Length; i++) Mark(speedButtons[i], (int)pending.Speed == i, UIKit.Gold);
            nameField.SetTextWithoutNotify(pending.PlayerName ?? "");
            for (int i = 0; i < portraitChoices.Length; i++)
            {
                bool on = pending.PlayerPortrait == i;
                portraitChoices[i].Ring.color = on ? UIKit.Gold : UIKit.Indigo;
                portraitChoices[i].Root.localScale = Vector3.one * (on ? 1.12f : 0.92f);
            }
            int n = pending.PlayerCount;
            setupSummary.text = $"Toi + {n - 1} adversaire{(n > 2 ? "s" : "")} · {RuleSet.Default.CardsToDeal(n)} cartes chacun au premier tour";
        }

        // ---------------------------------------------------------------- Règles

        Text rulesText;
        RectTransform rulesCards;
        ScrollRect rulesScroll;
        Button[] rulesTabs;
        int rulesSheet;

        void BuildRules()
        {
            rulesOverlay = Overlay("Rules", out var card, 1380, 950, UIKit.Gold, 0.7f);
            var title = UIKit.Display(UIKit.Label("Title", card, "Règles du Check", 56, UIKit.Gold, TextAnchor.MiddleCenter, FontStyle.Bold));
            UIKit.Anchor(title.rectTransform, new Vector2(0.5f, 1f), new Vector2(0.5f, 1f), new Vector2(0, -24), new Vector2(900, 76));

            // Fiches à gauche : un onglet par fiche, puis la fiche (cartes réelles + texte), défilante si besoin.
            var tabs = UIKit.Rect("Tabs", card);
            tabs.anchorMin = new Vector2(0f, 1f);
            tabs.anchorMax = new Vector2(0.6f, 1f);
            tabs.pivot = new Vector2(0.5f, 1f);
            tabs.offsetMin = new Vector2(44, -184);
            tabs.offsetMax = new Vector2(-16, -110);
            UIKit.HStack(tabs, 8);
            rulesTabs = new Button[RulesSheets.All.Count];
            for (int i = 0; i < rulesTabs.Length; i++)
            {
                int index = i;
                rulesTabs[i] = UIKit.Button("Tab" + i, tabs, RulesSheets.All[i].Title, () => { sfx.Play(Sfx.Click); ShowRulesSheet(index); }, UIKit.Gold, 24);
            }

            var scrollRt = UIKit.Rect("Scroll", card);
            scrollRt.anchorMin = new Vector2(0f, 0f);
            scrollRt.anchorMax = new Vector2(0.6f, 1f);
            scrollRt.offsetMin = new Vector2(44, 130);
            scrollRt.offsetMax = new Vector2(-16, -196);
            var bg = scrollRt.gameObject.AddComponent<Image>();
            bg.sprite = UIKit.Rounded;
            bg.type = Image.Type.Sliced;
            bg.color = TableKit.CreamShade * new Color(1, 1, 1, 0.55f);
            scrollRt.gameObject.AddComponent<RectMask2D>();
            var scroll = scrollRt.gameObject.AddComponent<ScrollRect>();
            scroll.horizontal = false;
            scroll.movementType = ScrollRect.MovementType.Clamped;
            scroll.scrollSensitivity = 30f;
            var content = UIKit.Rect("Content", scrollRt);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            content.offsetMin = new Vector2(24, 0);
            content.offsetMax = new Vector2(-24, 0);
            rulesCards = UIKit.Rect("Cards", content);
            var cardsRow = UIKit.HStack(rulesCards, 14);
            cardsRow.childAlignment = TextAnchor.MiddleLeft;
            cardsRow.childForceExpandWidth = false;
            UIKit.Size(rulesCards.gameObject.AddComponent<LayoutElement>(), 170);
            foreach (var c in RulesSheets.All[2].Cards)
                UIKit.Size(UIKit.MiniCard("Card", rulesCards, c), 170, 122);
            var text = UIKit.Label("Text", content, "", 28, UIKit.Text, TextAnchor.UpperLeft);
            text.supportRichText = true;
            text.lineSpacing = 1.08f;
            UIKit.Stretch(text.rectTransform, 0, 0, 0, 20);
            rulesText = text;
            var fitter = content.gameObject.AddComponent<ContentSizeFitter>();
            fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
            var cv = content.gameObject.AddComponent<VerticalLayoutGroup>();
            cv.padding = new RectOffset(0, 0, 20, 24);
            cv.spacing = 18;
            cv.childControlHeight = true;
            cv.childControlWidth = true;
            cv.childForceExpandHeight = false;
            scroll.content = content;
            scroll.viewport = scrollRt;
            rulesScroll = scroll;

            // Réglages à droite.
            var side = UIKit.Rect("Settings", card);
            side.anchorMin = new Vector2(0.6f, 0f);
            side.anchorMax = new Vector2(1f, 1f);
            side.offsetMin = new Vector2(16, 130);
            side.offsetMax = new Vector2(-44, -110);
            var sv = UIKit.VStack(side, 14);
            sv.childAlignment = TextAnchor.UpperCenter;
            UIKit.Size(UIKit.Label("SettingsTitle", side, "Règles réglables", 34, UIKit.Cyan, TextAnchor.MiddleCenter, FontStyle.Bold), 50);
            ruleButtons = new Button[2];
            ruleButtons[0] = UIKit.Switch("ForgotCheck", side, "Check oublié : 2 cartes de pénalité", () => { pending.ForgotCheckPenalty = !pending.ForgotCheckPenalty; OnRuleChanged(); }, 28);
            UIKit.Size(ruleButtons[0], 104);
            UIKit.Size(UIKit.Label("JackLabel", side, "Le Valet se pose", 26, UIKit.TextDim, TextAnchor.MiddleCenter, FontStyle.Bold), 34);
            var jackRow = UIKit.Rect("JackRow", side);
            UIKit.HStack(jackRow, 10);
            UIKit.Size(jackRow.gameObject.AddComponent<LayoutElement>(), 86);
            jackButtons = new Button[2];
            jackButtons[0] = UIKit.Button("JackWild", jackRow, "sur tout", () => { pending.JackIsWild = true; OnRuleChanged(); }, UIKit.Magenta, 28);
            jackButtons[1] = UIKit.Button("JackStrict", jackRow, "couleur ou valeur", () => { pending.JackIsWild = false; OnRuleChanged(); }, UIKit.Magenta, 28);
            ruleButtons[1] = UIKit.Switch("JokerSeven", side, "Le joker contre le 7", () => { pending.JokerCountersSeven = !pending.JokerCountersSeven; OnRuleChanged(); }, 28);
            UIKit.Size(ruleButtons[1], 104);
            var note = UIKit.Label("Note", side, "Les changements s'appliquent à la prochaine partie.", 24, UIKit.TextDim);
            UIKit.Size(note, 70);
            UIKit.Size(UIKit.Button("Tips", side, "Revoir les astuces de la première partie", () =>
            {
                sfx.Play(Sfx.Click);
                ResetTips();
                Flash("Les astuces reviendront pendant la partie");
            }, UIKit.Cyan, 26), 84);

            var close = UIKit.Button("Close", card, "Fermer", () =>
            {
                sfx.Play(Sfx.Click);
                Show(rulesOverlay, false);
                if (rulesFromPause) ShowPause();
            }, UIKit.Gold, 40);
            UIKit.Anchor((RectTransform)close.transform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0, 26), new Vector2(380, 92));
        }

        void OnRuleChanged()
        {
            sfx.Play(Sfx.Click);
            pending.Save();
            RefreshRules();
        }

        void RefreshRules()
        {
            UIKit.SetSwitch(ruleButtons[0], pending.ForgotCheckPenalty);
            UIKit.SetSwitch(ruleButtons[1], pending.JokerCountersSeven);
            Mark(jackButtons[0], pending.JackIsWild, UIKit.Magenta);
            Mark(jackButtons[1], !pending.JackIsWild, UIKit.Magenta);
        }

        void ShowRulesSheet(int index)
        {
            rulesSheet = Mathf.Clamp(index, 0, RulesSheets.All.Count - 1);
            var sheet = RulesSheets.All[rulesSheet];
            rulesText.text = sheet.Body;
            int k = 0;
            foreach (Transform child in rulesCards)
            {
                var img = child.GetComponent<RawImage>();
                bool on = k < sheet.Cards.Count;
                child.gameObject.SetActive(on);
                if (on && img != null) UIKit.SetMiniCard(img, sheet.Cards[k]);
                k++;
            }
            rulesCards.gameObject.SetActive(sheet.Cards.Count > 0);
            for (int i = 0; i < rulesTabs.Length; i++) Mark(rulesTabs[i], i == rulesSheet, UIKit.Gold);
            rulesScroll.verticalNormalizedPosition = 1f;
        }

        public void ShowRules(bool fromPause)
        {
            rulesFromPause = fromPause;
            pending = GameSettings.Load();
            RefreshRules();
            ShowRulesSheet(rulesSheet);
            if (fromPause) Show(pauseOverlay, false);
            Show(rulesOverlay, true);
        }

        // ---------------------------------------------------------------- Pause

        void BuildPause()
        {
            pauseOverlay = Overlay("Pause", out var card, 760, 1010, UIKit.Cyan);
            UIKit.VStack(card, 14, 40);
            Title(card, "Pause", 70, UIKit.Gold, 96);
            UIKit.Size(UIKit.Button("Resume", card, "Reprendre", () => { sfx.Play(Sfx.Click); Show(pauseOverlay, false); }, UIKit.Gold, 46), 112);
            UIKit.Size(UIKit.Button("New", card, TableVocabulary.NewDeal, () => { sfx.Play(Sfx.Click); ShowSetup(); }, UIKit.Cyan, 38), 98);
            UIKit.Size(UIKit.Button("Rules", card, "Règles", () => { sfx.Play(Sfx.Click); ShowRules(true); }, UIKit.Cyan, 38), 98);
            // Rythme des adversaires : deux segments.
            var speedRow = Row(card, 86, 10);
            UIKit.Size(UIKit.Label("SpeedLabel", speedRow, "Adversaires", 28, UIKit.TextDim, TextAnchor.MiddleCenter, FontStyle.Bold), -1, 170, 0f);
            pauseSpeedButtons = new Button[2];
            string[] speedNames = { "normaux", "rapides" };
            for (int i = 0; i < 2; i++)
            {
                var speed = (AiSpeed)i;
                pauseSpeedButtons[i] = UIKit.Button("Speed" + i, speedRow, speedNames[i], () =>
                {
                    sfx.Play(Sfx.Click);
                    game.SetSpeed(speed);
                    SavePreferredSpeed();
                    RefreshToggles();
                }, UIKit.Cyan, 30);
            }
            pauseSoundButton = UIKit.Switch("Sound", card, "Son", () => { sfx.Muted = !sfx.Muted; sfx.Play(Sfx.Click); RefreshToggles(); }, 34);
            UIKit.Size(pauseSoundButton, 92);
            // Volume de l'ambiance du wagon (roulement de la rame).
            var amb = Row(card, 76, 10);
            UIKit.Size(UIKit.Label("AmbienceLabel", amb, "Rame", 28, UIKit.TextDim, TextAnchor.MiddleCenter, FontStyle.Bold), -1, 110, 0f);
            string[] ambNames = { "coupée", "douce", "forte" };
            ambienceButtons = new Button[ambNames.Length];
            for (int i = 0; i < ambNames.Length; i++)
            {
                int level = i;
                ambienceButtons[i] = UIKit.Button("Ambience" + i, amb, ambNames[i], () => { sfx.AmbienceLevel = level; sfx.Play(Sfx.Click); RefreshToggles(); }, UIKit.Cyan, 28);
            }
            UIKit.Size(UIKit.Button("Quit", card, "Quitter la partie", () =>
            {
                sfx.Play(Sfx.Click);
                game.Persist();
                ShowHome();
            }, UIKit.Magenta, 36), 98);
            pauseSavedLabel = UIKit.Label("Saved", card, "La partie en cours est sauvegardée.", 24, UIKit.TextDim);
            UIKit.Size(pauseSavedLabel, 40);
        }

        public void ShowPause()
        {
            if (!game.HasGame) { ShowHome(); return; }
            RefreshToggles();
            // Hasard vérifiable : le code de la donne permet à n'importe qui de redistribuer les mêmes cartes.
            pauseSavedLabel.text = $"Partie sauvegardée · donne {game.DealCodeText}{(game.IsDaily ? " (donne du jour)" : "")}";
            Show(pauseOverlay, true);
        }

        // ---------------------------------------------------------------- Valet : choix de la couleur

        void BuildSuitPicker()
        {
            suitOverlay = Overlay("SuitPicker", out var card, 1200, 600, UIKit.Gold, 0.5f);
            // Fenêtre remontée : la main du joueur, en bas, reste visible.
            card.anchoredPosition = new Vector2(0, 150);
            UIKit.VStack(card, 20, 40);
            Title(card, "Valet : quelle couleur demandes-tu ?", 50, UIKit.Gold, 74);
            var row = Row(card, 280, 24);
            SuitButtons = new Button[4];
            string[] names = { "Pique", "Cœur", "Carreau", "Trèfle" };
            Suit[] order = { Suit.Spades, Suit.Hearts, Suit.Diamonds, Suit.Clubs };
            for (int i = 0; i < 4; i++)
            {
                var suit = order[i];
                bool red = Card.ColorOf(suit) == CardColor.Red;
                var b = UIKit.Button("Suit" + suit, row, "", () => PickSuit(suit), UIKit.Cyan, 40);
                var label = b.GetComponentInChildren<Text>();
                label.text = Card.SuitSymbol(suit);
                label.font = UIKit.Font; // la police de titre n'a pas les symboles ♠ ♥ ♦ ♣
                label.fontSize = 170;
                label.resizeTextMaxSize = 170;
                label.color = red ? UIKit.SuitRed : UIKit.Text;
                UIKit.Stretch(label.rectTransform, 6, 84, 6, 4);
                var caption = UIKit.Label("Caption", b.transform, names[i], 30, UIKit.TextDim, TextAnchor.MiddleCenter, FontStyle.Bold);
                UIKit.Stretch(caption.rectTransform, 6, 46, 6, 196);
                // Cartes de cette couleur qu'il restera en main après la pose.
                suitCounts[(int)suit] = UIKit.Label("Count", b.transform, "", 26, UIKit.TextDim, TextAnchor.MiddleCenter);
                UIKit.Stretch(suitCounts[(int)suit].rectTransform, 6, 10, 6, 236);
                SuitButtons[(int)suit] = b;
            }
            UIKit.Size(UIKit.Button("Cancel", card, "Annuler", () => PickSuit(null), UIKit.TextDim, 34), 90);
        }

        void AskSuit(Action<Suit?> callback)
        {
            if (suitCallback != null) { var old = suitCallback; suitCallback = null; old(null); }
            suitCallback = callback;
            var counts = SuitAdvice.Counts(game.HumanSeat >= 0 ? game.Round.Hand(game.HumanSeat) : null, human.Selection);
            var best = SuitAdvice.Best(counts);
            for (int s = 0; s < 4; s++)
            {
                int n = counts[s];
                bool top = best.HasValue && (int)best.Value == s;
                suitCounts[s].text = n == 0 ? "aucune en main" : n == 1 ? "1 carte en main" : $"{n} cartes en main";
                suitCounts[s].color = top ? UIKit.Gold : UIKit.TextDim;
                suitCounts[s].fontStyle = top ? FontStyle.Bold : FontStyle.Normal;
                SuitButtons[s].GetComponent<Image>().color = top
                    ? UIKit.Yellow
                    : UIKit.GlassStrong;
                SuitButtons[s].transform.localScale = Vector3.one * (top ? 1.06f : 1f);
            }
            Show(suitOverlay, true);
        }

        void PickSuit(Suit? suit)
        {
            sfx.Play(suit.HasValue ? Sfx.Suit : Sfx.Click);
            Show(suitOverlay, false);
            var cb = suitCallback;
            suitCallback = null;
            cb?.Invoke(suit);
        }

        // ---------------------------------------------------------------- Fin de tour

        void BuildRoundEnd()
        {
            roundOverlay = Overlay("RoundEnd", out var card, 1100, 820, UIKit.Magenta, 0.45f);
            UIKit.VStack(card, 16, 42);
            roundTitle = Title(card, "", 66, UIKit.Gold, 86);
            // Portrait du perdant du tour.
            var faceRow = UIKit.Rect("Loser", card);
            UIKit.Size(faceRow.gameObject.AddComponent<LayoutElement>(), 140);
            roundLoserFace = BuildMedallion(faceRow, 132, UIKit.Danger);
            UIKit.Anchor(roundLoserFace.Root, new Vector2(0.5f, 0.5f), new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(132, 132));
            roundBody = UIKit.Label("Body", card, "", 32, UIKit.Text);
            roundBody.supportRichText = true;
            UIKit.Size(roundBody, 260);

            var next = Row(card, 120);
            roundNextRow = next.gameObject;
            NextRoundButton = UIKit.Button("Next", next, "Tour suivant", () =>
            {
                sfx.Play(Sfx.Click);
                Show(roundOverlay, false);
                game.NextRound();
            }, UIKit.Gold, 48);

            var out_ = Row(card, 120);
            roundOutRow = out_.gameObject;
            WatchButton = UIKit.Button("Watch", out_, "Regarder la fin (accéléré)", () =>
            {
                sfx.Play(Sfx.Click);
                Show(roundOverlay, false);
                game.WatchToEnd();
                game.NextRound();
            }, UIKit.Cyan, 34);
            UIKit.Size(WatchButton, -1, -1, 1.6f);
            RoundReplayButton = UIKit.Button("Replay", out_, "Rejouer", () => { sfx.Play(Sfx.Click); Replay(); }, UIKit.Gold, 38);
            UIKit.Button("Menu", out_, "Menu", () => { sfx.Play(Sfx.Click); game.Abandon(); ShowHome(); }, UIKit.Magenta, 38);
        }

        void OnRoundOver(bool humanJustEliminated)
        {
            var m = game.Match;
            int loser = m.Eliminated[m.Eliminated.Count - 1];
            var alive = m.Alive.Select(game.NameOf).ToList();
            roundTitle.text = humanJustEliminated ? MatchPraise.DefeatTitle(game.Recap) : $"Fin du tour {m.RoundNumber}";
            roundTitle.color = humanJustEliminated ? UIKit.Danger : UIKit.Gold;
            string lostLine = humanJustEliminated ? "Tu es éliminé. " + MatchPraise.DefeatReason(game.Recap) : $"<color=#FF5A6E><b>{game.NameOf(loser)}</b></color> est éliminé.";
            string aliveLine = $"Encore en course ({alive.Count}) : <color=#4DEBFF>{string.Join(", ", alive)}</color>";
            string extra = humanJustEliminated ? "\nTu peux regarder la fin de la partie en accéléré." :
                game.HumanAlive ? $"\nTour {m.RoundNumber + 1} : {m.Rules.CardsToDeal(alive.Count)} cartes chacun." : "";
            roundBody.text = lostLine + "\n\n" + aliveLine + extra;
            SetMedallion(roundLoserFace, loser);
            roundLoserFace.Face.color = new Color(0.75f, 0.75f, 0.8f); // visage un peu éteint, comme son personnage
            roundNextRow.SetActive(!humanJustEliminated);
            roundOutRow.SetActive(humanJustEliminated);
            if (humanJustEliminated) sfx.Play(Sfx.Defeat, 0.7f);
            StartCoroutine(ShowDelayed(roundOverlay, 0.5f));
            // L'humain regarde la fin : on enchaîne tout seul.
            if (!humanJustEliminated && !game.HumanAlive) autoNext = StartCoroutine(AutoNextRound());
        }

        IEnumerator AutoNextRound()
        {
            yield return new WaitForSecondsRealtime(game.Turbo ? 0.4f : 1.6f);
            autoNext = null;
            if (roundOverlay.activeSelf && game.AwaitingNextRound)
            {
                Show(roundOverlay, false);
                game.NextRound();
            }
        }

        IEnumerator ShowDelayed(GameObject overlay, float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            if (game.HasGame) Show(overlay, true);
        }

        // ---------------------------------------------------------------- Fin de partie

        sealed class PodiumStep
        {
            public RectTransform Root;
            public Medallion Face;
            public Image Glow;
            public Text Name;
        }

        PodiumStep[] podium;
        Text matchRest;
        float podiumShownAt = -1f;

        void BuildMatchEnd()
        {
            matchOverlay = Overlay("MatchEnd", out var card, 1200, 900, UIKit.Gold, 0.5f);
            UIKit.VStack(card, 12, 40);
            matchTitle = Title(card, "", 90, UIKit.Gold, 110);
            var o = matchTitle.gameObject.AddComponent<Outline>();
            o.effectColor = UIKit.Yellow;
            o.effectDistance = new Vector2(4, -4);
            matchBody = UIKit.Label("Body", card, "", 30, UIKit.Text);
            matchBody.supportRichText = true;
            // Titre et phrase varient d'une partie à l'autre : le texte s'ajuste à la place disponible.
            matchBody.resizeTextForBestFit = true;
            matchBody.resizeTextMinSize = 18;
            matchBody.resizeTextMaxSize = 30;
            matchTitle.resizeTextForBestFit = true;
            matchTitle.resizeTextMinSize = 40;
            matchTitle.resizeTextMaxSize = 90;
            UIKit.Size(matchBody, 84);

            // Podium : 2e à gauche, 1er au centre (plus haut), 3e à droite ; portraits peints sur les marches.
            var stage = UIKit.Rect("Podium", card);
            UIKit.Size(stage.gameObject.AddComponent<LayoutElement>(), 400);
            podium = new PodiumStep[3];
            float[] heights = { 110f, 160f, 74f };
            float[] xs = { -300f, 0f, 300f };
            string[] ranks = { "2", "1", "3" };
            for (int i = 0; i < 3; i++)
            {
                var step = new PodiumStep();
                step.Root = UIKit.Rect("Step" + ranks[i], stage);
                UIKit.Anchor(step.Root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(xs[i], 0f), new Vector2(270f, 400f));
                var block = UIKit.Panel("Block", step.Root, new Color(0.10f, 0.08f, 0.05f, 0.95f), true, i == 1 ? UIKit.Gold : UIKit.Copper);
                UIKit.Anchor(block.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), Vector2.zero, new Vector2(250f, heights[i]));
                var num = UIKit.Label("Rank", block.transform, ranks[i], i == 1 ? 72 : 56, i == 1 ? UIKit.Gold : UIKit.Copper, TextAnchor.MiddleCenter, FontStyle.Bold);
                UIKit.Stretch(num.rectTransform);
                float faceSize = i == 1 ? 170f : 130f;
                step.Glow = new GameObject("Glow", typeof(RectTransform)).AddComponent<Image>();
                step.Glow.transform.SetParent(step.Root, false);
                step.Glow.sprite = UIKit.Glow;
                step.Glow.color = UIKit.Gold;
                step.Glow.raycastTarget = false;
                UIKit.Anchor(step.Glow.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0.5f), new Vector2(0f, heights[i] + 56f + faceSize * 0.5f), new Vector2(faceSize * 2.1f, faceSize * 2.1f));
                step.Glow.gameObject.SetActive(i == 1);
                step.Face = BuildMedallion(step.Root, faceSize, i == 1 ? UIKit.Gold : UIKit.Copper);
                UIKit.Anchor(step.Face.Root, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, heights[i] + 56f), new Vector2(faceSize, faceSize));
                step.Name = UIKit.Label("Name", step.Root, "", i == 1 ? 34 : 28, i == 1 ? UIKit.Gold : UIKit.Text, TextAnchor.MiddleCenter, FontStyle.Bold);
                UIKit.Anchor(step.Name.rectTransform, new Vector2(0.5f, 0f), new Vector2(0.5f, 0f), new Vector2(0f, heights[i] + 8f), new Vector2(270f, 44f));
                step.Name.resizeTextForBestFit = true;
                step.Name.resizeTextMinSize = 18;
                step.Name.resizeTextMaxSize = i == 1 ? 34 : 28;
                podium[i] = step;
            }

            matchRest = UIKit.Label("Rest", card, "", 26, UIKit.TextDim);
            matchRest.supportRichText = true;
            UIKit.Size(matchRest, 70);
            var row = Row(card, 110);
            MatchReplayButton = UIKit.Button("Replay", row, "Rejouer", () => { sfx.Play(Sfx.Click); Replay(); }, UIKit.Gold, 46);
            MatchMenuButton = UIKit.Button("Menu", row, "Menu", () => { sfx.Play(Sfx.Click); game.Abandon(); ShowHome(); }, UIKit.Magenta, 40);
        }

        void OnMatchOver()
        {
            var m = game.Match;
            int winner = m.Winner ?? 0;
            bool won = winner == GameController.HumanId;
            // Victoire : un titre qui change selon la manière, la performance nommée, le prochain objectif.
            // Défaite : la place obtenue et ce qui a manqué, en une phrase.
            var recap = game.Recap;
            var praise = MatchPraise.Title(recap, game.Stats);
            matchTitle.text = won ? MatchPraise.TitleText(praise) : MatchPraise.DefeatTitle(recap);
            matchTitle.color = won ? UIKit.Gold : UIKit.Cyan;
            string rounds = $"{m.RoundNumber} tour{(m.RoundNumber > 1 ? "s" : "")} joué{(m.RoundNumber > 1 ? "s" : "")}";
            string goal = won ? MatchPraise.NextGoal(game.Stats, (int)game.Settings.Level) : null;
            string head = won ? MatchPraise.Phrase(praise, recap, game.Stats)
                : $"<b>{game.NameOf(winner)}</b> gagne la partie. {(recap.IsOver ? MatchPraise.DefeatReason(recap) : "")}";
            matchBody.text = head + "\n" + rounds + (goal != null ? " · " + goal : "") + $" · donne {game.DealCodeText}";

            var order = Standings.Of(m);
            for (int i = 0; i < podium.Length; i++) podium[i].Root.gameObject.SetActive(false);
            for (int rank = 1; rank <= Mathf.Min(3, order.Count); rank++)
            {
                var step = podium[Standings.PodiumSlot(rank)];
                step.Root.gameObject.SetActive(true);
                step.Name.text = game.NameOf(order[rank - 1]);
                SetMedallion(step.Face, order[rank - 1]);
            }
            var rest = new System.Text.StringBuilder();
            for (int rank = 4; rank <= order.Count; rank++)
                rest.Append(rank > 4 ? "   " : "").Append($"{rank}. {game.NameOf(order[rank - 1])}");
            matchRest.text = rest.ToString();
            matchRest.gameObject.SetActive(order.Count > 3);

            table.Celebrate(winner);
            sfx.Play(won ? Sfx.Victory : Sfx.Defeat);
            if (won) Haptics.Medium();
            Show(roundOverlay, false);
            StartCoroutine(ShowDelayed(matchOverlay, 0.6f));
            podiumShownAt = Time.unscaledTime + 0.6f;
        }

        /// <summary>Le vainqueur est éclairé : halo doré qui respire, portrait qui monte sur sa marche.</summary>
        void AnimatePodium()
        {
            if (podium == null || !matchOverlay.activeSelf) return;
            float t = Time.unscaledTime - podiumShownAt;
            var win = podium[1];
            float pulse = 0.65f + 0.35f * Mathf.Sin(t * 3.2f);
            win.Glow.color = UIKit.Gold * new Color(1, 1, 1, 0.55f * pulse);
            win.Glow.rectTransform.localScale = Vector3.one * (1f + 0.08f * Mathf.Sin(t * 3.2f));
            for (int i = 0; i < podium.Length; i++)
            {
                // Entrée échelonnée : 3e, puis 2e, puis 1er.
                float delay = i == 2 ? 0f : i == 0 ? 0.15f : 0.3f;
                float e = Mathf.Clamp01((t - delay) / 0.35f);
                e = 1f - (1f - e) * (1f - e);
                podium[i].Face.Root.localScale = Vector3.one * Mathf.Lerp(0.4f, 1f, e);
            }
        }

        void Replay()
        {
            HideAll();
            var s = game.Settings.Clone();
            game.NewGame(s);
        }

        // ---------------------------------------------------------------- Retour Android / Échap

        /// <summary>Ferme l'écran du dessus ; en jeu, ouvre le menu.</summary>
        public void HandleBack()
        {
            if (suitOverlay.activeSelf) { PickSuit(null); return; }
            if (rulesOverlay.activeSelf)
            {
                Show(rulesOverlay, false);
                if (rulesFromPause) ShowPause();
                return;
            }
            if (setupOverlay.activeSelf)
            {
                Show(setupOverlay, false);
                if (game.HasGame && !game.Match.IsOver) ShowPause(); else ShowHome();
                return;
            }
            if (statsOverlay.activeSelf) { ShowHome(); return; }
            if (historyOverlay.activeSelf) { Show(historyOverlay, false); return; }
            if (pauseOverlay.activeSelf) { Show(pauseOverlay, false); return; }
            if (homeOverlay.activeSelf)
            {
                if (game.HasGame && !game.Match.IsOver) Show(homeOverlay, false);
                return;
            }
            if (roundOverlay.activeSelf || matchOverlay.activeSelf) return;
            if (game.HasGame) ShowPause();
        }
    }
}
