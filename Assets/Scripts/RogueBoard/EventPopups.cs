using UnityEngine;
using UnityEngine.UI;

namespace RogueBoard
{
    // The popups for chance events that ask the player something.
    public partial class GameController
    {
        RectTransform eventPopup;

        RectTransform EventPanel(string title, string description, int buttons)
        {
            if (eventPopup != null) Destroy(eventPopup.gameObject);
            rollButton.gameObject.SetActive(false);
            eventPopup = Popup("EventPopup", 400 + buttons * 150, title);
            var body = UIFactory.Label(eventPopup, Top, new Vector2(0, -170), new Vector2(820, 190), 32);
            body.text = description;
            ShopPopup.Fit(body, 32);
            return eventPopup;
        }

        void ShowEventPopup()
        {
            var run = save.run;
            float y = -370;

            if (run.pendingEvent == RunRules.LoadedDice)
            {
                ShowLoadedDicePicker();
                return;
            }

            string title, description, yes;
            switch (run.pendingEvent)
            {
                case RunRules.BloodAltar:
                    title = "BLOOD ALTAR";
                    description = "An old altar waits for an offering.";
                    yes = $"Offer {RunRules.AltarCost(run)} HP for +{RunRules.AltarAttack(run)} attack";
                    break;
                case RunRules.Gambler:
                    title = "THE GAMBLER";
                    description = WorldRules.IsNight(run.lap)
                        ? $"One die. 4 to 6 wins {WorldRules.NightGold(run, RunRules.Bet(run))} gold; 1 to 3 loses {RunRules.Bet(run)} gold."
                        : "One die. 4 to 6 pays double, 1 to 3 loses the bet.";
                    yes = $"Bet {RunRules.Bet(run)} gold";
                    break;
                case RunRules.CursedIdol:
                    title = "CURSED IDOL";
                    description = "Gold now, but enemies have +15% HP for your next 3 battles.";
                    yes = $"Take {RunRules.IdolPayout(run)} gold";
                    break;
                default:
                    title = "BOUNTY POSTER";
                    description = "Fight a dangerous elite for a Rare or better item. Losing ends the run.";
                    yes = "Take the bounty";
                    break;
            }

            var panel = EventPanel(title, description, 2);
            PopupButton(panel, ref y, yes, () => Answer(true));
            PopupButton(panel, ref y, "Decline", () => Answer(false));
        }

        void ShowLoadedDicePicker()
        {
            CloseTooltip();
            if (eventPopup != null) Destroy(eventPopup.gameObject);
            rollButton.gameObject.SetActive(false);
            ShowDice(false);
            SetBoardCenterVisible(false);

            var panelImage = UIFactory.Box(root, "LoadedDicePicker", Vector2.zero, new Vector2(760, 430),
                new Color(0.13f, 0.11f, 0.24f));
            var panel = panelImage.rectTransform;
            panel.pivot = Middle; // keep the picker centered in the safe area
            eventPopup = panel;

            UIFactory.Label(panel, Top, new Vector2(0, -24), new Vector2(700, 68), 44).text = "LOADED DICE";
            UIFactory.Label(panel, Top, new Vector2(0, -96), new Vector2(700, 44), 28).text =
                "Choose your next roll.";

            for (int i = 0; i < save.run.diceOptions.Count && i < 3; i++)
            {
                int value = save.run.diceOptions[i];
                Vector2 position = new Vector2(i % 2 == 0 ? -180 : 180, i < 2 ? -200 : -315);
                var button = UIFactory.Button(panel, Top, position, new Vector2(320, 98),
                    $"Roll a {value}", () => Answer(true, value), "LoadedDiceOption" + i);
                button.GetComponentInChildren<Text>().fontSize = 32;
            }

            var normal = UIFactory.Button(panel, Top, new Vector2(180, -315), new Vector2(320, 98),
                "Roll normally", () => Answer(false), "LoadedDiceNormal");
            normal.image.color = new Color(0.25f, 0.23f, 0.35f);
            normal.GetComponentInChildren<Text>().fontSize = 32;

            ShowLoadedDiceHighlights();
        }

        void Answer(bool accept, int value = 0)
        {
            if (string.IsNullOrEmpty(save.run.pendingEvent)) return;
            if (eventPopup != null) Destroy(eventPopup.gameObject);
            eventPopup = null;
            HideDestinationHighlights();
            SetBoardCenterVisible(true);

            var result = RunRules.AnswerEvent(save, accept, value);
            SaveSystem.Save(save);
            rollButton.gameObject.SetActive(true);
            rollButton.interactable = false;   // until it has played out
            RefreshRollCaption();
            StartCoroutine(PlayMove(result));
        }

