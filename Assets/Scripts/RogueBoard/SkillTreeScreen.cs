using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // Read-only, mid-run skill tree for the run's class, built from Skills.All.
    // Tier 1 bases sit on top with their upgrades beneath. Tier 2 and Tier 3 skills sit in
    // grids below. Gold lines are prerequisites that are met; grey lines are not met yet.
    // Amber lines with an OR tag join choice partners (excludes). Tap a node to read it.
    public static class SkillTreeScreen
    {
        static readonly Vector2 Top = new Vector2(0.5f, 1f);
        static readonly Vector2 Middle = new Vector2(0.5f, 0.5f);
        static readonly Vector2 TopLeft = new Vector2(0f, 1f);
        static readonly Vector2 BottomLeft = Vector2.zero;

        const float PanelWidth = 940f, PanelHeight = 1280f;
        const float ViewportTop = 100f, ViewportWidth = 880f, ViewportHeight = 840f, FooterHeight = 300f;
        const float Pitch = 150f;                              // distance between grid columns
        const float BaseIcon = 96f, BaseWidth = 140f;
        const float ModIcon = 62f, ModWidth = 68f, ModPitch = 74f;
        const float CaptionHeight = 30f;
        const float BaseCell = BaseIcon + CaptionHeight;       // 126
        const float ModCell = ModIcon + CaptionHeight;         // 92
        const float ModGap = 34f, RowGap = 22f, BandHeader = 34f, BandGap = 16f, LineThickness = 4f;

        static readonly Color GoldLine = new Color(1f, 0.8f, 0.35f, 0.95f);
        static readonly Color GreyLine = new Color(0.42f, 0.42f, 0.5f, 0.8f);
        static readonly Color ChoiceLine = new Color(0.95f, 0.45f, 0.3f, 0.9f);

        enum NodeState { Owned, Maxed, Available, Excluded, Locked }

        sealed class Placed
        {
            public SkillDef skill;
            public float cx, top;                              // centre x and top y, content space (y down)
            public float Width => Skills.IsModifier(skill) ? ModWidth : BaseWidth;
            public float Icon => Skills.IsModifier(skill) ? ModIcon : BaseIcon;
            public float Height => Skills.IsModifier(skill) ? ModCell : BaseCell;
            public float CentreY => top + Icon / 2f;
        }

        sealed class Details
        {
            public Text Title, Body;
        }

        public static RectTransform Show(RectTransform parent, RunData run, Action onClose)
        {
            var layer = UIFactory.Box(parent, "SkillTreeLayer", Vector2.zero, Vector2.zero,
                new Color(0, 0, 0, 0.82f)).rectTransform;
            UIFactory.Stretch(layer);
            var panel = UIFactory.Box(layer, "SkillTreePanel", Middle, Vector2.zero,
                new Vector2(PanelWidth, PanelHeight), new Color(0.12f, 0.1f, 0.22f)).rectTransform;
            UIFactory.Label(panel, Top, new Vector2(0, -22), new Vector2(720, 70), 44).text = "SKILL TREE";
            UIFactory.Button(panel, Top, new Vector2(390, -25), new Vector2(76, 76), "X", () =>
            {
                if (layer != null) UnityEngine.Object.Destroy(layer.gameObject);
                onClose?.Invoke();
            });

            var viewport = UIFactory.Rect(panel, "SkillTreeViewport", Top, new Vector2(0, -ViewportTop),
                new Vector2(ViewportWidth, ViewportHeight));
            viewport.gameObject.AddComponent<Image>().color = new Color(0, 0, 0, 0.22f);
            viewport.gameObject.AddComponent<RectMask2D>();
            var content = UIFactory.Rect(viewport, "SkillTreeContent", TopLeft, Vector2.zero,
                new Vector2(ViewportWidth, ViewportHeight));
            var scroll = viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport = viewport;
            scroll.content = content;
            scroll.horizontal = true;
            scroll.vertical = true;
            scroll.movementType = ScrollRect.MovementType.Clamped;

            var footer = UIFactory.Box(panel, "SkillTreeFooter", Top,
                new Vector2(0, -(ViewportTop + ViewportHeight + 12)), new Vector2(ViewportWidth, FooterHeight),
                new Color(0.18f, 0.15f, 0.3f));
            var details = new Details
            {
                Title = UIFactory.Label(footer.transform, TopLeft, new Vector2(18, -14), new Vector2(844, 46), 32),
                Body = UIFactory.Label(footer.transform, TopLeft, new Vector2(18, -66), new Vector2(844, 170), 21),
            };
            details.Title.alignment = TextAnchor.MiddleLeft;
            details.Body.alignment = TextAnchor.UpperLeft;
            details.Body.horizontalOverflow = HorizontalWrapMode.Wrap;
            details.Title.text = "Skill tree";
            details.Body.text = "Tap a skill to read what it does.";
            var legend = UIFactory.Label(footer.transform, BottomLeft, new Vector2(18, 12),
                new Vector2(844, 44), 17);
            legend.alignment = TextAnchor.MiddleLeft;
            legend.horizontalOverflow = HorizontalWrapMode.Wrap;
            legend.text = "Gold lines: prerequisite met. Grey lines: not met yet. Amber OR: picking one locks its partner. " +
                          "Badge: rank.";

            Build(content, run, Classes.OrDefault(run.classId).id, details);
            return layer;
        }

        static void Build(RectTransform content, RunData run, string classId, Details details)
        {
            var bases = new List<SkillDef>();
            var tier2 = new List<SkillDef>();
            var tier3 = new List<SkillDef>();
            foreach (var skill in Skills.All)
            {
                if (skill.classId != classId || Skills.IsModifier(skill)) continue;
                if (skill.tier <= 1) bases.Add(skill);
                else if (skill.tier == 2) tier2.Add(skill);
                else tier3.Add(skill);
            }

            // Column of each base; Tier 2 and 3 skills take the column of their named anchor.
            var columnOf = new Dictionary<string, int>();
            for (int i = 0; i < bases.Count; i++) columnOf[bases[i].id] = i;
            int cols = Math.Max(5, bases.Count);

            // Tier 2 and 3 skills take the column of their anchor, so prerequisite lines run mostly
            // vertically. Choice partners share a column; anything without an anchor takes the emptiest.
            AssignColumns(tier2, columnOf, cols);
            AssignColumns(tier3, columnOf, cols);

            float width = Math.Max(ViewportWidth, cols * Pitch);
            float offsetX = (width - cols * Pitch) / 2f;
            float CentreX(int column) => offsetX + Pitch * column + Pitch / 2f;

            var placed = new Dictionary<string, Placed>();
            var order = new List<Placed>();
            var bandHeaders = new List<(string text, float top)>();
            float y = 0f;

            // Tier 1: one column per base, upgrades beneath it.
            if (bases.Count > 0)
            {
                bandHeaders.Add(("TIER 1  ·  base skills and their upgrades", y));
                float baseTop = y + BandHeader;
                for (int i = 0; i < bases.Count; i++)
                {
                    float cx = CentreX(i);
                    var basePlaced = new Placed { skill = bases[i], cx = cx, top = baseTop };
                    placed[bases[i].id] = basePlaced;
                    order.Add(basePlaced);
                    var mods = Skills.ModifiersFor(bases[i].id);
                    for (int k = 0; k < mods.Count; k++)
                    {
                        var modPlaced = new Placed
                        {
                            skill = mods[k],
                            cx = cx + (k - (mods.Count - 1) / 2f) * ModPitch,
                            top = baseTop + BaseCell + ModGap,
                        };
                        placed[mods[k].id] = modPlaced;
                        order.Add(modPlaced);
                    }
                }
                y = baseTop + BaseCell + ModGap + ModCell + BandGap;
            }

            y = PlaceGrid(tier2, 2, y, CentreX, columnOf, cols, placed, order, bandHeaders);
            y = PlaceGrid(tier3, 3, y, CentreX, columnOf, cols, placed, order, bandHeaders);
            content.sizeDelta = new Vector2(width, Math.Max(ViewportHeight, y));

            foreach (var header in bandHeaders)
            {
                var label = UIFactory.Label(content, TopLeft, Place(offsetX + 4, header.top + 2),
                    new Vector2(width - offsetX, BandHeader), 22);
                label.text = header.text;
                label.alignment = TextAnchor.MiddleLeft;
                label.color = new Color(1f, 0.85f, 0.4f);
            }

            // Lines first so nodes sit on top of them.
            foreach (var p in order)
            {
                AddPrerequisiteLines(content, run, p, p.skill.requires, placed);
                AddPrerequisiteLines(content, run, p, p.skill.needs, placed);
                AddAnchorLines(content, run, p, p.skill.requiresMaxed, placed);
            }
            var drawnPairs = new HashSet<string>();
            var pairs = new List<(Placed a, Placed b)>();
            foreach (var p in order)
            {
                if (p.skill.excludes == null) continue;
                foreach (var partnerId in p.skill.excludes)
                {
                    if (!placed.TryGetValue(partnerId, out var partner)) continue;
                    string key = string.CompareOrdinal(p.skill.id, partnerId) < 0
                        ? p.skill.id + "|" + partnerId : partnerId + "|" + p.skill.id;
                    if (!drawnPairs.Add(key)) continue;
                    Link(content, new Vector2(p.cx, p.CentreY), new Vector2(partner.cx, partner.CentreY), ChoiceLine);
                    pairs.Add((p, partner));
                }
            }

            foreach (var p in order) CreateNode(content, run, p, details);

            // OR tags on top of their lines.
            foreach (var pair in pairs)
            {
                float mx = (pair.a.cx + pair.b.cx) / 2f;
                float my = (pair.a.CentreY + pair.b.CentreY) / 2f;
                var pill = UIFactory.Box(content, "ChoiceOr", TopLeft, Place(mx - 20, my - 12),
                    new Vector2(40, 24), ChoiceLine);
                pill.raycastTarget = false;
                var text = UIFactory.Label(pill.transform, Middle, Vector2.zero, new Vector2(40, 24), 15);
                text.text = "OR";
                text.color = new Color(0.12f, 0.1f, 0.22f);
            }
        }

        // Choice partners (excludes, either direction) form a group. Each group maps to its lowest list
        // index, so members sort together.
        static Dictionary<string, int> PairGroups(List<SkillDef> skills)
        {
            var index = new Dictionary<string, int>();
            for (int i = 0; i < skills.Count; i++) index[skills[i].id] = i;
            var parent = new int[skills.Count];
            for (int i = 0; i < parent.Length; i++) parent[i] = i;
            int Find(int x)
            {
                while (parent[x] != x) { parent[x] = parent[parent[x]]; x = parent[x]; }
                return x;
            }
            for (int i = 0; i < skills.Count; i++)
            {
                if (skills[i].excludes == null) continue;
                foreach (var partnerId in skills[i].excludes)
                {
                    if (!index.TryGetValue(partnerId, out int j)) continue;
                    int a = Find(i), b = Find(j);
                    if (a == b) continue;
                    if (a < b) parent[b] = a; else parent[a] = b;
                }
            }
            var groups = new Dictionary<string, int>();
            for (int i = 0; i < skills.Count; i++) groups[skills[i].id] = Find(i);
            return groups;
        }

        // A choice pair sits side by side: the first member in its home column, the partner in the
        // neighbouring column (to the right, or to the left at the edge). Both share one row.
        static void PlacePair(List<SkillDef> members, int home, Dictionary<string, int> column, int cols)
        {
            int neighbour = home + 1 < cols ? home + 1 : home - 1;
            for (int i = 0; i < members.Count; i++)
                column[members[i].id] = i == 0 || members.Count != 2 ? home : neighbour;
        }

        // Sets column[id] for each skill in the tier. Known entries (bases, and earlier tiers) are read,
        // and new entries are added to the same map. Choice partners always share a column.
        static void AssignColumns(List<SkillDef> skills, Dictionary<string, int> column, int cols)
        {
            var pending = new List<SkillDef>(skills);
            bool progress = true;
            while (progress)
            {
                progress = false;
                foreach (var s in pending.ToList())
                {
                    int c = -1;
                    if (s.requiresMaxed != null && s.requiresMaxed.Length > 0 &&
                        column.TryGetValue(s.requiresMaxed[0], out int anchor)) c = anchor;
                    if (c < 0 && s.excludes != null)
                        foreach (var partnerId in s.excludes)
                            if (column.TryGetValue(partnerId, out int partnerCol)) { c = partnerCol; break; }
                    if (c < 0) continue;
                    column[s.id] = c;
                    pending.Remove(s);
                    progress = true;
                }
            }

            var groups = PairGroups(skills);
            var roots = groups.Values.Distinct().OrderBy(r => r).ToList();

            // A pair moves together into the column of its first anchored member.
            foreach (var root in roots)
            {
                var members = skills.Where(x => groups[x.id] == root).ToList();
                var assigned = members.FirstOrDefault(m => column.ContainsKey(m.id));
                if (assigned == null) continue;
                PlacePair(members, column[assigned.id], column, cols);
                foreach (var m in members) pending.Remove(m);
            }

            // Anything still without an anchor goes to the emptiest column, a whole group at a time.
            foreach (var root in roots)
            {
                var members = skills.Where(x => groups[x.id] == root).ToList();
                if (members.Any(m => column.ContainsKey(m.id))) continue;
                int best = 0, bestLoad = int.MaxValue;
                for (int c = 0; c < cols; c++)
                {
                    int load = skills.Count(x => column.TryGetValue(x.id, out int v) && v == c);
                    if (load < bestLoad) { best = c; bestLoad = load; }
                }
                PlacePair(members, best, column, cols);
            }
        }

        // Places one tier of Tier 2 or 3 skills, stacking each column downward. Returns the y below the band.
        static float PlaceGrid(List<SkillDef> skills, int tier, float top, Func<int, float> centreX,
            Dictionary<string, int> column, int cols, Dictionary<string, Placed> placed, List<Placed> order,
            List<(string text, float top)> headers)
        {
            if (skills.Count == 0) return top;
            bool anyChoice = skills.Exists(s => s.excludes != null && s.excludes.Length > 0);
            headers.Add(($"TIER {tier}" + (anyChoice ? "  ·  amber OR: choose one" : ""), top));
            float rowHeight = BaseCell + RowGap;
            float rowTop = top + BandHeader;
            var nextRow = new int[cols];
            int maxRows = 0;
            var groups = PairGroups(skills);
            var done = new HashSet<string>();
            foreach (var skill in skills.OrderBy(x => column[x.id]).ThenBy(x => skills.IndexOf(x)))
            {
                if (done.Contains(skill.id)) continue;
                var members = skills.Where(x => groups[x.id] == groups[skill.id])
                    .OrderBy(x => skills.IndexOf(x)).ToList();
                if (members.Count == 2)
                {
                    int c1 = column[members[0].id], c2 = column[members[1].id];
                    int row = Math.Max(nextRow[c1], nextRow[c2]);
                    nextRow[c1] = nextRow[c2] = row + 1;
                    foreach (var m in members)
                    {
                        var p = new Placed { skill = m, cx = centreX(column[m.id]), top = rowTop + row * rowHeight };
                        placed[m.id] = p;
                        order.Add(p);
                        done.Add(m.id);
                    }
                    maxRows = Math.Max(maxRows, Math.Max(nextRow[c1], nextRow[c2]));
                }
                else
                {
                    int col = column[skill.id];
                    int row = nextRow[col]++;
                    var p = new Placed { skill = skill, cx = centreX(col), top = rowTop + row * rowHeight };
                    placed[skill.id] = p;
                    order.Add(p);
                    done.Add(skill.id);
                    maxRows = Math.Max(maxRows, nextRow[col]);
                }
            }
            return rowTop + maxRows * rowHeight + BandGap;
        }

        static void AddPrerequisiteLines(RectTransform content, RunData run, Placed target, string[] ids,
            Dictionary<string, Placed> placed)
        {
            if (ids == null) return;
            foreach (var id in ids)
            {
                if (!placed.TryGetValue(id, out var from)) continue;
                bool met = Skills.Level(run, id) > 0;
                Link(content, new Vector2(from.cx, from.top + from.Height), new Vector2(target.cx, target.top),
                    met ? GoldLine : GreyLine);
            }
        }

        // requiresMaxed: the anchor has to be at max rank before this skill can be learned.
        static void AddAnchorLines(RectTransform content, RunData run, Placed target, string[] ids,
            Dictionary<string, Placed> placed)
        {
            if (ids == null) return;
            foreach (var id in ids)
            {
                if (!placed.TryGetValue(id, out var anchor)) continue;
                var anchorSkill = Skills.Find(id);
                bool met = anchorSkill != null && Skills.Level(run, id) >= anchorSkill.MaxLevel;
                Link(content, new Vector2(anchor.cx, anchor.top + anchor.Height), new Vector2(target.cx, target.top),
                    met ? GoldLine : GreyLine);
            }
        }

        // A thin rotated image between two points in content space (y down).
        static void Link(RectTransform content, Vector2 from, Vector2 to, Color color)
        {
            var go = new GameObject("Link", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)go.transform;
            rect.SetParent(content, false);
            rect.anchorMin = rect.anchorMax = TopLeft;
            rect.pivot = Middle;
            Vector2 delta = to - from;
            rect.sizeDelta = new Vector2(delta.magnitude, LineThickness);
            rect.anchoredPosition = Place((from.x + to.x) / 2f, (from.y + to.y) / 2f);
            rect.localRotation = Quaternion.Euler(0, 0, Mathf.Atan2(-delta.y, delta.x) * Mathf.Rad2Deg);
            var image = go.GetComponent<Image>();
            image.color = color;
            image.raycastTarget = false;
        }

        static void CreateNode(RectTransform content, RunData run, Placed p, Details details)
        {
            var skill = p.skill;
            bool modifier = Skills.IsModifier(skill);
            int level = Skills.Level(run, skill.id);
            var state = StateOf(run, skill);
            bool locked = state == NodeState.Locked || state == NodeState.Excluded;

            var root = UIFactory.Rect(content, "Node_" + skill.id, TopLeft, Place(p.cx - p.Width / 2f, p.top),
                new Vector2(p.Width, p.Height));
            var hit = root.gameObject.AddComponent<Image>();
            hit.color = Color.clear;
            var button = root.gameObject.AddComponent<Button>();
            button.targetGraphic = hit;
            button.transition = Selectable.Transition.None;
            button.onClick.AddListener(() => ShowDetails(run, skill, details));

            var tile = UIFactory.Box(root, "Tile", Top, Vector2.zero, new Vector2(p.Icon, p.Icon), TileColor(state));
            Color tint = locked ? new Color(0.45f, 0.45f, 0.5f) : Color.white;

            // Art goes in Resources/Skills/<id>.png when present; otherwise initials on the tile.
            var art = Resources.Load<Sprite>("Skills/" + skill.id);
            if (art != null)
            {
                var image = UIFactory.Rect(tile.transform, "Art", Middle, Vector2.zero,
                        new Vector2(p.Icon - 8, p.Icon - 8)).gameObject.AddComponent<Image>();
                image.sprite = art;
                image.preserveAspect = true;
                image.color = tint;
                image.raycastTarget = false;
            }
            else
            {
                var initials = UIFactory.Label(tile.transform, Middle, Vector2.zero, new Vector2(p.Icon, p.Icon),
                    modifier ? 22 : 30);
                initials.text = Initials(skill.name);
                initials.color = tint;
            }

            if (state == NodeState.Excluded)
            {
                var shade = UIFactory.Box(tile.transform, "Shade", Middle, Vector2.zero,
                    new Vector2(p.Icon, p.Icon), new Color(0, 0, 0, 0.6f));
                shade.raycastTarget = false;
                var note = UIFactory.Label(shade.transform, Middle, Vector2.zero, new Vector2(p.Icon, p.Icon), 15);
                note.text = "LOCKED\nchose " + Skills.ExcludedByName(run, skill);
                note.color = new Color(1f, 0.72f, 0.65f);
            }

            var badge = UIFactory.Box(tile.transform, "Rank", new Vector2(1, 0), new Vector2(-3, 3),
                new Vector2(44, 24), new Color(0.04f, 0.03f, 0.08f, 0.92f));
            badge.raycastTarget = false;
            var rank = UIFactory.Label(badge.transform, Middle, Vector2.zero, new Vector2(44, 24), 16);
            rank.text = $"{level}/{skill.MaxLevel}";
            rank.color = level > 0 ? new Color(1f, 0.9f, 0.5f) : new Color(0.7f, 0.7f, 0.78f);

            var caption = UIFactory.Label(root, Top, new Vector2(0, -(p.Icon + 2f)), new Vector2(p.Width, CaptionHeight),
                modifier ? 15 : 18);
            caption.text = skill.name;
            caption.horizontalOverflow = HorizontalWrapMode.Wrap;
            caption.resizeTextForBestFit = true;
            caption.resizeTextMinSize = 10;
            caption.resizeTextMaxSize = modifier ? 15 : 18;
            caption.color = locked ? new Color(0.55f, 0.55f, 0.62f) : Color.white;
        }

        static NodeState StateOf(RunData run, SkillDef skill)
        {
            int level = Skills.Level(run, skill.id);
            if (level > 0) return level >= skill.MaxLevel ? NodeState.Maxed : NodeState.Owned;
            if (!string.IsNullOrEmpty(Skills.ExcludedByName(run, skill))) return NodeState.Excluded;
            return Skills.CanLearn(run, skill) ? NodeState.Available : NodeState.Locked;
        }

        static Color TileColor(NodeState state)
        {
            switch (state)
            {
                case NodeState.Owned: return new Color(0.42f, 0.32f, 0.12f);
                case NodeState.Maxed: return new Color(0.2f, 0.46f, 0.28f);
                case NodeState.Available: return new Color(0.24f, 0.36f, 0.7f);
                case NodeState.Excluded: return new Color(0.25f, 0.16f, 0.18f);
                default: return new Color(0.18f, 0.18f, 0.23f);
            }
        }

        static void ShowDetails(RunData run, SkillDef skill, Details details)
        {
            int level = Skills.Level(run, skill.id);
            var state = StateOf(run, skill);
            string kind = Skills.IsModifier(skill) ? "Upgrade to " + skill.modifies : "Tier " + skill.tier;
            string status;
            if (state == NodeState.Maxed) status = $"MAXED · Rank {level}/{skill.MaxLevel}";
            else if (state == NodeState.Owned) status = $"OWNED · Rank {level}/{skill.MaxLevel}";
            else if (state == NodeState.Available) status = "AVAILABLE";
            else status = "LOCKED";

            string reason = state == NodeState.Locked || state == NodeState.Excluded
                ? Skills.LockReason(run, skill.id) ?? "" : "";
            string choice = "";
            if (skill.excludes != null && skill.excludes.Length > 0)
            {
                var partner = Skills.Find(skill.excludes[0]);
                choice = "\nChoice: picking this locks " + (partner != null ? partner.name : skill.excludes[0]) + ".";
            }

            details.Title.text = skill.name + "  ·  " + kind;
            details.Body.text = status + (reason.Length > 0 ? "\n" + reason : "") + choice + "\n" +
                                (skill.Describe(Math.Max(1, level), HeroPower.SkillProc(run)) ?? "");
        }

        // Layout is y-down from the content's top-left; Unity's anchored position is y-up.
        static Vector2 Place(float x, float y) => new Vector2(x, -y);

        static string Initials(string name)
        {
            string result = "";
            foreach (var word in name.Replace("'", "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries))
                if (result.Length < 2) result += char.ToUpper(word[0]);
            return result;
        }
    }
}
