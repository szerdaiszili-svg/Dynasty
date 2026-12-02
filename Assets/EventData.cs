using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "NewEvent", menuName = "Dynasty/Event")]
public class EventData : ScriptableObject
{
    public string eventName;
    public string description;
    public List<EventChoice> choices;
}

[System.Serializable]
public class EventChoice
{
    public string choiceText;
    public int gold;
    public int power;
    public int people;
    public int alliance;
    public int church;
    public int harvest;
}