using UnityEngine;
using System.Collections.Generic;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public int round = 0;

    public GameObject gameOverPanel;
    public Transform cardParent;

    public List<CardData> deck;   
    public GameObject cardPrefab;
    public List<CardScript> hand = new List<CardScript>();
    public List<CardData> discardPile = new List<CardData>();

    [System.NonSerialized]
    public int gold = 50;

    [System.NonSerialized]
    public int power = 50;

    [System.NonSerialized]
    public int people = 50;

    [System.NonSerialized]
    public int alliance = 50;

    [System.NonSerialized]
    public int church = 50;

    [System.NonSerialized]
    public int harvest = 50;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        Application.targetFrameRate = 30;
    }

    public void OnClick()
    {
        round++;
        DrawCards(5);
    }

    public void DrawCards(int count)
    {
        foreach (var card in hand)
        {
            discardPile.Add(card.data);
            Destroy(card.gameObject);
        }
        hand.Clear();

        for (int i = 0; i < count; i++)
        {
            if (deck.Count == 0)
            {
                if (discardPile.Count == 0) break;
                deck.AddRange(discardPile);
                discardPile.Clear();
                Debug.Log("Pakli újrakeveredett!");
            }

            int randomIndex = Random.Range(0, deck.Count);
            CardData data = deck[randomIndex];
            deck.RemoveAt(randomIndex);

            GameObject obj = Instantiate(cardPrefab, cardParent);
            CardScript card = obj.GetComponent<CardScript>();
            card.Setup(data);
            hand.Add(card);
        }

        RepositionHand();
    }

    public void RepositionHand()
    {
        float spacing = 200f;
        float startX = -(hand.Count - 1) * spacing / 2f;

        for (int i = 0; i < hand.Count; i++)
        {
            RectTransform rect = hand[i].GetComponent<RectTransform>();

            if (rect != null)
            {
                rect.anchoredPosition = new Vector2(startX + i * spacing, 0f);
            }
            else
            {
                Debug.LogError("A cardPrefab NEM UI elem! Nincs rajta RectTransform!");
            }
        }

    }

    void Update()
    {
        if (gold <= 0 || power <= 0 || people <= 0 || alliance <= 0 || church <= 0 || harvest <= 0 && gameOverPanel.activeSelf == false)
        {
            GameOver();
        }
    }

    void GameOver()
    {
        gameOverPanel.SetActive(true);
        Debug.Log("Game Over!");
    }
}
