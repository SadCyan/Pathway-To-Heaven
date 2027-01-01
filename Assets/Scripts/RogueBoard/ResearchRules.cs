using System;
using System.Collections.Generic;

namespace RogueBoard
{
    public sealed class ResearchCompletion
    {
        public string id;
        public int newLevel;
    }

    public static class ResearchRules
    {
        public const int SlotCount = 5;
        public const int StatHp = 0;
        public const int StatAtk = 1;
        public const int StatDef = 2;

        static readonly int[] SlotUnlockLaps = { 7, 21, 77, 144, 350 };

        public static int SlotUnlockLap(int slot) =>
            slot >= 0 && slot < SlotUnlockLaps.Length ? SlotUnlockLaps[slot] : int.MaxValue;

        public static int UnlockedSlotCount(MetaData meta)
        {
            int best = meta?.bestLap ?? 0;
            int count = 0;
            for (int i = 0; i < SlotUnlockLaps.Length; i++)
                if (best >= SlotUnlockLaps[i]) count++;
            return count;
        }

        public static void Normalize(MetaData meta, RunData run)
        {
            if (meta == null) return;
            if (meta.research == null) meta.research = new List<ResearchRecord>();

            foreach (var def in ResearchCatalog.All)
            {
                var rec = Record(meta, def.id);
                if (rec.level < 0) rec.level = 0;
                if (rec.level > def.maxLevel) rec.level = def.maxLevel;
                int maxBase = BaseSeconds(def, Math.Min(def.maxLevel, rec.level + 1));
                if (rec.progressBaseSeconds < 0) rec.progressBaseSeconds = 0;
                if (rec.progressBaseSeconds > maxBase) rec.progressBaseSeconds = maxBase;
                if (rec.level >= def.maxLevel) rec.freeResume = false;
            }

            if (meta.researchSlots == null || meta.researchSlots.Length != SlotCount)
            {
                var fixedSlots = new ResearchSlot[SlotCount];
                for (int i = 0; i < SlotCount; i++)
                    fixedSlots[i] = (meta.researchSlots != null && i < meta.researchSlots.Length && meta.researchSlots[i] != null)
                        ? meta.researchSlots[i]
                        : new ResearchSlot();
                meta.researchSlots = fixedSlots;
            }

            for (int i = 0; i < SlotCount; i++)
            {
                var slot = meta.researchSlots[i] ?? (meta.researchSlots[i] = new ResearchSlot());
                if (string.IsNullOrEmpty(slot.id))
                {
                    slot.id = "";
                    slot.startUtcTicks = 0;
                    slot.endUtcTicks = 0;
                    slot.baseRemainingAtStart = 0;
                    continue;
                }

                var def = ResearchCatalog.Find(slot.id);
                var rec = Record(meta, slot.id);
                bool invalid = def == null || rec.level >= def.maxLevel
                    || slot.endUtcTicks <= slot.startUtcTicks || slot.baseRemainingAtStart <= 0;
                if (invalid)
                {
                    if (def != null && rec.level < def.maxLevel) rec.freeResume = true;
                    slot.id = "";
                    slot.startUtcTicks = 0;
                    slot.endUtcTicks = 0;
                    slot.baseRemainingAtStart = 0;
                }
            }

            meta.essenceCarry = ((meta.essenceCarry % 100) + 100) % 100;
            meta.smithingStoneCarry = ((meta.smithingStoneCarry % 1000) + 1000) % 1000;

            if (run != null)
            {
                run.xpCarry = ((run.xpCarry % 100) + 100) % 100;
                if (run.research == null) run.research = new RunResearchState();
                run.research.vitalityLevel = ClampLevel(ResearchCatalog.Vitality, run.research.vitalityLevel);
                run.research.mightLevel = ClampLevel(ResearchCatalog.Might, run.research.mightLevel);
                run.research.fortitudeLevel = ClampLevel(ResearchCatalog.Fortitude, run.research.fortitudeLevel);
                run.research.ascendanceLevel = ClampLevel(ResearchCatalog.Ascendance, run.research.ascendanceLevel);
                run.research.bossStudyLevel = ClampLevel(ResearchCatalog.BossStudy, run.research.bossStudyLevel);
                run.research.bossSlayerLevel = ClampLevel(ResearchCatalog.BossSlayer, run.research.bossSlayerLevel);
            }
        }

