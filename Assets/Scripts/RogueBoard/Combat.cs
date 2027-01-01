using System;
using System.Collections.Generic;
using System.Linq;

namespace RogueBoard
{
    public class Enemy
    {
        public string name;
        public int hp, maxHp, attack, defense, speed;
        public bool boss;
        public int immune;
        public int hits, pierce, regen;
        public int poisonChance, bleedChance;
        public int poisonTurns, poisonStacks, burnTurns, frozen;
        public int chilledTurns, shockedTurns, manaBurnTurns, hypothermiaTurns, explosiveRuneTurns;
        public bool runeDetonating, swSkipAction;
        public int swControlSilenceTurns;
        public bool blinded, silenced, shadowMarked, contractMarked;
        public bool braced;
        public int frostbiteTurns;
        public int batteredTurns, batteredPercent;
        public int exposedTurns;
        public int dazedMiss;
        public int guiltyTurns, dawnburnTurns, vengefulTurns;
        public int sparkMarkTurns, smolderingSparkTurns, staggerTurns;
        public int bcRuneTurns, bcKnifeRuneTurns, bcOrbitDefenseShredPct;
        public int duelistDefenseShredPct, duelistBlindStacks;
        public int duelistBlindTurnsThisRound;
        public int suStoneShieldRemaining;
        public readonly List<int> bleeds = new List<int>();
    }

    class EnemyKind
    {
        const int ScalingCutoffLap = 15;

        public readonly int firstLap;
        readonly string name;
        readonly int hp, attack, defense, speed, hits, pierce, regen;
        readonly float defensePerLap;
        public readonly bool nightOnly;
        public readonly int poisonChance, bleedChance;

        public EnemyKind(string name, int hp, int attack, int defense, int speed, float defensePerLap,
            int firstLap, int hits = 1, int pierce = 0, int regen = 0, bool nightOnly = false, int poisonChance = 0, int bleedChance = 0)
        {
            this.name = name;
            this.hp = hp;
            this.attack = attack;
            this.defense = defense;
            this.speed = speed;
            this.defensePerLap = defensePerLap;
            this.firstLap = firstLap;
            this.hits = hits;
            this.pierce = pierce;
            this.regen = regen;
            this.nightOnly = nightOnly; this.poisonChance = poisonChance; this.bleedChance = bleedChance;
        }

        public Enemy Spawn(int lap, double healthScale, double attackScale)
        {
            int health = (int)Math.Round(hp * healthScale);
            double rawDefense = lap < ScalingCutoffLap
                ? defensePerLap * (lap - 1)
                : defensePerLap * ((ScalingCutoffLap - 2) + 0.7 * (lap - (ScalingCutoffLap - 1)));
            return new Enemy
            {
                name = name,
                hp = health,
                maxHp = health,
                attack = (int)Math.Round(attack * attackScale),
                defense = defense + (int)rawDefense,
                speed = speed,
                hits = hits,
                pierce = pierce,
                regen = regen, poisonChance = poisonChance, bleedChance = bleedChance
            };
        }
    }

    public static class Combat
    {
        static readonly EnemyKind[] Kinds =
        {
            new EnemyKind("Goblin", 30, 9, 1, 7, 0.5f, 1),
            new EnemyKind("Brute", 45, 11, 3, 3, 1.5f, 1),
            new EnemyKind("Skeleton", 34, 9, 5, 4, 1f, 2),
            new EnemyKind("Wolf", 26, 6, 0, 9, 0.5f, 2, hits: 2),
            new EnemyKind("Wraith", 32, 10, 2, 6, 0.5f, 3, pierce: 50),
            new EnemyKind("Troll", 60, 10, 2, 2, 1f, 3, regen: 6),
            new EnemyKind("Ogre", 80, 15, 3, 1, 1f, 4),
            new EnemyKind("Dire Wolf", 32, 8, 0, 10, 0.5f, 5, hits: 3, nightOnly: true),
            new EnemyKind("Ghoul", 42, 10, 2, 5, 1f, 5, regen: 5, nightOnly: true),
            new EnemyKind("Banshee", 34, 12, 1, 7, 0.5f, 5, pierce: 50, nightOnly: true),
            new EnemyKind("Spider", 28, 8, 2, 8, 0.5f, 5, nightOnly: true, poisonChance: 35),
            new EnemyKind("Bat", 24, 7, 0, 11, 0.5f, 5, nightOnly: true, bleedChance: 35)
        };

        const int ScalingCutoffLap = 15;

        static double HealthScale(int lap) =>
            lap < ScalingCutoffLap
                ? Math.Pow(1.28, lap - 1)
                : Math.Pow(1.28, ScalingCutoffLap - 2) * Math.Pow(1.14, lap - (ScalingCutoffLap - 1));

        static double AttackScale(int lap) =>
            lap < ScalingCutoffLap
                ? Math.Pow(1.20, lap - 1)
                : Math.Pow(1.20, ScalingCutoffLap - 2) * Math.Pow(1.10, lap - (ScalingCutoffLap - 1));

        public const int BossEvery = 7;
        public const string BossName = "Warlord";

        public static bool IsBossLap(int lap) => lap % BossEvery == 0;

        public static List<Enemy> BossFight(int lap, Random rng)
        {
            var list = new List<Enemy>();
            int roll = rng.Next(100);
            int minions = roll < 55 ? 0 : roll < 90 ? 1 : 2;
            var pool = WeightedPool(lap);
            for (int i = 0; i < minions; i++)
                list.Add(pool[rng.Next(pool.Count)].Spawn(lap, HealthScale(lap), AttackScale(lap)));

            var boss = Kinds[1].Spawn(lap, HealthScale(lap), AttackScale(lap));
            boss.name = BossName;
            boss.boss = true;
            boss.hp = boss.maxHp = (int)Math.Round(boss.maxHp * (2.0 + rng.NextDouble()));
            boss.attack = (int)Math.Round(boss.attack * 1.2);
            list.Add(boss);
            return list;
        }

