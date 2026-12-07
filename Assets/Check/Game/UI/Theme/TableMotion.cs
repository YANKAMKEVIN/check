using System;

namespace Check.Game.UI.Theme
{
    /// <summary>
    /// Mouvement signature au repos (code pur, testé) : une capsule de bière posée sur la table est pichenettée ; elle
    /// tourne sur sa tranche en ralentissant, puis retombe à plat en vibrant comme une pièce. Toutes les
    /// <see cref="Period"/> secondes, le reste du temps elle est immobile.
    /// </summary>
    public static class TableMotion
    {
        public const float Period = 6f;
        /// <summary>Durée de la toupie, puis de la retombée qui vibre.</summary>
        public const float Spin = 1.1f, Settle = 0.5f;
        const float Turns = 3f;

        /// <summary>Largeur apparente de la capsule (1 = vue de dessus, 0 = sur la tranche), toujours ≥ 0,08.</summary>
        public static float Width(float time)
        {
            float t = Phase(time);
            if (t >= Spin) return 1f;
            // Angle qui ralentit (décélération quadratique) : trois tours, de face à face.
            float u = t / Spin;
            float angle = (float)(Math.PI * 2.0 * Turns * (1.0 - (1.0 - u) * (1.0 - u)));
            return Math.Max(0.08f, Math.Abs((float)Math.Cos(angle)));
        }

        /// <summary>Inclinaison (degrés) pendant la retombée : une vibration amortie, nulle le reste du temps.</summary>
        public static float Wobble(float time)
        {
            float t = Phase(time) - Spin;
            if (t < 0f || t >= Settle) return 0f;
            float damp = 1f - t / Settle;
            return (float)(10.0 * damp * damp * Math.Sin(t * 38.0));
        }

        static float Phase(float time)
        {
            float t = time % Period;
            return t < 0f ? t + Period : t;
        }
    }
}
