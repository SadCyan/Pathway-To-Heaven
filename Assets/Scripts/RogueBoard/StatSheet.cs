using System;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // A scrolling list of the hero's power: stats and chances from gear and skills.
    public static class StatSheet
    {
        static readonly Vector2 Top = new Vector2(0.5f, 1f);
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        static readonly Color Heading = new Color(0.95f, 0.75f, 0.2f);
        const float Width = 820f;

        public static RectTransform BuildScroll(RectTransform parent, RunData run)
        {
            var view = UIFactory.Rect(parent, "StatsViewport", Middle, Vector2.zero, Vector2.zero);
            UIFactory.Stretch(view);
            view.offsetMin = new Vector2(35, 145);
            view.offsetMax = new Vector2(-35, -800);
            var background = view.gameObject.AddComponent<Image>();
            background.color = new Color(0f, 0f, 0f, 0.28f);
            view.gameObject.AddComponent<RectMask2D>();

            var content = UIFactory.Rect(view, "StatsContent", Top, Vector2.zero, Vector2.zero);
            content.anchorMin = new Vector2(0f, 1f);
            content.anchorMax = new Vector2(1f, 1f);
            content.pivot = new Vector2(0.5f, 1f);
            float y = -10;
            Fill(content, run, ref y);
            content.sizeDelta = new Vector2(0, 20 - y);

            var scroll = view.gameObject.AddComponent<ScrollRect>();
            scroll.content = content;
            scroll.viewport = view;
            scroll.horizontal = false;
            scroll.vertical = true;
            scroll.inertia = true;
            scroll.scrollSensitivity = 45f;

            var barRect = UIFactory.Rect(view, "StatsScrollbar", new Vector2(1f, 0.5f), new Vector2(-7, 0), new Vector2(8, 0));
            barRect.anchorMin = new Vector2(1f, 0f);
            barRect.anchorMax = new Vector2(1f, 1f);
            var barImage = barRect.gameObject.AddComponent<Image>();
            barImage.color = new Color(1f, 1f, 1f, 0.12f);
            var handleRect = UIFactory.Rect(barRect, "Handle", new Vector2(0.5f, 1f), Vector2.zero, new Vector2(8, 90));
            var handleImage = handleRect.gameObject.AddComponent<Image>();
            handleImage.color = new Color(0.8f, 0.8f, 0.9f, 0.65f);
            var scrollbar = barRect.gameObject.AddComponent<Scrollbar>();
            scrollbar.direction = Scrollbar.Direction.BottomToTop;
            scrollbar.handleRect = handleRect;
            scrollbar.targetGraphic = handleImage;
            scroll.verticalScrollbar = scrollbar;
            scroll.verticalScrollbarVisibility = ScrollRect.ScrollbarVisibility.AutoHideAndExpandViewport;
            return view;
        }

        public static void Fill(RectTransform list, RunData run, ref float y)
        {
            var hero = run.hero;

            Head(list, ref y, "Primary");
            Row(list, ref y, "Max HP", $"{hero.maxHp}");
            Row(list, ref y, "Attack", $"{hero.attack}");
            Row(list, ref y, "Defense", $"{hero.defense}");
            Row(list, ref y, "Speed", $"{hero.speed}");

            Head(list, ref y, "Offense");
            Row(list, ref y, "Crit Chance", Capped(HeroPower.CritChance(run), HeroPower.MaxCrit));
            Row(list, ref y, "Crit Damage", $"{HeroPower.CritPower(run)}%");
            Row(list, ref y, "Miss Chance", $"{HeroPower.BaseMiss}%");
            Row(list, ref y, "Extra Attack", $"{HeroPower.ExtraAttack(run)}%");
            Row(list, ref y, $"Second hit ({HeroPower.SecondHitDamage}% damage)",
                Capped(HeroPower.SecondHit(run), HeroPower.MaxSecondHit));
            Row(list, ref y, "Bonus " + Equipment.StatName(Stat.SkillProc), Capped(HeroPower.SkillProc(run), HeroPower.MaxSkillProc));
            Row(list, ref y, "AoE Damage Bonus", $"+{HeroPower.AoeDamage(run)}%");
            Row(list, ref y, "Cleave Chance", Capped(HeroPower.Cleave(run), HeroPower.MaxCleave));
            Row(list, ref y, "Damage Over Time Bonus", $"+{HeroPower.DotDamage(run)}%");
            if (HeroPower.DotCrit(run)) Row(list, ref y, Equipment.StatName(Stat.DotCrit), "Yes");
            if (HeroPower.SkillCrit(run)) Row(list, ref y, Equipment.StatName(Stat.SkillCrit), "Yes");

            Head(list, ref y, "Defense");
            Row(list, ref y, "Dodge Chance", Capped(HeroPower.Dodge(run), HeroPower.MaxDodge));
            Row(list, ref y, "Deflect Chance", Capped(HeroPower.Deflect(run), HeroPower.MaxDeflect));
            Row(list, ref y, "Damage Deflected", Capped(HeroPower.DeflectAmount(run), 100));
            Row(list, ref y, "Damage Reduction",
                Capped(HeroPower.DamageReduction(run), HeroPower.MaxReduction));
            Row(list, ref y, $"Counter chance ({HeroPower.CounterDamage}% damage)",
                Capped(HeroPower.Counter(run), HeroPower.MaxCounter));
            Row(list, ref y, $"Parry ({HeroPower.ParryRiposte}% riposte)", Capped(HeroPower.Parry(run), HeroPower.MaxParry));
            Row(list, ref y, $"Block (stops {HeroPower.BlockCut}%)", Capped(HeroPower.Block(run), HeroPower.MaxBlock));
            Row(list, ref y, "Thorns", $"{HeroPower.Thorns(run)}%");
            Row(list, ref y, "Shield Power", $"+{HeroPower.ShieldPower(run)}%");

            Head(list, ref y, "Healing");
            Row(list, ref y, "Lifesteal", Capped(HeroPower.Lifesteal(run), HeroPower.MaxLifesteal));
            Row(list, ref y, "Healing Bonus", $"+{HeroPower.Healing(run)}%");
        }

        // A value at its cap is shown in yellow.
        static string Capped(int value, int max) =>
            value >= max ? SkillDef.Highlight($"{max}%") : $"{value}%";

        static void Head(RectTransform list, ref float y, string words)
        {
            y -= 15;
            var text = Line(list, y, 55, 34, TextAnchor.MiddleLeft, words);
            text.color = Heading;
            text.fontStyle = FontStyle.Bold;
            y -= 55;
        }

        static void Row(RectTransform list, ref float y, string name, string value)
        {
            Line(list, y, 48, 32, TextAnchor.MiddleLeft, name);
            Line(list, y, 48, 32, TextAnchor.MiddleRight, value);
            y -= 48;
        }

        static Text Line(RectTransform list, float y, float height, int size, TextAnchor align, string words)
        {
            var text = UIFactory.Label(list, Top, new Vector2(0, y), new Vector2(Width - 60, height), size);
            text.alignment = align;
            text.text = words;
            return text;
        }
    }
}