        static int ClampLevel(string id, int level)
        {
            var def = ResearchCatalog.Find(id);
            int max = def != null ? def.maxLevel : 0;
            return Math.Max(0, Math.Min(max, level));
        }

        public static ResearchRecord Record(MetaData meta, string id)
        {
            if (meta.research == null) meta.research = new List<ResearchRecord>();
            for (int i = 0; i < meta.research.Count; i++)
                if (meta.research[i] != null && meta.research[i].id == id)
                    return meta.research[i];
            var created = new ResearchRecord { id = id };
            meta.research.Add(created);
            return created;
        }

        public static int Level(MetaData meta, string id) =>
            meta == null ? 0 : ClampLevel(id, Record(meta, id).level);

        public static bool IsUnlocked(MetaData meta, ResearchDef def) =>
            meta != null && def != null && meta.bestLap >= def.unlockLap;

        public static bool PrerequisitesMet(MetaData meta, ResearchDef def)
        {
            if (def == null) return false;
            for (int i = 0; i < def.prerequisiteIds.Length; i++)
                if (Level(meta, def.prerequisiteIds[i]) < def.prerequisiteLevel)
                    return false;
            return true;
        }

        public static bool IsRunning(MetaData meta, string id)
        {
            if (meta?.researchSlots == null) return false;
            for (int i = 0; i < meta.researchSlots.Length; i++)
                if (meta.researchSlots[i] != null && meta.researchSlots[i].id == id)
                    return true;
            return false;
        }

        public static int FindSlotForLine(MetaData meta, string id)
        {
            if (meta?.researchSlots == null) return -1;
            for (int i = 0; i < meta.researchSlots.Length; i++)
                if (meta.researchSlots[i] != null && meta.researchSlots[i].id == id)
                    return i;
            return -1;
        }

        public static double ResearchSpeed(MetaData meta) =>
            1.0 + 0.01 * Level(meta, ResearchCatalog.Scholarship);

        public static double ResearchCostMultiplier(MetaData meta) =>
            Math.Max(0.0, 1.0 - 0.01 * Level(meta, ResearchCatalog.FrugalMethods));

        public static int BaseSeconds(ResearchDef def, int targetLevel)
        {
            ResearchCatalog.RawLevelValues(def, targetLevel, out _, out double rawSeconds);
            return Math.Max(1, (int)Math.Round(rawSeconds, MidpointRounding.AwayFromZero));
        }

        public static int NextCost(MetaData meta, ResearchDef def)
        {
            if (meta == null || def == null) return 0;
            var rec = Record(meta, def.id);
            if (rec.level >= def.maxLevel) return 0;
            if (rec.freeResume) return 0;

            ResearchCatalog.RawLevelValues(def, rec.level + 1, out double rawCost, out _);
            double discounted = rawCost * ResearchCostMultiplier(meta);
            int rounded = (int)(Math.Round(discounted / 5.0, MidpointRounding.AwayFromZero) * 5.0);
            return Math.Max(5, rounded);
        }

        public static int NextBaseSeconds(MetaData meta, ResearchDef def)
        {
            var rec = Record(meta, def.id);
            if (rec.level >= def.maxLevel) return 0;
            int full = BaseSeconds(def, rec.level + 1);
            return Math.Max(0, full - Math.Min(full, rec.progressBaseSeconds));
        }

        public static int NextEffectiveSeconds(MetaData meta, ResearchDef def)
        {
            int remainingBase = NextBaseSeconds(meta, def);
            if (remainingBase <= 0) return 0;
            double speed = ResearchSpeed(meta);
            return Math.Max(1, (int)Math.Ceiling(remainingBase / speed));
        }

        public static long SafeNowTicks(MetaData meta, long nowUtcTicks)
        {
            long safe = Math.Max(nowUtcTicks, meta.lastSeenUtcTicks);
            meta.lastSeenUtcTicks = safe;
            return safe;
        }