        void ShowBossRewardPopup()
        {
            rollButton.gameObject.SetActive(false);
            if (eventPopup != null) Destroy(eventPopup.gameObject);
            eventPopup = Popup("BossRewardPopup", 650, "BOSS DEFEATED\nChoose a reward");

            string className = Classes.OrDefault(save.run.classId).name;
            bool hasSkills = save.run.bossSkillOffers != null && save.run.bossSkillOffers.Count > 0;
            var skillButton = UIFactory.Button(eventPopup, Top, new Vector2(0, -225), new Vector2(820, 155),
                hasSkills ? $"Class Skill\n{className} — Choose 1 of up to 3" : "Class Skill\nAll Skills Mastered",
                ShowBossSkillPopup);
            skillButton.GetComponentInChildren<Text>().fontSize = 30;
            skillButton.interactable = hasSkills;
            if (!hasSkills) skillButton.image.color = new Color(0.3f, 0.3f, 0.34f);

            var gearButton = UIFactory.Button(eventPopup, Top, new Vector2(0, -405), new Vector2(820, 155),
                $"Epic+ Gear\nRandom Epic or Legendary {className} item", TakeBossGearChoice);
            gearButton.GetComponentInChildren<Text>().fontSize = 30;
        }

        void ShowBossSkillPopup()
        {
            if (!save.run.bossRewardPending) return;
            if (eventPopup != null) Destroy(eventPopup.gameObject);
            var offers = save.run.bossSkillOffers ?? new System.Collections.Generic.List<string>();
            eventPopup = Popup("BossSkillPopup", 330 + offers.Count * 150, "BOSS REWARD\nChoose a class skill");

            float y = -205;
            foreach (var id in offers)
            {
                if (Skills.Find(id) == null) continue;
                string picked = id;
                PopupButton(eventPopup, ref y, SkillCaption(picked), () => TakeBossSkillChoice(picked));
            }
            PopupButton(eventPopup, ref y, "Back", ShowBossRewardPopup);
        }

        void TakeBossSkillChoice(string id)
        {
            if (!save.run.bossRewardPending) return;
            if (eventPopup != null) Destroy(eventPopup.gameObject);
            eventPopup = null;
            RunRules.TakeBossSkill(save, id);
            SaveSystem.Save(save);
            RefreshHud();
            ShowPending();
        }

        void TakeBossGearChoice()
        {
            if (!save.run.bossRewardPending) return;
            RunRules.TakeBossGear(save);
            SaveSystem.Save(save);
            if (eventPopup != null) Destroy(eventPopup.gameObject);
            eventPopup = null;
            ShowPending();
        }

        void ShowRewardPopup()
        {
            var run = save.run;
            var item = Equipment.Find(run.rewardItem);
            var worn = Equipment.Worn(run, item.slot);
            var incoming = Equipment.Effective(item, run.rewardLevel, run.slotLevels);
            string now = worn == null ? "nothing" : $"{worn.item.Title} Lv.{worn.level} ({worn.Bonus()})";
            int smithing = Smithing.Level(run.slotLevels, (int)item.slot);
            string slotName = Equipment.SlotName(item.slot) + (smithing > 1 ? $" (Smithing Lv.{smithing})" : "");
            if (Equipment.IsSoulboundSlot(run, item.slot)) now += " - soulbound";

            var panel = EventPanel($"{item.Title} Lv.{incoming.level}\n{item.rarity}",
                $"{slotName}: {incoming.Bonus()}\nWearing: {now}", 2);
            float y = -370;
            PopupButton(panel, ref y, "Equip", () => Reward(true));
            PopupButton(panel, ref y, $"Sell for {RunRules.SellPrice(run, item)} gold", () => Reward(false));
        }

        void Reward(bool equip)
        {
            if (string.IsNullOrEmpty(save.run.rewardItem)) return;
            Destroy(eventPopup.gameObject);
            eventPopup = null;

            RunRules.TakeReward(save, equip);
            SaveSystem.Save(save);
            RefreshHud();
            ShowPending();
        }

        // Shows whatever needs the player next, or hands back the roll button.
        void ShowPending()
        {
            var run = save.run;
            if (RunRules.PrepareSkillOffers(run)) SaveSystem.Save(save);
            if (run.shopPending)
            {
                rollButton.gameObject.SetActive(false);
                ShowShop();
            }
            else if (run.active && run.bossRewardPending) ShowBossRewardPopup();
            else if (run.active && Equipment.Find(run.rewardItem) != null) ShowRewardPopup();
            else if (run.boostPending) ShowBoostPopup();
            else if (run.active && !string.IsNullOrEmpty(run.pendingEvent)) ShowEventPopup();
            else if (run.active && run.skillOffers.Count > 0)
            {
                rollButton.gameObject.SetActive(false);
                ShowSkillPopup();
            }
            else RefreshButtons();
        }

        void RefreshRollCaption() =>
            rollButton.GetComponentInChildren<Text>(true).text =
                save.run.active && save.run.nextRoll > 0 ? $"ROLL ({save.run.nextRoll})" : "ROLL";
    }
}