        public static List<Enemy> RandomEnemies(int lap, Random rng)
        {
            double health = HealthScale(lap);
            double attack = AttackScale(lap);
            int count = rng.Next(1, 3);
            if (lap >= 4 && rng.Next(100) < 35) count = 3;
            if (lap >= 7) count = Math.Max(2, count);

            var pool = WeightedPool(lap);
            var list = new List<Enemy>();
            for (int i = 0; i < count; i++) list.Add(pool[rng.Next(pool.Count)].Spawn(lap, health, attack));
            return list;
        }

        public static List<Enemy> Elite(int lap, Random rng)
        {
            var pool = WorldRules.IsNight(lap)
                ? Kinds.Skip(5).Where(k => k.firstLap <= lap && !k.nightOnly).Concat(Kinds.Where(k => k.nightOnly && k.firstLap <= lap).SelectMany(k => new[] { k, k })).ToList()
                : Kinds.Skip(5).Where(k => k.firstLap <= lap && !k.nightOnly).ToList();
            var elite = pool[rng.Next(pool.Count)].Spawn(lap, HealthScale(lap), AttackScale(lap));
            elite.hp = elite.maxHp = (int)Math.Round(elite.maxHp * 1.8);
            return new List<Enemy> { elite };
        }

        static List<EnemyKind> WeightedPool(int lap)
        {
            bool night = WorldRules.IsNight(lap);
            var pool = new List<EnemyKind>();
            foreach (var kind in Kinds)
            {
                if (kind.firstLap > lap || (kind.nightOnly && !night)) continue;
                pool.Add(kind);
                if (night && kind.nightOnly) pool.Add(kind);
            }
            return pool;
        }

        public static bool Fight(RunData run, List<Enemy> enemies, Random rng, TurnLog log, bool ambush = false)
        {
            if (run.idolBattles > 0)
            {
                run.idolBattles--;
                foreach (var enemy in enemies) enemy.hp = enemy.maxHp = (int)Math.Round(enemy.maxHp * 1.15);
                log.Add($"The idol's curse toughens your enemies. ({run.idolBattles} more)");
            }
            log.enemyCount = enemies.Count;
            foreach (var enemy in enemies) log.enemyNames.Add(enemy.name);
            new Battle(run, enemies, rng, log) { ambush = ambush }.Run();
            return run.hero.hp > 0;
        }
    }

    partial class Battle
    {
        readonly RunData run;
        readonly HeroStats hero;
        readonly List<Enemy> enemies;
        readonly Random rng;
        readonly TurnLog log;

        bool vanishUsed, dodged, mirrorReady, perfectReady, perfectUsed;
        bool night, poisoned, bleeding;
        int vanishDodges, evasionBonus, ghostBonus, round;

        public bool ambush;

        public Battle(RunData run, List<Enemy> enemies, Random rng, TurnLog log)
        {
            this.run = run;
            this.enemies = enemies;
            this.rng = rng;
            this.log = log;
            hero = run.hero;
            shield = 0;
            log.ShieldSource = () => shield;
            log.EnemySource = SnapshotEnemies;
            log.HeroEffectSource = SnapshotHero;
        }

        bool Alive => hero.hp > 0 && enemies.Any(e => e.hp > 0);
        int Skill(string id, int which = 0) => Skills.Value(run, id, which);
        bool Has(string id) => Skills.Level(run, id) > 0;
        bool Chance(int percent) => percent > 0 && rng.Next(100) < percent;
        bool SkillRoll(int percent) => percent > 0 && Chance(percent + HeroPower.SkillProc(run));

        float Area => 1f + HeroPower.AoeDamage(run) / 100f;

        void AddShieldPct(int pct)
        {
            if (pct <= 0) return;
            AddShield(Math.Max(1, pct));
        }

        void AddShieldRaw(int amount, bool fromStoneTotem = false)
        {
            if (amount <= 0 || hero.maxHp <= 0) return;
            int before = shield;
            int pct = Math.Max(1, (int)Math.Round(amount * 100d / hero.maxHp));
            AddShield(pct);
            int gained = Math.Max(0, shield - before);
            if (fromStoneTotem && gained > 0)
            {
                var target = enemies.FirstOrDefault(e => e.hp > 0);
                if (target != null) target.suStoneShieldRemaining += gained;
            }
        }

        int Heal(int amount, bool fromHealingTotem = false)
        {
            if (hero.hp <= 0 || amount <= 0) return 0;
            int before = hero.hp;
            int adjusted = Equipment.Healing(run, amount);
            adjusted = adjusted * (100 + PaladinHealingBonus()) / 100;
            if (bleeding) adjusted = Math.Max(1, adjusted * 75 / 100);
            int overheal = Math.Max(0, adjusted - (hero.maxHp - before));
            hero.hp = Math.Min(hero.maxHp, hero.hp + Math.Max(1, adjusted));
            int restored = hero.hp - before;
            if (restored > 0) log.QueueHeal(true, -1, restored);
            if (adjusted > 0)
            {
                PaladinOnHealed(Math.Max(1, adjusted), restored);
                SpellweaverOnHeal(adjusted, restored);
                SummonerOnHealed(adjusted, restored, overheal, fromHealingTotem);
            }
            return restored;
        }

        void FollowUps()
        {
            if (IsSummoner) return;
            if (SecondHit()) ExtraAttacks(false);
            ExtraAttacks(true);
        }

        bool SecondHit()
        {
            if (IsSummoner || !Alive || !Chance(HeroPower.SecondHit(run))) return false;
            Attack(FirstAlive(), HeroPower.SecondHitDamage / 100f, false, true, "Your off hand hits", preserveCadence: true);
            return true;
        }

        void ExtraAttacks(bool canSecondHit)
        {
            if (IsSummoner) return;
            int chance = HeroPower.ExtraAttack(run) + (IsShadowblade && Has("blood_oath") ? Skill("blood_oath", 1) : 0);
            int count = chance > 100 ? (Chance(chance - 100) ? 2 : 1) : (Chance(chance) ? 1 : 0);
            for (int i = 0; i < count && Alive; i++)
            {
                Attack(FirstAlive(), 1f, false, true, "Extra attack! You hit", preserveCadence: true);
                if (canSecondHit) SecondHit();
            }
        }

