using System;
using StoneSummoner.Data;
using UnityEngine;

namespace StoneSummoner.Combat
{
    public enum ElementRelation
    {
        Advantage,
        Disadvantage,
        Neutral
    }

    public static class Damage
    {
        static readonly Element[] Advantage =
        {
            Element.Wind,  // Fire -> Wind
            Element.Fire,  // Water -> Fire
            Element.Water, // Wind -> Water
            Element.Dark,  // Light -> Dark
            Element.Light  // Dark -> Light
        };

        public static ElementRelation Relation(Element attacker, Element defender)
        {
            if (Advantage[(int)attacker] == defender) return ElementRelation.Advantage;
            if (Advantage[(int)defender] == attacker) return ElementRelation.Disadvantage;
            return ElementRelation.Neutral;
        }

        public static float ElementMul(Element attacker, Element defender)
        {
            var rel = Relation(attacker, defender);
            if (rel == ElementRelation.Advantage) return 1.15f;
            if (rel == ElementRelation.Disadvantage) return 0.85f;
            return 1f;
        }

        public static float DefenseMitigation(int def) =>
            1000f / (1140f + 3.5f * Mathf.Max(0, def));

        public static (int damage, bool crit, ElementRelation rel) Compute(
            int atk,
            float skillCoeff,
            Element attackerElement,
            Element defenderElement,
            int defenderDef,
            float amplify,
            float critRate,
            float critDmg,
            Func<float> rng = null)
        {
            rng ??= () => UnityEngine.Random.value;
            var rel = Relation(attackerElement, defenderElement);
            var rate = critRate + (rel == ElementRelation.Advantage ? 15f : 0f);
            var crit = rng() < rate / 100f;
            var critMul = crit ? 1f + critDmg / 100f : 1f;
            var raw = skillCoeff * atk * ElementMul(attackerElement, defenderElement) * critMul
                      * amplify * DefenseMitigation(defenderDef)
                      * (0.95f + rng() * 0.1f);
            return (Mathf.Max(1, Mathf.RoundToInt(raw)), crit, rel);
        }

        public static float ClampAmplify(float amp, float cap = 1.25f) =>
            Mathf.Clamp(amp, 1f, cap);
    }
}