        public static bool CanStart(MetaData meta, int slotIndex, string id, out string reason)
        {
            reason = "";
            if (meta == null || slotIndex < 0 || slotIndex >= UnlockedSlotCount(meta))
            {
                reason = "Slot locked.";
                return false;
            }
            var slot = meta.researchSlots[slotIndex];
            if (!string.IsNullOrEmpty(slot.id))
            {
                reason = "Slot is busy.";
                return false;
            }
            var def = ResearchCatalog.Find(id);
            if (def == null)
            {
                reason = "Unknown research.";
                return false;
            }
            if (!IsUnlocked(meta, def))
            {
                reason = $"Unlocks at Best Lap {def.unlockLap}.";
                return false;
            }
            if (!PrerequisitesMet(meta, def))
            {
                reason = $"Requires Power lines Lv {def.prerequisiteLevel}.";
                return false;
            }
            var rec = Record(meta, id);
            if (rec.level >= def.maxLevel)
            {
                reason = "Already maxed.";
                return false;
            }
            if (IsRunning(meta, id))
            {
                reason = "Already running in another slot.";
                return false;
            }
            int cost = NextCost(meta, def);
            if (meta.essence < cost)
            {
                reason = $"Need {cost - meta.essence} more essence.";
                return false;
            }
            return true;
        }

        public static bool Start(MetaData meta, int slotIndex, string id, long nowUtcTicks)
        {
            long now = SafeNowTicks(meta, nowUtcTicks);
            Resolve(meta, now);
            if (!CanStart(meta, slotIndex, id, out _)) return false;

            var def = ResearchCatalog.Find(id);
            var rec = Record(meta, id);
            int cost = NextCost(meta, def);
            meta.essence -= cost;
            rec.freeResume = false;

            int fullBase = BaseSeconds(def, rec.level + 1);
            int remainingBase = Math.Max(1, fullBase - Math.Min(fullBase, rec.progressBaseSeconds));
            double speed = ResearchSpeed(meta);
            int effSeconds = Math.Max(1, (int)Math.Ceiling(remainingBase / speed));

            var slot = meta.researchSlots[slotIndex];
            slot.id = id;
            slot.startUtcTicks = now;
            slot.endUtcTicks = now + effSeconds * TimeSpan.TicksPerSecond;
            slot.baseRemainingAtStart = remainingBase;
            return true;
        }

        public static bool Pause(MetaData meta, int slotIndex, long nowUtcTicks)
        {
            long now = SafeNowTicks(meta, nowUtcTicks);
            if (meta?.researchSlots == null || slotIndex < 0 || slotIndex >= SlotCount) return false;
            var slot = meta.researchSlots[slotIndex];
            if (string.IsNullOrEmpty(slot.id)) return false;

            if (now >= slot.endUtcTicks)
            {
                Resolve(meta, now);
                return true;
            }

            var def = ResearchCatalog.Find(slot.id);
            var rec = Record(meta, slot.id);
            int fullBase = BaseSeconds(def, rec.level + 1);
            long totalTicks = Math.Max(1L, slot.endUtcTicks - slot.startUtcTicks);
            long elapsedTicks = Math.Max(0L, Math.Min(totalTicks, now - slot.startUtcTicks));
            double servedBase = slot.baseRemainingAtStart * (elapsedTicks / (double)totalTicks);

            rec.progressBaseSeconds = Math.Min(fullBase,
                rec.progressBaseSeconds + (int)Math.Round(servedBase, MidpointRounding.AwayFromZero));
            rec.freeResume = true;

            slot.id = "";
            slot.startUtcTicks = 0;
            slot.endUtcTicks = 0;
            slot.baseRemainingAtStart = 0;
            return true;
        }

        public static bool Resume(MetaData meta, int slotIndex, string id, long nowUtcTicks) =>
            Start(meta, slotIndex, id, nowUtcTicks);

        public static List<ResearchCompletion> Resolve(MetaData meta, long nowUtcTicks)
        {
            var completions = new List<ResearchCompletion>();
            if (meta == null) return completions;
            long now = SafeNowTicks(meta, nowUtcTicks);
            Normalize(meta, null);

            bool scholarshipChanged = false;
            for (int i = 0; i < SlotCount; i++)
            {
                var slot = meta.researchSlots[i];
                if (string.IsNullOrEmpty(slot.id) || now < slot.endUtcTicks) continue;

                var def = ResearchCatalog.Find(slot.id);
                var rec = Record(meta, slot.id);
                rec.level = Math.Min(def.maxLevel, rec.level + 1);
                rec.progressBaseSeconds = 0;
                rec.freeResume = false;

                completions.Add(new ResearchCompletion { id = slot.id, newLevel = rec.level });
                if (slot.id == ResearchCatalog.Scholarship) scholarshipChanged = true;

                slot.id = "";
                slot.startUtcTicks = 0;
                slot.endUtcTicks = 0;
                slot.baseRemainingAtStart = 0;
            }

            if (scholarshipChanged)
                RecalculateRunningTimers(meta, now, completions);

            return completions;
        }

