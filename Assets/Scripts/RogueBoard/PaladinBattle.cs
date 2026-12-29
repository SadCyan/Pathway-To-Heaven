using System;
using System.Linq;

namespace RogueBoard
{
    // Paladin-only combat effects. All healing and shield changes use the shared Battle APIs.
    partial class Battle
    {
        int paladinAttackCount, avatarBreaks;
        bool layOnHandsUsed;

        void PaladinStartBattle()
        {
            if (!IsPaladin) return;
            if (Has(Skills.SacredShield))
                AddShield(Skill(Skills.SacredShield) + Skill(Skills.Sanctuary));
            TryLayOnHands();
        }

        bool IsPaladin => Classes.OrDefault(run.classId).id == "paladin";

        void PaladinRoundStart()
        {
            if (!IsPaladin || !Alive || shield <= 0 || !Has(Skills.Consecration)) return;
            var living = enemies.Where(e => e.hp > 0).ToList();
            int count = living.Count;
            if (count == 0) return;

            int hitEnemies = 0;
            int pct = Skill(Skills.Consecration);
            foreach (var target in living)
            {
                int scaledDefense = target.defense / count;
                double baseDamage = Math.Max(1, hero.attack - scaledDefense) * pct / 100.0
                    + hero.defense * 1.5;
                double modifier = 1 + Skill(Skills.HallowedGround) / 100.0;
                int share = Math.Max(1, (int)Math.Round(baseDamage * modifier * Area / count));
                Damage(target, share, n => $"Consecration burns {target.name} for {n}.", StrikeKind.Tick);
                hitEnemies++;
            }

            if (hitEnemies > 0 && Has(Skills.SacredRenewal))
            {
                int restored = Heal(hero.maxHp * hitEnemies / 100);
                if (restored > 0) log.Add($"Sacred Renewal heals you for {restored}.");
            }
        }

        void PaladinOnHealed(int restored)
        {
            if (!IsPaladin || restored <= 0 || !Has(Skills.RadiantWard)) return;
            int conversion = Skill(Skills.RadiantWard) + Skill(Skills.BrilliantWard);
            AddShieldAmount(restored * conversion / 100);
        }

        void TryLayOnHands()
        {
            if (layOnHandsUsed || !IsPaladin || hero.hp <= 0 || !Has(Skills.LayOnHands)) return;
            int threshold = Has(Skills.DivineGrace) ? Skill(Skills.DivineGrace) : 50;
            if (hero.hp * 100 >= hero.maxHp * threshold) return;
            layOnHandsUsed = true;
            int restored = Heal(hero.maxHp * (Skill(Skills.LayOnHands, 1) + Skill(Skills.TenderMercy)) / 100);
            if (restored > 0) log.Add($"Lay on Hands heals you for {restored}.");
        }

        void PaladinAfterEnemyHit(Enemy attacker, int absorbed, int shieldBefore)
        {
            if (!IsPaladin || hero.hp <= 0) return;
            if (absorbed > 0 && Has(Skills.Retribution))
            {
                int amount = hero.attack * (Skill(Skills.Retribution) + Skill(Skills.VengefulLight)) / 100;
                if (amount > 0)
                {
                    int dealt = Damage(attacker, amount, n => $"Retribution hits {attacker.name} for {n}.", StrikeKind.Tick);
                    if (Has(Skills.WrathfulShield))
                    {
                        int splash = Math.Max(1, (int)Math.Round(dealt * 0.25f * Area));
                        foreach (var other in enemies.Where(e => e != attacker && e.hp > 0).ToList())
                            Damage(other, splash, n => $"Retribution hits {other.name} for {n}.", StrikeKind.Tick, true);
                    }
                }
            }

            if (shieldBefore > 0 && shield == 0 && Has(Skills.AvatarLight)
                && avatarBreaks < (Has(Skills.SecondDawn) ? 2 : 1))
            {
                avatarBreaks++;
                int restored = Heal(hero.maxHp * Skill(Skills.AvatarLight, 1) / 100);
                if (restored > 0) log.Add($"Avatar of Light heals you for {restored}.");
                AddShield(Skill(Skills.AvatarLight, 2));
            }

            TryLayOnHands();
        }

        void PaladinReset()
        {
            paladinAttackCount = 0;
            avatarBreaks = 0;
            layOnHandsUsed = false;
        }
    }
}