        const int EnrageRound = 20, LastRegenRound = 10;
        const int MinimumDamage = 25;
        const int BaseMiss = HeroPower.BaseMiss;

        int FightCrit(Enemy target) => WeakCrit(target) + stacks * Skill(Skills.ManaSurge) + SpellweaverMimicCritBonus() + PalCritBonus() + DuelistCritBonus(target);
        int WeakCrit(Enemy target) =>
            target.hp * 100 < target.maxHp * Skill(Skills.Instinct) ? Skill(Skills.TargetWeakness) : 0;
        int CritChance(Enemy target) => HeroPower.CritChance(run, FightCrit(target));
        float CritPower(Enemy target) => HeroPower.CritPower(run, FightCrit(target)) / 100f;

        void Missed(Enemy target, bool swing = false)
        {
            log.Add($"You miss {target.name}.", new Strike
            {
                heroAttacks = true,
                enemy = enemies.IndexOf(target),
                kind = StrikeKind.Miss,
                popup = "miss"
            });
            if (swing && IsBladeCharmer) BladeCharmerOnMissedSwing(target);
        }

        void Regenerate()
        {
            if (round > LastRegenRound) return;
            foreach (var e in enemies.Where(e => e.hp > 0 && e.regen > 0 && e.hp < e.maxHp && e.guiltyTurns == 0))
            {
                int heal = Math.Max(1, e.maxHp * e.regen / 100);
                if (e.bleeds.Count > 0) heal = heal * (100 - Skill(Skills.VenomousEdge)) / 100;
                heal = Math.Min(heal, e.maxHp - e.hp);
                if (heal <= 0) continue;
                e.hp += heal;
                log.QueueHeal(false, enemies.IndexOf(e), heal);
                log.Add($"{e.name} regenerates {heal}.");
            }
        }

        void HeroDebuffTicks()
        {
            if (poisoned)
            {
                int damage = Math.Max(1, (int)Math.Round(hero.maxHp * 0.03));
                hero.hp = Math.Max(0, hero.hp - damage);
                if (hero.hp <= 0) SpellweaverPhoenixRebirth();
                log.Add($"Poison deals {damage} to you.", new Strike { heroTarget = true, kind = StrikeKind.Tick, popup = $"-{damage} [poison]" });
            }
            if (hero.hp > 0 && bleeding)
            {
                int damage = Math.Max(1, (int)Math.Round(hero.maxHp * 0.05));
                hero.hp = Math.Max(0, hero.hp - damage);
                if (hero.hp <= 0) SpellweaverPhoenixRebirth();
                log.Add($"You bleed for {damage}.", new Strike { heroTarget = true, kind = StrikeKind.Tick, popup = $"-{damage} [bleed]" });
            }
            PalUnbrokenOath();
            DuelistCheckLethal();
            BladeCharmerCheckLethal();
            SummonerCheckLethal();
        }

        public void Run()
        {
            if (night && !ambush) log.Add("Night: enemies act first.");
            CheckVanish();
            SpellweaverStartBattle();
            PaladinStartBattle();
            ShadowStartBattle();
            BladeCharmerStartBattle();
            DuelistStartBattle();
            SummonerStartBattle();
            while (Alive)
            {
                round++;
                log.turn = round;
                if (round == EnrageRound) log.Add("The enemies are enraged!");
                TurnStart();
                SpellweaverRoundStart();
                PaladinRoundStart();
                ShadowRoundStart();
                BladeCharmerRoundStart();
                DuelistRoundStart();
                SummonerRoundStart();
                if (!Alive) break;
                var living = enemies.Where(e => e.hp > 0).ToList();
                bool surprised = (ambush || night) && round == 1;
                foreach (var e in living.Where(e => surprised || e.speed > hero.speed)) EnemyTurn(e);
                if (!Alive) break;

                if (IsSummoner)
                {
                    SummonerHeroAction();
                }
                else
                {
                    if (IsBladeCharmer) BeginBladeCharmerAction();
                    try
                    {
                        float power = mirrorReady ? Skill(Skills.Afterimage, 1) / 100f : 1f;
                        ShadowReleaseEchoes();
                        if (!Alive) break;
                        mirrorReady = false;
                        bool freeCommand = IsBladeCharmer && TryConsumePreActionUnbreakableMirror(FirstAlive());
                        if (!freeCommand)
                        {
                            Attack(FirstAlive(), power, true, true, "You hit");
                            FollowUps();
                            SpellweaverExtraAttack();
                            PaladinAfterHeroSwing();
                            BladeCharmerAfterHeroSwing();
                        }
                    }
                    finally
                    {
                        if (IsBladeCharmer) EndBladeCharmerAction();
                    }
                }

                if (IsSummoner && Alive) SummonerPhase();
                foreach (var e in living.Where(e => !surprised && e.speed <= hero.speed)) EnemyTurn(e);
                if (hero.hp > 0) DamageOverTime();
                if (hero.hp > 0) Regenerate();
                if (hero.hp > 0) ShadowEndRound();
                if (hero.hp > 0) BladeCharmerEndRound();
                SpellweaverRoundEnd();
                PaladinRoundEnd();
                DuelistRoundEnd();
                SummonerRoundEnd();
            }
            log.FlushHeals();
            SpellweaverEndBattle();
            BladeCharmerEndBattle();
            DuelistEndBattle();
            SummonerEndBattle();
            EndBattle();
        }

        void Counter(Enemy enemy, float power)
        {
            if (IsSummoner) return;
            log.countering = true;
            int before = enemy.hp;
            Attack(enemy, power, false, false, "You counter", preserveCadence: true);
            int dealt = Math.Max(0, before - enemy.hp);
            if (dealt > 0 && IsShadowblade && Has("acrobatic_assault"))
            {
                foreach (var other in enemies.Where(e => e != enemy && e.hp > 0).ToList())
                    Damage(other, Math.Max(1, dealt * Skill("acrobatic_assault") / 100),
                        n => $"Acrobatic Assault hits {other.name} for {n}.", StrikeKind.Hit, true);
            }
            log.countering = false;
        }

