using System;
using System.Linq;

namespace RogueBoard
{
    // Paladin combat effects. Base skills live here; Tier 2 and Tier 3 live in PaladinTier23.cs.
    // All healing and shield changes use the shared Battle APIs.
    partial class Battle
    {
        int paladinAttackCount, avatarBreaks;
        bool layOnHandsUsed;

        void PaladinStartBattle()
        {
            if (!IsPaladin) return;
            PaladinTier23StartBattle();   // Relic and banner first, so Ward applies to Sacred Barrier
            if (Has(Skills.SacredShield))
                AddShield(Skill(Skills.SacredShield) + Skill(Skills.Sanctuary));
            TryLayOnHands();
        }

        bool IsPaladin => Classes.OrDefault(run.classId).id == "paladin";

        void PaladinRoundStart()
        {
            if (!IsPaladin || !Alive) return;
            PalRoundStartBarrierFloor();
            PalRoundStartStalwart();
            if (Has(Skills.Consecration))
            {
                if (shield > 0) PalConsecrate(1f, false, null, true);
                else if (Has(Skills.EternalSanctum)) PalConsecrate(Skill(Skills.EternalSanctum) / 100f, true, null, true);
            }
            PalSpiritRoundStart();
        }

        void PaladinOnHealed(int attempted, int restored)
        {
            if (!IsPaladin || attempted <= 0) return;
            if (restored > 0 && Has(Skills.RadiantWard))
            {
                int conversion = Skill(Skills.RadiantWard) + Skill(Skills.BrilliantWard);
                AddShieldAmount(restored * conversion / 100);
            }
            PaladinOnHealEvents(attempted, restored);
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

        // Called once per landed enemy hit. absorbed is the barrier share that was absorbed,
        // healthDamage is the health share that landed.
        void PaladinAfterEnemyHit(Enemy attacker, int absorbed, int shieldBefore, int healthDamage)
        {
            if (!IsPaladin || hero.hp <= 0) return;

            bool retribution = (Has(Skills.Retribution) && (absorbed > 0 || Has(Skills.UnburdenedFaith)))
                || Has(Skills.AvatarOfRetribution);
            if (retribution) PaladinRetribution(attacker);

            PalAfterEnemyHitTier23(attacker, absorbed, healthDamage);

            bool broke = shieldBefore > 0 && shield == 0;
            if (broke) PalOnBarrierBroken();
            if (broke && Has(Skills.AvatarLight)
                && avatarBreaks < (Has(Skills.SecondDawn) ? 2 : 1))
            {
                avatarBreaks++;
                int restored = Heal(hero.maxHp * Skill(Skills.AvatarLight, 1) / 100);
                if (restored > 0) log.Add($"Avatar of Light heals you for {restored}.");
                AddShield(Skill(Skills.AvatarLight, 2));
            }

            TryLayOnHands();
        }

        void PaladinRetribution(Enemy attacker)
        {
            if (attacker.hp <= 0) return;
            int basePct = Has(Skills.Retribution)
                ? Skill(Skills.Retribution) + Skill(Skills.VengefulLight)
                : Skills.Find(Skills.Retribution).first[0];   // Avatar of Retribution treats it as rank 1
            int amount = hero.attack * basePct / 100;
            if (Has(Skills.AvatarOfRetribution)) amount += HeroDefense() * Skill(Skills.AvatarOfRetribution) / 100;
            if (palBannerActive) amount = (int)Math.Round(amount * (1 + Skill(Skills.StandardOfDawn, 1) / 100.0));
            if (amount <= 0) return;

            int dealt = Damage(attacker, amount, n => $"Retribution hits {attacker.name} for {n}.", StrikeKind.Tick);
            if (Has(Skills.WrathfulShield))
            {
                int splash = Math.Max(1, (int)Math.Round(dealt * 0.25f * Area));
                foreach (var other in enemies.Where(e => e != attacker && e.hp > 0).ToList())
                    Damage(other, splash, n => $"Retribution hits {other.name} for {n}.", StrikeKind.Tick, true);
            }
            if (Has(Skills.AvatarOfRetribution))
            {
                int splash = Math.Max(1, (int)Math.Round(dealt * Skill(Skills.AvatarOfRetribution, 1) / 100.0 * Area));
                foreach (var other in enemies.Where(e => e != attacker && e.hp > 0).ToList())
                    Damage(other, splash, n => $"Retribution splashes {other.name} for {n}.", StrikeKind.Tick, true);
            }
        }

        void PaladinReset()
        {
            paladinAttackCount = 0;
            avatarBreaks = 0;
            layOnHandsUsed = false;
            PaladinTier23Reset();
        }
    }
}
