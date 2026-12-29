using System;

namespace RogueBoard
{
    // The hero's percentages with gear and skills added together and the caps applied.
    // Combat and the stats screen both read them from here.
    public static class HeroPower
    {
        public const int BaseMiss = 5, BaseCrit = 5;
        public const int CritDamage = 175;    // % of a normal hit
        public const int DeflectCut = 50;     // PLACEHOLDER: % of a deflected hit that is stopped
        public const int SecondHitDamage = 50, CounterDamage = 50;

        public const int MaxDodge = 90, MaxSkillProc = 50, MaxLifesteal = 50, MaxCrit = 100,
            MaxDeflect = 90, MaxSecondHit = 100, MaxReduction = 40, MaxCounter = 40,
            MaxParry = 30, MaxBlock = 40, MaxCleave = 100;
        public const int BlockCut = 75;       // % of a blocked hit that is stopped
        public const int ParryRiposte = 30;   // % damage of the strike back after a parry
        public const int CleaveDamage = 50;   // % of the attack that reaches the other enemies

        // Set to true to let spells crit with no special effect, as they did before.
        public static readonly bool SpellsCritWithoutGear = false;
        public const int MaxShieldTimesHp = 2;

        static int Gear(RunData run, Stat stat) => Equipment.Whole(Equipment.TotalTenths(run, stat) + RunBonus(run, stat));
        static int RunBonus(RunData run, Stat stat) => run?.bonusStats != null && (int)stat < run.bonusStats.Length ? run.bonusStats[(int)stat] : 0;

        // situational: skill dodge that depends on the fight (Evasion, Ghost Step, Phantom Form).
        public static int Dodge(RunData run, int situational = 0) =>
            Math.Min(MaxDodge, Gear(run, Stat.Dodge) + Skills.Value(run, Skills.Afterimage) + situational);

        static int RawCrit(RunData run, int situational) => BaseCrit + Gear(run, Stat.Crit) + situational;

        public static int CritChance(RunData run, int situational = 0) =>
            Math.Min(MaxCrit, RawCrit(run, situational));

        // Crit chance past the cap turns into crit damage, 2% for each 1%.
        public static int CritOverflow(RunData run, int situational = 0) =>
            Math.Max(0, RawCrit(run, situational) - MaxCrit) * 2;

        public static int CritPower(RunData run, int situational = 0) =>
            CritDamage + Skills.Value(run, Skills.CriticalOverload) + CritOverflow(run, situational)
            + Gear(run, Stat.CritDamage);

        public static int Deflect(RunData run) => Math.Min(MaxDeflect, Gear(run, Stat.Deflect));

        // Deflect chance past the cap makes each deflect stop more, 2% for each 1%.
        public static int DeflectAmount(RunData run) =>
            Math.Min(100, DeflectCut + Math.Max(0, Gear(run, Stat.Deflect) - MaxDeflect) * 2);

        public static int SkillProc(RunData run) =>
            Math.Min(MaxSkillProc, Gear(run, Stat.SkillProc) + Skills.Value(run, Skills.ElementalMastery));

        public static int Lifesteal(RunData run) => Math.Min(MaxLifesteal, Gear(run, Stat.Lifesteal));
        public static int DamageReduction(RunData run) => Math.Min(MaxReduction, Gear(run, Stat.DamageReduction));
        public static int Counter(RunData run) => Math.Min(MaxCounter, Gear(run, Stat.Counter));
        public static int SecondHit(RunData run) => Math.Min(MaxSecondHit, Gear(run, Stat.SecondStrike));

        public static int Parry(RunData run) => Math.Min(MaxParry, Gear(run, Stat.Parry));
        public static int Block(RunData run) => Math.Min(MaxBlock, Gear(run, Stat.Block));
        public static int Cleave(RunData run) => Math.Min(MaxCleave, Gear(run, Stat.Cleave));
        public static bool DotCrit(RunData run) => Gear(run, Stat.DotCrit) > 0;
        public static bool SkillCrit(RunData run) => Gear(run, Stat.SkillCrit) > 0;

        // No caps on these.
        public static int DotDamage(RunData run) => Gear(run, Stat.DotDamage);
        public static int Thorns(RunData run) => Gear(run, Stat.Thorns);
        public static int ExtraAttack(RunData run) => Gear(run, Stat.ExtraAttack);
        public static int AoeDamage(RunData run) => Gear(run, Stat.AoeDamage);
        public static int Healing(RunData run) => Gear(run, Stat.HealingReceived);
        public static int ShieldPower(RunData run) => Gear(run, Stat.ShieldPower);
    }
}
