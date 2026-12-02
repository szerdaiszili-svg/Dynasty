using UnityEngine;

[CreateAssetMenu(menuName = "Dynasty/Card")]
public class CardData : ScriptableObject
{
    public string cardName;
    public int gold;
    public int power;
    public int people;
    public int alliance;
    public int church;
    public int harvest;
}
