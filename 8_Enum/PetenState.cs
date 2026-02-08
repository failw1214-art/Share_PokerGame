using System;

public enum PetenState
{
    Safe = 0,
    Caution = 1,
    Denger = 2,
    Peten = 3,
}

public static class Enum_PetenState
{
    public static string ToString(PetenState petenState)
    {
        switch (petenState)
        {
            case PetenState.Safe:
                return "正々堂々";
            case PetenState.Caution:
                return "挙動不審";
            case PetenState.Denger:
                return "ほぼ黒";
            case PetenState.Peten:
                return "ペテン野郎！";
            default:
                throw new InvalidOperationException();
        }
    }
}
