using UnityEngine;

public class CheatSO : ScriptableObject
{
    public string CheatName = "";
    [TextArea(1, 6)]
    public string CheatExplan = "";
    public CheatType cheatType;
    public CheatLevel cheatLevel;
    public PokerTiming cheatTiming;

    public virtual void Execute(PlayerBase player, PlayerBase enemy, PokerTiming timing)
    {
        
    }
}

public enum CheatLevel
{
    Default = 0,
    Lv1,
    Lv2,
    Lv3,
    Lv4,
    Lv5,
}


