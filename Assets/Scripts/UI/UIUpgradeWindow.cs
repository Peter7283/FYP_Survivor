using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

[RequireComponent(typeof(HorizontalLayoutGroup))]
public class UIUpgradeWindow : MonoBehaviour
{
    HorizontalLayoutGroup horizontalLayout;

    public RectTransform upgradeOptionTemplate;
    public TextMeshProUGUI toolTipTemplate;

    [Header("Settings")]
    public int maxOptions = 4;
    public Color textColor = Color.white;

    // Paths to UI elements in the template
    [Header("Paths")]
    public string IconPath = "Icon";
    public string BGPath = "Background", buttonPath = "Button";

    public TMP_Text upgradeText;
    public TMP_Text upgradeDescription;

    RectTransform rectTransform;
    float optionWidth;
    int activeOptions;

    List<RectTransform> upgradeOptions = new();

    readonly string[] dummyTips =
    {
        "Increasing exp gains will make you level up faster",
        "Some attacks rely on area effects",
        "Increasing attack speed makes you shoot faster",
        "Greater speed decreases your chance of getting surrounded",
        "You can ignore picking up hearts if your hp is high enough",
        "Increasing your damage is always a good option",
        "Bosses drop chest that contains new weapons",
        "You don't take damage if your defence is high enough",
        "Critical chance caps at 100%. You are guaranteed to do critical damages",
        "Critical damages scale very fast, but requires a bit of luck",
        "Some enemies drop items. They are useful when you need them",
        "Based on your weapons, some stats are more useful than the others"
    };

    // Width and height of the screen
    Vector2 lastScreen;

    public void SetUpgradeOptions(UpgradeManager manager, List<PlayerItemData> possibleUpgrades, int pick = 4, string toolTip = "", bool useChatGPT = false)
    {
        upgradeText.text = "";
        upgradeDescription.text = "";
        toolTipTemplate.text = "";

        pick = Mathf.Min(maxOptions, pick);

        // Create new upgrade option boxes
        if (maxOptions > upgradeOptions.Count) {
            for (int i = upgradeOptions.Count; i < pick; i++)
            {
                GameObject go = Instantiate(upgradeOptionTemplate.gameObject, transform);
                upgradeOptions.Add((RectTransform)go.transform);
            }
        }

        toolTipTemplate.text = toolTip;
        toolTipTemplate.gameObject.SetActive(toolTip.Trim() != "");

        activeOptions = 0;
        int totalPossibleUpgrades = possibleUpgrades.Count;
        string listOfTitles = "";

        foreach (RectTransform r in upgradeOptions)
        {
            if (activeOptions < pick && activeOptions < totalPossibleUpgrades)
            {
                r.gameObject.SetActive(true);

                PlayerItemData selected = possibleUpgrades[Random.Range(0, possibleUpgrades.Count)];
                possibleUpgrades.Remove(selected);

                int currentLevel = selected.GenerateRarity(Random.value);

                Image icon = r.Find(IconPath).GetComponent<Image>();
                if (icon) icon.sprite = selected.Icon;

                Image BG = r.Find(BGPath).GetComponent<Image>();
                if (BG) BG.color = selected.GetData(currentLevel).defaultColor;

                Button b = r.Find(buttonPath).GetComponent<Button>();
                if (b)
                {
                    // Set button listeners
                    b.onClick.RemoveAllListeners();
                    b.onClick.AddListener(() => manager.AddGeneral(selected, currentLevel));
                    
                    // Set button hover events
                    EventTrigger hoverTrigger = b.gameObject.AddComponent<EventTrigger>();
                    EventTrigger.Entry entryEnter = new()
                    {
                        eventID = EventTriggerType.PointerEnter
                    };
                    entryEnter.callback.AddListener((eventData) => { OnOptionHover(selected, currentLevel); });
                    hoverTrigger.triggers.Add(entryEnter);

                    listOfTitles += selected.GetDescription();
                }

                if (activeOptions + 1 < pick) listOfTitles += ", ";
                
                activeOptions++;
            }
            else r.gameObject.SetActive(false);
        }

        if (useChatGPT) SetToolTip(listOfTitles);

        RecalculateLayout();
    }

    async void SetToolTip(string options)
    {
        toolTipTemplate.gameObject.SetActive(true);
        string upgradePrompt = "Generate a short and indirect hint from the following upgrade options: " + options + ". Choose one";
        Debug.Log("Prompt:" + upgradePrompt);

        string dummyTip = dummyTips[Random.Range(0, dummyTips.Length)];

        toolTipTemplate.text = await GameManager.instance.AskChatGPT(upgradePrompt, dummyTip);
    }

    void OnOptionHover(PlayerItemData data, int currentLevel)
    {
        upgradeText.text = data.GetData(currentLevel).name;
        upgradeDescription.text = data.GetData(currentLevel).description;
    }

    void RecalculateLayout()
    {
        optionWidth = (rectTransform.rect.width - horizontalLayout.padding.left - horizontalLayout.padding.right - 
            (maxOptions - 1) * horizontalLayout.spacing) ;

        if (activeOptions == maxOptions && toolTipTemplate.gameObject.activeSelf)
            optionWidth /= maxOptions + 1;
        else
            optionWidth /= maxOptions;

        // Set width of buttons
        foreach (RectTransform r in upgradeOptions) {
            if (!r.gameObject.activeSelf) continue;
            r.sizeDelta = new Vector2(optionWidth, r.sizeDelta.y);
        }
    }

    void Update()
    {
        if (lastScreen.x != Screen.width || lastScreen.y != Screen.height) {
            RecalculateLayout();
            lastScreen = new Vector2(Screen.width, Screen.height);
        }
    }

    void Awake()
    {
        horizontalLayout = GetComponentInChildren<HorizontalLayoutGroup>();
        if (toolTipTemplate) toolTipTemplate.gameObject.SetActive(false);
        if (upgradeOptionTemplate) upgradeOptions.Add(upgradeOptionTemplate);

        rectTransform = (RectTransform)transform;
    }

    void Reset()
    {
        upgradeOptionTemplate = (RectTransform)transform.Find("Upgrade Option");
        toolTipTemplate = transform.Find("Tooltip").GetComponentInChildren<TextMeshProUGUI>();
    }
}
