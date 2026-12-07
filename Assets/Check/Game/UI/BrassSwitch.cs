using UnityEngine;
using UnityEngine.UI;

namespace Check.Game.UI
{
    /// <summary>Interrupteur laiton : le bouton rond glisse à droite (oui, laiton) ou à gauche (non, éteint).</summary>
    public sealed class BrassSwitch : MonoBehaviour
    {
        public Image Track, Knob;
        public bool On { get; private set; }
        float pos;

        public void Set(bool on, bool instant)
        {
            On = on;
            if (instant) pos = on ? 1f : 0f;
            Apply();
        }

        void Update()
        {
            float target = On ? 1f : 0f;
            if (Mathf.Approximately(pos, target)) return;
            pos = Mathf.MoveTowards(pos, target, Time.unscaledDeltaTime / 0.12f);
            Apply();
        }

        void Apply()
        {
            if (Track == null || Knob == null) return;
            Knob.rectTransform.anchoredPosition = new Vector2(Mathf.Lerp(-23f, 23f, pos), 0f);
            // Interrupteur de comptoir : une capsule glisse dans une rainure ; éteint, capsule crème sur rainure ombrée ;
            // allumé, capsule rouge sur rainure verte.
            Knob.color = Color.Lerp(Theme.TableKit.CreamShade, UIKit.Gold, pos);
            Track.color = Color.Lerp(Theme.TableKit.CreamShade * new Color(0.85f, 0.85f, 0.85f, 1f), UIKit.Indigo, pos);
        }
    }
}