        void Attack(Enemy target, float power, bool firstAttack, bool swing, string verb, bool preserveCadence = false)
        {
            if (target == null || target.hp <= 0) target = FirstAlive();
            if (target == null || hero.hp <= 0) return;

            bool prevDaggerPrimary = bcResolvingDaggerHailPrimary;
            bool prevGreataxePrimary = bcResolvingGreataxePrimary;
            string prevSourceTag = bcDamageSourceTag;
            bool primarySwing = IsBladeCharmer && swing && firstAttack &&
                !bcResolvingEncore && !bcResolvingFinalEncore;
            bcResolvingDaggerHailPrimary = primarySwing && bcCadenceStep == 0;
            bcResolvingGreataxePrimary = primarySwing && bcCadenceStep == 1;
            if (bcResolvingDaggerHailPrimary) bcDamageSourceTag = "dagger_hail";

            float bonus = 1f;
            bool silent = false;
            if (dodged)
            {
                bonus += Skill(Skills.ShadowStep) / 100f;
                silent = Has(Skills.SilentStrike);
                dodged = false;
            }
            if (vanishDodges > 0) bonus += Skill(Skills.EvasionBurst) / 100f;

            bool canMiss = true;
            ShadowBeforeAttack(target, ref power, ref canMiss, firstAttack, swing);
            PalSwing pal = IsPaladin ? new PalSwing() : null;
            if (pal != null) PalBeforeAttack(target, swing, pal, ref canMiss, ref bonus);
            DuelistBeforeAttack(target, firstAttack, swing, ref power, ref canMiss, ref bonus);
            BladeCharmerBeforeAttack(target, firstAttack, swing, preserveCadence, ref power, ref bonus);

            if (canMiss && !bcResolvingFinalEncore && Chance(BaseMiss))
            {
                Missed(target, swing);
                if (swing) GainStacks(Has(Skills.ArcaneMastery) ? 2 : 1);
                bcResolvingDaggerHailPrimary = prevDaggerPrimary;
                bcResolvingGreataxePrimary = prevGreataxePrimary;
                bcDamageSourceTag = prevSourceTag;
                return;
            }

            bool paladin = pal != null;
            bool smite = false, judgment = false;
            if (pal != null)
            {
                PalResolveSwing(target, swing, pal, ref power);
                smite = pal.smite;
                judgment = pal.judgment;
            }

            bool weakened = target.hp * 100 < target.maxHp * Skill(Skills.Instinct);
            if (weakened) bonus += Skill(Skills.Instinct, 1) / 100f;

            int defense = ShadowDefense(target);
            if (pal != null && pal.defenseIgnore > 0) defense = defense * (100 - pal.defenseIgnore) / 100;
            bool forcedCrit = DuelistForcedCrit(target, swing, ref power);
            bool isCrit = false;

            string note = "";
            bool canBackstab = firstAttack || (Has("twin_fang") && !firstAttack && !log.countering);
            int backstabChance = Skill(Skills.Backstab) + WeakCrit(target) -
                (Has("twin_fang") && !firstAttack && !log.countering ? Skill("twin_fang") : 0);
            bool backstab = Has(Skills.Backstab) && canBackstab && Chance(backstabChance);

            if (backstab)
            {
                int crit = Has(Skills.ShadowPiercer) ? Skill(Skills.ShadowPiercer) : Skill(Skills.Backstab, 1);
                power *= (crit + HeroPower.CritOverflow(run, FightCrit(target))) / 100f;
                if (Has(Skills.Precision)) defense = 0;
                note = " (Backstab crit)";
                isCrit = true;
            }
            else if (forcedCrit || BladeCharmerForcedCrit(swing, ref power, ref note) ||
                (pal != null && pal.forcedCrit) || (Has("blindspot") && target.blinded) ||
                Chance(Math.Min(100, CritChance(target) + BladeCharmerWeaponCritBonus(swing) +
                    (Has("graceful_lethality") ? Math.Min(Skill("graceful_lethality", 1),
                        Math.Max(0, HeroPower.Dodge(run, evasionBonus + ghostBonus +
                            (hero.hp * 2 < hero.maxHp ? Skill(Skills.PhantomForm) : 0)) - Skill("graceful_lethality"))) : 0) +
                    (sbContractCritTurns > 0 ? 20 : 0) +
                    (sbVanishingCrit ? 100 : 0) +
                    (Has("vanishing_act") && vanishDodges > 0 ? Skill("vanishing_act") : 0) +
                    sbDeathIncarnateStacks * Skill("death_incarnate") + sbMomentum * Skill("momentum", 2))))
            {
                if (!forcedCrit)
                    power *= CritPower(target) * (Has("blindspot") && target.blinded ? (1f + Skill("blindspot") / 100f) : 1f);
                note = " (Crit)";
                isCrit = true;
            }

            defense = BladeCharmerAdjustDefense(target, defense, swing, isCrit);
            defense = DuelistAdjustDefense(target, defense, isCrit);

            if (Has("deaths_encore") && isCrit && target.boss &&
                target.hp * 100 < target.maxHp * 15)
                power *= 1f + Skill("deaths_encore") / 100f;

            bool overcharged = swing && Proc(OverchargeChance(), false);
            if (overcharged)
            {
                power *= 2f + Skill(Skills.CriticalOverload) / 100f;
                note += " (Overcharge)";
            }

            if (smite) note += " (Smite)";
            if (judgment) note += " (Judgment)";
            float bcMult = BladeCharmerAttackMultiplier(target, swing, isCrit,
                includeRune: bcResolvingDaggerHailPrimary || bcResolvingGreataxePrimary,
                includeKnifeRune: bcResolvingDaggerHailPrimary);
            if (IsBladeCharmer) bcLastAttackMultiplier = bcMult;
            power *= SpellweaverAttackMultiplier() * bcMult * DuelistAttackMultiplier(target, swing, isCrit);
            int raw = Math.Max(1, (int)Math.Round(Math.Max(1, hero.attack + (pal != null ? pal.preDefense : 0) - defense) * power * bonus))
                + (pal != null ? pal.postDamage : 0);
            int targetHpBefore = target.hp;
            int hit = Damage(target, raw, n => $"{verb} {target.name} for {n}{note}.", StrikeKind.Hit,
                crit: isCrit, fromHeroAttack: true);
            if (IsShadowblade && Has("death_incarnate") && !target.boss && target.hp <= 0 &&
                targetHpBefore * 100 <= target.maxHp * 25)
                ShadowExecutionReward();
            sbVanishingCrit = false;
            ShadowAfterLandedAttack(target, isCrit, backstab, log.countering, hit);
            SpellweaverAfterLandedAttack(target, hit, overcharged);
            BladeCharmerAfterLandedAttack(target, swing, preserveCadence, isCrit, hit, targetHpBefore);
            DuelistAfterLandedAttack(target, swing, isCrit, hit, targetHpBefore);
            if (swing && Alive && Chance(HeroPower.Cleave(run))) Cleave(target, power * bonus);
            if (overcharged && Has(Skills.PowerSurge)) GainStacks(1);
            if (smite) AddShield(Math.Max(1, Skill(Skills.CrusaderSmite, 2)));
            if (pal != null) PalAfterLanded(target, pal, swing, isCrit);
            if (paladin && swing && Has(Skills.DevoutStrike))
            {
                int required = Math.Max(1, Skill(Skills.DevoutStrike) - Skill(Skills.Fervor));
                if (paladinAttackCount % required == 0)
                {
                    int restored = Heal(hero.maxHp * (Skill(Skills.DevoutStrike, 1) + Skill(Skills.BlessedVigor)) / 100);
                    if (restored > 0) log.Add($"Devout Strike heals you for {restored}.");
                }
            }

            if (silent && target.hp > 0)
            {
                target.dazedMiss = Math.Max(target.dazedMiss, Skill(Skills.SilentStrike));
                log.Add($"{target.name} is dazed: its next attack is more likely to miss.");
            }

            if (target.hp > 0 && SkillRoll(Skill(Skills.Opportunity))) Bleed(target);

            if (target.hp > 0 && SkillRoll(Skill(Skills.Poison)))
            {
                bool stacking = Has(Skills.ToxicMastery) && target.poisonTurns > 0;
                target.poisonStacks = stacking ? target.poisonStacks + 1 : 1;
                target.poisonTurns = Skill(Skills.Poison, 2);
                log.Add(target.poisonStacks > 1
                    ? $"{target.name} is poisoned (x{target.poisonStacks})."
                    : $"{target.name} is poisoned.");
            }

            if (Alive && SkillRoll(Skill(Skills.Smoke)))
            {
                foreach (var e in enemies) e.blinded = e.hp > 0;
                log.Add("Smoke Bomb! Enemies are blinded.");
                ShadowSmokeEffects();
            }

            if (swing) CastSpells(target, hit, raw);
            bcResolvingDaggerHailPrimary = prevDaggerPrimary;
            bcResolvingGreataxePrimary = prevGreataxePrimary;
            bcDamageSourceTag = prevSourceTag;
        }

