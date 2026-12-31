using System;

namespace RogueBoard
{
    // Battle-local shield state shared by every class.
    partial class Battle
    {
        int shield;

        void AddShield(int percentOfMax)
        {
            int rawAmount = Math.Max(1, hero.maxHp * percentOfMax / 100);
            AddShieldCore(rawAmount);
        }

        void AddShieldAmount(int rawAmount)
        {
            if (rawAmount <= 0) return;
            AddShieldCore(rawAmount);
        }

        void AddShieldCore(int rawAmount)
        {
            if (rawAmount <= 0) return;
            int added = Math.Max(1, rawAmount * (100 + HeroPower.ShieldPower(run)) / 100 * (100 + PaladinWardBonus()) / 100);
            if (PaladinConvertBarrierToHeal(added)) return;   // Unburdened Faith: this barrier becomes healing
            int before = shield;
            shield = Math.Min(hero.maxHp * HeroPower.MaxShieldTimesHp, shield + added);
            log.Add($"A shield forms ({shield}).");
            if (shield > before) PaladinOnBarrierGained();
        }
    }
}
