using System;
using System.Collections.Generic;

namespace RogueBoard
{
    // Tick is damage over time, Miss is a dodged or blinded attack.
    public enum StrikeKind { Hit, Tick, Miss }

    // One attack in a fight, so the screen can act it out.
    public class Strike
    {
        public bool heroAttacks;
        public bool heroTarget;
        public int enemy;       // which enemy is attacking or being hit
        public bool defeated;   // whether the target went down
        public StrikeKind kind;
        public bool crit;
        public int turn;        // combat round, filled in by the log
        public bool counter;    // the hero hitting back during an enemy attack, also filled in
        public string popup;    // "-12", "-4 [poison]", "miss" or "dodge", floated over the target
        public string blade;    // the conjured weapon (BladeVisual) that makes this hit; null for the hero's own attacks
    }

    public struct HealFx
    {
        public bool hero;
        public int enemy;
        public int amount;
    }

    public struct HudSnapshot
    {
        public int lap, gold, level, attack, defense;
    }

    // Each message remembers what the stats display should say at that moment.
    public class TurnLog
    {
        public readonly List<string> lines = new List<string>();
        public readonly List<HudSnapshot> huds = new List<HudSnapshot>();
        public readonly List<int> hp = new List<int>();
        public readonly List<int> maxHp = new List<int>();
        public readonly List<int> shield = new List<int>();
        public readonly List<Strike> strikes = new List<Strike>();   // null if not an attack
        public readonly List<List<HealFx>> heals = new List<List<HealFx>>();
        readonly List<HealFx> pendingHeals = new List<HealFx>();
        public Func<int> ShieldSource;
        public Func<List<CombatantSnapshot>> EnemySource;     // what each enemy looks like right now
        public Func<List<ActiveEffect>> HeroEffectSource;     // the hero's buffs and debuffs right now
        // One entry per line, like hp and huds. Empty outside a fight.
        public readonly List<List<CombatantSnapshot>> enemies = new List<List<CombatantSnapshot>>();
        public readonly List<List<ActiveEffect>> heroEffects = new List<List<ActiveEffect>>();
        public readonly List<int> level = new List<int>();
        public readonly List<int> xp = new List<int>();
        // Blade Charmer: how many conjured blades are orbiting the hero at each line. Empty otherwise.
        public readonly List<int> blades = new List<int>();
        public Func<int> BladeSource;
        public int turn;         // current combat round
        public bool countering;  // strikes added now are counter-attacks
        public bool boss;        // this move ends in a boss fight
        public bool night;       // visual variant for the battle currently being shown
        public int enemyCount;   // 0 when this move has no fight
        public readonly List<string> enemyNames = new List<string>();
        readonly RunData run;

        public TurnLog(RunData run) { this.run = run; }

        public void QueueHeal(bool hero, int enemy, int amount)
        {
            if (amount <= 0) return;
            pendingHeals.Add(new HealFx { hero = hero, enemy = enemy, amount = amount });
        }

        public void Add(string line, Strike strike = null)
        {
            if (strike != null) { strike.turn = turn; strike.counter = countering; }
            strikes.Add(strike);
            lines.Add(line);
            huds.Add(Hud(run));
            hp.Add(run.hero.hp);
            maxHp.Add(run.hero.maxHp);
            shield.Add(ShieldSource?.Invoke() ?? 0);
            enemies.Add(EnemySource?.Invoke() ?? new List<CombatantSnapshot>());
            heroEffects.Add(HeroEffectSource?.Invoke() ?? new List<ActiveEffect>());
            heals.Add(new List<HealFx>(pendingHeals));
            pendingHeals.Clear();
            level.Add(run.level);
            xp.Add(run.xp);
            blades.Add(BladeSource?.Invoke() ?? 0);
        }

        // Attach an unexpected trailing heal to the last real message; never synthesize a line.
        public void FlushHeals()
        {
            if (pendingHeals.Count > 0 && heals.Count > 0)
                heals[heals.Count - 1].AddRange(pendingHeals);
            pendingHeals.Clear();
        }

        public static HudSnapshot Hud(RunData run)
        {
            var h = run.hero;
            return new HudSnapshot { lap = run.lap, gold = run.gold, level = run.level,
                attack = h.attack, defense = h.defense };
        }
    }
}