        void Cleave(Enemy target, float power)
        {
            float share = power * HeroPower.CleaveDamage / 100f * Area;
            foreach (var other in enemies.Where(e => e != target && e.hp > 0).ToList())
            {
                int amount = Math.Max(1, (int)Math.Round(Math.Max(1, hero.attack - ShadowDefense(other)) * share));
                Damage(other, amount, n => $"Cleave hits {other.name} for {n}.", StrikeKind.Hit, true);
            }
        }

        void OverTime(Enemy target, float amount, Func<int, string> line, string tag)
        {
            amount *= 1f + HeroPower.DotDamage(run) / 100f;
            bool crit = HeroPower.DotCrit(run) && Chance(CritChance(target));
            if (crit) amount *= CritPower(target);
            Damage(target, Math.Max(1, (int)Math.Round(amount)), n => line(n) + (crit ? " (Crit)" : ""),
                StrikeKind.Tick, crit: crit, tag: tag);
        }

        void Bleed(Enemy target)
        {
            int limit = Math.Max(2, Skills.Level(run, Skills.Opportunity) + 1);
            if (target.bleeds.Count >= limit)
            {
                if (Has("exsanguinate") && !sbResolvingRupture)
                {
                    float rupturePower = hero.attack * Skill("exsanguinate") / 100f;
                    bool ruptureCrit = HeroPower.SkillCrit(run) && Chance(CritChance(target));
                    if (ruptureCrit) rupturePower *= CritPower(target);
                    int rupture = Math.Max(1, (int)Math.Round(rupturePower));
                    sbResolvingRupture = true;
                    Damage(target, rupture, n => $"Exsanguinate ruptures {target.name} for {n}." + (ruptureCrit ? " (Crit)" : ""),
                        StrikeKind.Hit, true, crit: ruptureCrit, tag: "rupture");
                    if (Has("crimson_tide"))
                    {
                        Enemy nearest = enemies.Where(e => e != target && e.hp > 0).OrderBy(e => Math.Abs(enemies.IndexOf(e) - enemies.IndexOf(target))).FirstOrDefault();
                        if (nearest != null) Bleed(nearest);
                    }
                    sbResolvingRupture = false;
                }
                target.bleeds.RemoveAt(0);
            }
            target.bleeds.Add(3);
            log.Add($"{target.name} bleeds (x{target.bleeds.Count}).");
        }

