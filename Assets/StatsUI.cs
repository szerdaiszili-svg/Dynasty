using UnityEngine;
using TMPro;

public class StatsUI : MonoBehaviour
{
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI powerText;
    public TextMeshProUGUI peopleText;
    public TextMeshProUGUI allianceText;
    public TextMeshProUGUI roundText;
    public TextMeshProUGUI churchText;
    public TextMeshProUGUI harvestText;

    void Start()
    {
        RectTransform roundRect = roundText.GetComponent<RectTransform>();
        roundRect.anchorMin = new Vector2(0, 1);
        roundRect.anchorMax = new Vector2(0, 1);
        roundRect.pivot = new Vector2(0, 1);
        roundRect.anchoredPosition = new Vector2(10f, -10f);
        roundRect.sizeDelta = new Vector2(150f, 40f);
        roundText.alignment = TextAlignmentOptions.Left;
    }

    void Update()
    {
        UpdateStatText(goldText, "Arany", GameManager.instance.gold);
        UpdateStatText(powerText, "Erő", GameManager.instance.power);
        UpdateStatText(peopleText, "Nép", GameManager.instance.people);
        UpdateStatText(allianceText, "Szövetség", GameManager.instance.alliance);
        UpdateStatText(churchText, "Egyház", GameManager.instance.church);
        UpdateStatText(harvestText, "Termés", GameManager.instance.harvest);
        roundText.text = "Kör: " + GameManager.instance.round;
    }

    void UpdateStatText(TextMeshProUGUI text, string label, int value)
    {
        text.text = label + ": " + value;

        if (value <= 10)
        {
            text.color = Mathf.Sin(Time.time * 10f) > 0
                ? Color.red
                : Color.white;
        }
        else if (value <= 20)
        {
            text.color = Color.red;
        }
        else
        {
            text.color = Color.white;
        }
    }

    
}