        static void RecalculateRunningTimers(MetaData meta, long now, List<ResearchCompletion> completions)
        {
            double speed = ResearchSpeed(meta);
            for (int i = 0; i < SlotCount; i++)
            {
                var slot = meta.researchSlots[i];
                if (string.IsNullOrEmpty(slot.id)) continue;
                var def = ResearchCatalog.Find(slot.id);
                var rec = Record(meta, slot.id);

                long totalTicks = Math.Max(1L, slot.endUtcTicks - slot.startUtcTicks);
                double fracRemaining = Math.Max(0.0, Math.Min(1.0, (slot.endUtcTicks - now) / (double)totalTicks));
                int remainingBase = Math.Max(0, (int)Math.Ceiling(slot.baseRemainingAtStart * fracRemaining));
                if (remainingBase <= 0)
                {
                    rec.level = Math.Min(def.maxLevel, rec.level + 1);
                    rec.progressBaseSeconds = 0;
                    rec.freeResume = false;
                    completions.Add(new ResearchCompletion { id = slot.id, newLevel = rec.level });
                    slot.id = "";
                    slot.startUtcTicks = 0;
                    slot.endUtcTicks = 0;
                    slot.baseRemainingAtStart = 0;
                    continue;
                }

                int effSeconds = Math.Max(1, (int)Math.Ceiling(remainingBase / speed));
                slot.startUtcTicks = now;
                slot.endUtcTicks = now + effSeconds * TimeSpan.TicksPerSecond;
                slot.baseRemainingAtStart = remainingBase;
            }
        }

        public static double StatMultiplier(MetaData meta, int statIndex)
        {
            string id = statIndex == StatHp ? ResearchCatalog.Vitality
                : statIndex == StatAtk ? ResearchCatalog.Might
                : ResearchCatalog.Fortitude;
            return 1.0 + 0.005 * Level(meta, id);
        }

        public static double AscendanceMultiplier(MetaData meta) =>
            1.0 + 0.02 * Level(meta, ResearchCatalog.Ascendance);

        public static void SyncRunResearch(MetaData meta, RunData run)
        {
            if (meta == null || run == null) return;
            if (run.research == null) run.research = new RunResearchState();

            int targetVit = Level(meta, ResearchCatalog.Vitality);
            int targetMight = Level(meta, ResearchCatalog.Might);
            int targetFort = Level(meta, ResearchCatalog.Fortitude);
            int targetAsc = Level(meta, ResearchCatalog.Ascendance);

            bool statsChanged = run.research.vitalityLevel != targetVit
                || run.research.mightLevel != targetMight
                || run.research.fortitudeLevel != targetFort
                || run.research.ascendanceLevel != targetAsc;

            if (statsChanged && run.hero != null)
            {
                double oldAsc = 1.0 + 0.02 * run.research.ascendanceLevel;
                double newAsc = 1.0 + 0.02 * targetAsc;

                double oldHpMult = 1.0 + 0.005 * run.research.vitalityLevel;
                double newHpMult = 1.0 + 0.005 * targetVit;
                double oldAtkMult = 1.0 + 0.005 * run.research.mightLevel;
                double newAtkMult = 1.0 + 0.005 * targetMight;
                double oldDefMult = 1.0 + 0.005 * run.research.fortitudeLevel;
                double newDefMult = 1.0 + 0.005 * targetFort;

                if (oldAsc > 0.0 && Math.Abs(newAsc - oldAsc) > 1e-9)
                {
                    double essHp = RunRules.HealthBonus(meta.healthLevel);
                    int deltaEssHp = (int)Math.Round(essHp * newAsc) - (int)Math.Round(essHp * oldAsc);
                    run.hero.maxHp = Math.Max(1, run.hero.maxHp + deltaEssHp);
                    if (run.hero.hp > 0) run.hero.hp = Math.Max(1, run.hero.hp + deltaEssHp);
                }

                int oldMaxHp = run.hero.maxHp;
                int newMaxHp = Math.Max(1, (int)Math.Round(oldMaxHp * (newHpMult / oldHpMult), MidpointRounding.AwayFromZero));
                int hpDelta = newMaxHp - oldMaxHp;
                run.hero.maxHp = newMaxHp;
                if (run.hero.hp > 0)
                    run.hero.hp = Math.Max(1, Math.Min(run.hero.maxHp, run.hero.hp + hpDelta));

                run.hero.attack = Math.Max(1, (int)Math.Round(run.hero.attack * (newAtkMult / oldAtkMult), MidpointRounding.AwayFromZero));
                run.hero.defense = Math.Max(0, (int)Math.Round(run.hero.defense * (newDefMult / oldDefMult), MidpointRounding.AwayFromZero));
            }

            run.research.vitalityLevel = targetVit;
            run.research.mightLevel = targetMight;
            run.research.fortitudeLevel = targetFort;
            run.research.ascendanceLevel = targetAsc;
            run.research.bossStudyLevel = Level(meta, ResearchCatalog.BossStudy);
            run.research.bossSlayerLevel = Level(meta, ResearchCatalog.BossSlayer);
        }