        void DamageOverTime()
        {
            foreach (var e in enemies)
            {
                if (e.hp > 0 && e.bleeds.Count > 0)
                {
                    for (int i = 0; i < e.bleeds.Count; i++) e.bleeds[i]--;
                    e.bleeds.RemoveAll(turns => turns <= 0);
                    ShadowDotTick(e, true);
                }
                if (e.hp > 0 && e.burnTurns > 0)
                {
                    int burn = Math.Max(1, e.maxHp * Skills.Find(Skills.Inferno).first[0] / 100);
                    burn = (int)Math.Round(burn * SpellweaverBurnMultiplier());
                    OverTime(e, burn, n => $"{e.name} burns for {n}.", "burn");
                    if (e.hp > 0) e.burnTurns--;
                }
                if (e.hp > 0 && e.dawnburnTurns > 0) PalDawnburnTick(e);
                if (e.hp > 0 && e.poisonTurns > 0) ShadowPoisonTick(e);
                if (e.hp > 0 && e.frostbiteTurns > 0)
                {
                    float frost = hero.attack * Skill(Skills.FrostNova, 2) / 100f;
                    OverTime(e, Math.Max(1f, frost), n => $"{e.name} takes {n} frostbite damage.", "frostbite");
                }
                if (e.frostbiteTurns > 0) e.frostbiteTurns--;
                if (e.batteredTurns > 0 && --e.batteredTurns == 0) e.batteredPercent = 0;
                if (e.exposedTurns > 0) e.exposedTurns--;
                if (e.sparkMarkTurns > 0) e.sparkMarkTurns--;
                if (e.smolderingSparkTurns > 0) e.smolderingSparkTurns--;
                if (e.bcRuneTurns > 0) e.bcRuneTurns--;
                if (e.bcKnifeRuneTurns > 0) e.bcKnifeRuneTurns--;
            }
        }

        int Damage(Enemy target, int amount, Func<int, string> line, StrikeKind kind, bool splash = false,
            bool crit = false, string tag = null, bool fromHeroAttack = false)
        {
            bool wasPoisoned = target.poisonTurns > 0;
            int oldBleeds = target.bleeds.Count;
            float taken = SpellweaverIncomingDamageMultiplier(target, kind);
            if (target.poisonTurns > 0) taken += Skill(Skills.CorrosiveVenom) / 100f;
            if (IsShadowblade && Has("marked_for_death") && enemies.IndexOf(target) == sbMarkedEnemy) taken += Skill("marked_for_death") / 100f;
            if (target.blinded) taken += Skill(Skills.SmokeMastery) / 100f;
            if (target.guiltyTurns > 0) taken += Skill(Skills.GuiltyVerdict, 1) / 100f;
            if (target.silenced && Has(Skills.VerdictOfTheJust)) taken += Skill(Skills.VerdictOfTheJust, 2) / 100f;
            if (target.exposedTurns > 0) taken += JudgmentExposedPercent / 100f;
            if (target.frozen > 0) taken += Skill(Skills.Permafrost) / 100f;
            taken *= 1f + stacks * Skill(Skills.Buildup) / 100f;
            if (IsShadowblade && Has("perfect_form") && kind != StrikeKind.Tick &&
                sbMomentum >= Skill("perfect_form") && target.hp * 2 < target.maxHp)
                taken *= 1f + Skill("perfect_form", 1) / 100f;
            if (IsDuelist && target.staggerTurns > 0 && Has(Skills.RuthlessDisarm))
                taken *= 1f + Skill(Skills.RuthlessDisarm, 1) / 100f;
            if (IsDuelist && target.staggerTurns > 0 && Has(Skills.RelentlessPursuit))
                taken *= 1f + Skill(Skills.RelentlessPursuit) / 100f;

            int before = amount;
            amount = (int)Math.Round(amount * taken);
            if (Has(Skills.VampiricTouch)) Restore(Skill(Skills.VampiricTouch));

            int dealt = Math.Min(amount, target.hp);
            target.hp = Math.Max(0, target.hp - amount);
            if (kind == StrikeKind.Hit && !IsSummoner)
                Heal(dealt * Math.Min(HeroPower.MaxLifesteal, HeroPower.Lifesteal(run) + (IsShadowblade && Has("blood_oath") ? Skill("blood_oath", 2) : 0)) / 100);
            log.Add(line(amount), new Strike
            {
                heroAttacks = true,
                enemy = enemies.IndexOf(target),
                defeated = target.hp <= 0,
                kind = kind,
                crit = crit,
                popup = tag == null ? $"-{amount}" : $"-{amount} [{tag}]"
            });

            if (IsShadowblade && Has("assassins_contract") && !sbContractCompleted &&
                target.boss && enemies.IndexOf(target) == sbContractEnemy &&
                target.hp * 100 < target.maxHp * Skill("assassins_contract"))
            {
                sbContractBossTriggered = true;
                ShadowCompleteContract();
            }
            if (IsShadowblade && Has("perfect_form") && crit && kind != StrikeKind.Tick && target.hp > 0)
            {
                for (int i = 0; i < target.bleeds.Count; i++) target.bleeds[i] += Skill("perfect_form", 2);
                if (target.poisonTurns > 0) target.poisonTurns += Skill("perfect_form", 2);
            }
            if (kind == StrikeKind.Tick && (tag == "bleed" || tag == "poison")) ShadowOnDotDamage(target, dealt, true);
            if (IsShadowblade && Has("reapers_due") && !sbReaperArmed && !sbReaperConsumed &&
                target.hp > 0 && target.hp * 100 < target.maxHp * Skill("reapers_due"))
            {
                sbReaperArmed = true;
                sbReaperEnemy = enemies.IndexOf(target);
                target.shadowMarked = true;
                log.Add($"{target.name} is marked by Reaper's Due.");
            }
            if (target.hp <= 0 && IsShadowblade && kind == StrikeKind.Hit &&
                sbReaperArmed && !sbReaperConsumed && enemies.IndexOf(target) == sbReaperEnemy)
            {
                sbReaperArmed = false;
                sbReaperConsumed = true;
                target.shadowMarked = false;
            }
            if (target.hp <= 0) ShadowOnEnemyDeath(target, wasPoisoned, oldBleeds);
            if (target.hp <= 0) SpellweaverOnEnemyDeath(target);
            if (target.hp <= 0) PalOnEnemyDeath(target);
            if (target.hp <= 0) SummonerOnEnemyDeath(target, fromHeroAttack);
            if (target.hp <= 0) BladeCharmerOnEnemyDeath(target);
            if (target.hp <= 0) DuelistOnEnemyDeath(target);
            if (target.hp <= 0) FrostNova();
            if (!splash && target.hp <= 0 && Has(Skills.DeathMark))
                DeathMark(kind == StrikeKind.Hit ? before : hero.attack);
            return amount;
        }

