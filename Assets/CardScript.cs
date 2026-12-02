using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CardScript : MonoBehaviour
{
    public CardData data;

    public TextMeshProUGUI cardNameText;
    public TextMeshProUGUI goldText;
    public TextMeshProUGUI powerText;
    public TextMeshProUGUI peopleText;
    public TextMeshProUGUI allianceText;
    public TextMeshProUGUI churchText;
    public TextMeshProUGUI harvestText;

    public void Setup(CardData d)
    {
        data = d;
        cardNameText.text = data.cardName;

        SetStatText(goldText, "Arany", data.gold);
        SetStatText(powerText, "Erõ", data.power);
        SetStatText(peopleText, "Nép", data.people);
        SetStatText(allianceText, "Szövetség", data.alliance);
        SetStatText(churchText, "Egyház", data.church);
        SetStatText(harvestText, "Termés", data.harvest);
    }

    void SetStatText(TextMeshProUGUI text, string label, int value)
    {
        if (value == 0)
        {
            text.gameObject.SetActive(false);
            return;
        }

        text.gameObject.SetActive(true);
        text.text = label + ": " + (value > 0 ? "+" : "") + value;
        text.color = value > 0 ? Color.green : Color.red;
    }

    public void Click()
    {
        GameManager.instance.gold = Mathf.Max(0, GameManager.instance.gold + data.gold);
        GameManager.instance.power = Mathf.Max(0, GameManager.instance.power + data.power);
        GameManager.instance.people = Mathf.Max(0, GameManager.instance.people + data.people);
        GameManager.instance.alliance = Mathf.Max(0, GameManager.instance.alliance + data.alliance);
        GameManager.instance.church = Mathf.Max(0, GameManager.instance.church + data.church);
        GameManager.instance.harvest = Mathf.Max(0, GameManager.instance.harvest + data.harvest);

        GameManager.instance.discardPile.Add(data);
        GameManager.instance.hand.Remove(this);
        Destroy(gameObject);
        GameManager.instance.RepositionHand();
    }
}