        public static int GainXp(MetaData meta, RunData run, int rawXp)
        {
            if (run == null || rawXp <= 0) return 0;
            int multPercent = 100 + Level(meta, ResearchCatalog.XpGain);
            int totalHundredths = rawXp * multPercent + run.xpCarry;
            int gained = totalHundredths / 100;
            run.xpCarry = totalHundredths % 100;
            run.xp += gained;
            return gained;
        }

        public static int GainEssence(MetaData meta, int rawEssence)
        {
            if (meta == null || rawEssence <= 0) return 0;
            int multPercent = 100 + 2 * Level(meta, ResearchCatalog.EssenceAffinity);
            int totalHundredths = rawEssence * multPercent + meta.essenceCarry;
            int gained = totalHundredths / 100;
            meta.essenceCarry = totalHundredths % 100;
            meta.essence += gained;
            return gained;
        }

        public static int EfficientUpgradeCost(MetaData meta, int stat, int baseCost)
        {
            string id = stat == StatHp ? ResearchCatalog.EfficientHp
                : stat == StatAtk ? ResearchCatalog.EfficientAtk
                : ResearchCatalog.EfficientDef;
            double mult = 1.0 - 0.005 * Level(meta, id);
            return Math.Max(1, (int)Math.Round(baseCost * mult, MidpointRounding.AwayFromZero));
        }

        public static int SmithingYield(MetaData meta, int rawStones)
        {
            if (meta == null || rawStones <= 0) return 0;
            int multPermille = 1000 + 25 * Level(meta, ResearchCatalog.SmithingYield);
            int totalThousandths = rawStones * multPermille + meta.smithingStoneCarry;
            int gained = totalThousandths / 1000;
            meta.smithingStoneCarry = totalThousandths % 1000;
            meta.smithingStones += gained;
            return gained;
        }

        public static int EffectiveStoneCost(MetaData meta, int baseCost)
        {
            int level = Level(meta, ResearchCatalog.SmithingCost);
            return Math.Max(1, baseCost * (200 - level) / 200);
        }

        public static double BossHealthMultiplier(RunData run) =>
            Math.Max(0.01, 1.0 - 0.02 * (run?.research?.bossStudyLevel ?? 0));

        public static double BossAttackMultiplier(RunData run) =>
            Math.Max(0.01, 1.0 - 0.01 * (run?.research?.bossStudyLevel ?? 0));

        public static double BossDamageMultiplier(RunData run) =>
            1.0 + 0.01 * (run?.research?.bossSlayerLevel ?? 0);

        public static string FormatDuration(int totalSeconds)
        {
            int s = Math.Max(0, totalSeconds);
            int days = s / 86400;
            int hours = (s % 86400) / 3600;
            int mins = (s % 3600) / 60;
            int secs = s % 60;
            if (days > 0) return $"{days}d {hours}h";
            if (hours > 0) return $"{hours}h {mins}m";
            if (mins > 0) return $"{mins}m {secs}s";
            return $"{secs}s";
        }
    }
}