        void DeathMark(int blow)
        {
            var others = enemies.Where(e => e.hp > 0).ToList();
            if (others.Count == 0) return;

            var first = others[rng.Next(others.Count)];
            others.Remove(first);
            int extra = Math.Max(1, Math.Min(blow, (int)(hero.attack * Skill(Skills.DeathMark) / 100f * Area)));
            Damage(first, extra, n => $"Death Mark hits {first.name} for {n}.", StrikeKind.Hit, true);
            if (first.hp > 0 && Has(Skills.ChainAssassination)) Bleed(first);

            if (others.Count == 0 || !Has(Skills.CascadingDeath)) return;
            var second = others[rng.Next(others.Count)];
            int chained = Math.Max(1, extra * Skill(Skills.CascadingDeath) / 100);
            Damage(second, chained, n => $"Cascading Death hits {second.name} for {n}.", StrikeKind.Hit, true);
        }

        static void LostTurn(Enemy enemy)
        {
            if (enemy.boss) enemy.immune = 2;
        }

        static bool CanStop(Enemy enemy) =>
            !enemy.boss || (enemy.immune == 0 && enemy.frozen == 0 && !enemy.silenced);

        void EnemyTurn(Enemy enemy)
        {
            ShadowEnemyTurnStart(enemy);
            if (enemy.hp <= 0 || hero.hp <= 0) return;
            if (SpellweaverEnemySkip(enemy)) return;

            if (enemy.staggerTurns > 0)
            {
                enemy.staggerTurns--;
                log.Add($"{enemy.name} is staggered and skips its attack.");
                if (enemy.staggerTurns == 0) DuelistOnStaggerExpired(enemy);
                LostTurn(enemy);
                return;
            }

            if (enemy.frozen > 0)
            {
                enemy.frozen--;
                log.Add($"{enemy.name} is frozen.");
                if (enemy.frozen == 0) { LostTurn(enemy); SpellweaverOnControlEnd(enemy); }
                return;
            }

            if (enemy.silenced)
            {
                if (enemy.swControlSilenceTurns > 0) enemy.swControlSilenceTurns--;
                else { enemy.silenced = false; SpellweaverOnControlEnd(enemy); }
                enemy.blinded = false;
                log.Add($"{enemy.name} can't respond.");
                LostTurn(enemy);
                return;
            }

            if (enemy.immune > 0) enemy.immune--;

            enemy.braced = false;
            bool blind = enemy.blinded;
            enemy.blinded = false;
            if (blind) enemy.duelistBlindTurnsThisRound++;
            int extraMiss = enemy.dazedMiss + (enemy.frostbiteTurns > 0 ? FrostbiteMissBonus : 0);
            enemy.dazedMiss = 0;
            bcEnemyTurnId++;
            bcCurrentEnemyTurnId = bcEnemyTurnId;
            bcInEnemyTurn = true;
            try
            {
                for (int hit = 0; hit < enemy.hits && enemy.hp > 0 && hero.hp > 0; hit++)
                    EnemyHit(enemy, blind, extraMiss);
            }
            finally
            {
                bcInEnemyTurn = false;
            }
        }

