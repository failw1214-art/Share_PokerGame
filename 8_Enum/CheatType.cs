using System;

public enum CheatType
{
    OnHand,
    Sight,
    Dealer,
}

public static class Enum_CheatType
{
    public static string ToString(CheatType cheatType)
    {
        switch (cheatType)
        {
            case CheatType.OnHand:
                return "手元";
            case CheatType.Sight:
                return "視線";
            case CheatType.Dealer:
                return "ディーラー";
            default:
                throw new InvalidOperationException();
        }
    }
}