        void EnemyHit(Enemy enemy, bool blind, int extraMiss = 0)
        {
            int index = enemies.IndexOf(enemy);
            var miss = new Strike { enemy = index, kind = StrikeKind.Miss };

            if (Chance(Math.Min(100, (blind ? 50 : BaseMiss) + extraMiss)))
            {
                miss.popup = "miss";
                log.Add(blind ? $"{enemy.name} is blinded and misses." : $"{enemy.name} misses you.", miss);
                ShadowEnemyMiss(enemy, blind);
                DuelistOnEnemyMiss(enemy, blind);
                return;
            }

            bool perfect = perfectReady;
            bool vanishing = !perfect && vanishDodges > 0;
            int chance = evasionBonus + ghostBonus;
            if (hero.hp * 2 < hero.maxHp) chance += Skill(Skills.PhantomForm);

            if (perfect || vanishing || Chance(HeroPower.Dodge(run, chance)))
            {
                miss.popup = "dodge";
                log.Add(perfect ? $"Perfect Dodge against {enemy.name}!" : $"You dodge {enemy.name}.", miss);
                perfectReady = false;
                Dodged(enemy, perfect, vanishing);
                return;
            }

            if (DuelistTryParry(enemy, miss)) return;

            if (!IsSummoner && Chance(HeroPower.Parry(run)))
            {
                miss.popup = "parry";
                log.Add($"You parry {enemy.name}.", miss);
                Counter(enemy, HeroPower.ParryRiposte / 100f);
                return;
            }

            double power = enemy.attack * (enemy.manaBurnTurns > 0 ? (100 - Skill(Skills.ManaBurn, 2)) / 100d : 1d);
            if (enemy.chilledTurns > 0) power *= 1d - SpellweaverChilledDamageReduction() / 100d;
            if (enemy.smolderingSparkTurns > 0) power *= 1d - Skill(Skills.SmolderingSpark) / 100d;
            if (enemy.batteredTurns > 0) power *= 1d - enemy.batteredPercent / 100d;
            if (enemy.hypothermiaTurns > 0) power *= 1d - Skill(Skills.Hypothermia) / 100d;
            if (IsDuelist && enemy.boss == false && enemy.duelistBlindTurnsThisRound > 0 && Has(Skills.Heartseeker))
                power *= 1d - Skill(Skills.Heartseeker, 1) / 100d;
            if (round >= EnrageRound) power *= 1 + 0.15 * (round - EnrageRound + 1);
            int defense = HeroDefense() * (100 - enemy.pierce) / 100;
            if (poisoned) defense = defense * 90 / 100;
            if (Has("withering_miasma") && enemy.poisonTurns > 0)
                power *= 1d - Math.Min(Skill("withering_miasma") * enemy.poisonStacks, Skill("withering_miasma", 1)) / 100d;
            int floor = Math.Max(1, (int)(power * MinimumDamage / 100));
            int taken = Math.Max(floor, (int)power - defense);
            bool crit = Chance(HeroPower.BaseCrit);
            if (crit) taken = (int)Math.Round(taken * (HeroPower.CritDamage / 100f));
            string deflected = "";
            if (Chance(HeroPower.Block(run)))
            {
                taken = taken * (100 - HeroPower.BlockCut) / 100;
                deflected = " (blocked)";
            }
            else if (Chance(HeroPower.Deflect(run)))
            {
                taken = taken * (100 - HeroPower.DeflectAmount(run)) / 100;
                deflected = " (deflected)";
            }
            taken = Math.Max(1, taken * (100 - HeroPower.DamageReduction(run)) / 100);
            int shieldBefore = shield;
            int paladinReduction = shield > 0 && IsPaladin
                ? Skill(Skills.AegisFaith) + Skill(Skills.Steadfast) + Skill(Skills.FaithfulAegis) : 0;
            if (paladinReduction > 0)
                taken = Math.Max(1, taken * (100 - Math.Min(27, paladinReduction)) / 100);
            taken = PaladinIncomingDamage(taken);
            taken = BladeCharmerIncomingDamage(enemy, taken);
            taken = DuelistIncomingDamage(taken);
            taken = SummonerIncomingDamage(taken);

            int shieldShare = taken * 75 / 100;
            int healthShare = taken - shieldShare;
            int absorbed = Math.Min(shield, shieldShare);
            shield -= absorbed;
            int healthDamage = healthShare + (shieldShare - absorbed);
            hero.hp = Math.Max(0, hero.hp - healthDamage);
            if (healthDamage > 0) swNoHealthDamage = false;
            if (absorbed > 0)
            {
                SpellweaverOnShieldAbsorbed(enemy, absorbed);
                SummonerOnShieldAbsorbed(enemy, absorbed, shieldBefore, shield);
            }
            bool phoenixReborn = hero.hp <= 0 && SpellweaverPhoenixRebirth();
            PalUnbrokenOath();
            bool duelistSaved = hero.hp <= 0 && DuelistCheckLethal();
            bool bcSaved = hero.hp <= 0 && BladeCharmerCheckLethal();
            bool summonerSaved = hero.hp <= 0 && SummonerCheckLethal();
            string absorbedText = absorbed > 0 ? $" (shield absorbed {absorbed})" : "";
            string verb = crit ? "crits" : "hits";
            log.Add($"{enemy.name} {verb} you for {healthDamage}{deflected}{absorbedText}.",
                new Strike
                {
                    enemy = index,
                    defeated = hero.hp <= 0,
                    crit = crit,
                    popup = healthDamage > 0 ? $"-{healthDamage}" : "blocked"
                });
            if (hero.hp > 0)
            {
                PaladinAfterEnemyHit(enemy, absorbed, shieldBefore, healthDamage);
                DuelistAfterEnemyHit(enemy, healthDamage);
                SummonerAfterEnemyHit(enemy, healthDamage);
            }
            if (hero.hp > 0 && !phoenixReborn && !duelistSaved && !bcSaved && !summonerSaved && enemy.poisonChance > 0 && !poisoned && Chance(enemy.poisonChance))
            { poisoned = true; log.Add($"{enemy.name} poisons you. Defense reduced by 10%."); }
            if (hero.hp > 0 && !phoenixReborn && !duelistSaved && !bcSaved && !summonerSaved && enemy.bleedChance > 0 && !bleeding && Chance(enemy.bleedChance))
            { bleeding = true; log.Add($"{enemy.name} makes you bleed. Healing reduced by 25%."); }
            CheckVanish();

            int thorns = HeroPower.Thorns(run);
            if (hero.hp > 0 && enemy.hp > 0 && thorns > 0)
                Damage(enemy, Math.Max(1, enemy.attack * thorns / 100),
                    n => $"Thorns hit {enemy.name} for {n}.", StrikeKind.Tick, tag: "thorns");

            if (!IsSummoner && hero.hp > 0 && enemy.hp > 0 && Chance(HeroPower.Counter(run)))
                Counter(enemy, HeroPower.CounterDamage / 100f);
        }

        void Dodged(Enemy enemy, bool perfect, bool vanishing)
        {
            dodged = true;
            ShadowOnDodge(enemy);

            int cap = Skill(Skills.Evasion, 1);
            evasionBonus = Math.Min(cap, evasionBonus + Skill(Skills.Evasion));
            if (Has(Skills.PerfectDodge) && !perfectUsed && evasionBonus >= cap)
            {
                perfectUsed = true;
                perfectReady = true;
            }
            if (vanishing) ghostBonus += Skill(Skills.GhostStep);

            if (!IsSummoner && enemy.hp > 0 && perfect)
                Counter(enemy, Skill(Skills.PerfectDodge) / 100f);
            else if (!IsSummoner && enemy.hp > 0 && Has(Skills.Afterimage))
            {
                Counter(enemy, Skill(Skills.Afterimage, 1) / 100f);
                mirrorReady = Has(Skills.MirrorStrike);
            }

            if (vanishing) vanishDodges--;
        }

        void CheckVanish()
        {
            if (vanishUsed || hero.hp <= 0 || !Has(Skills.Vanish)) return;
            if (hero.hp * 100 >= hero.maxHp * Skill(Skills.Vanish)) return;

            vanishUsed = true;
            vanishDodges = Skill(Skills.Vanish, 1);
            log.Add("You Vanish!");
            ShadowOnVanish();
        }
    }
}