using System.Collections.Generic;
using UnityEngine;

public class ReachNone : IReach
{
    public (float, List<int>) DisposeHands(List<int> deckCards, List<int> handCards)
    {
        Debug.LogError("重篤なエラー\n存在しないリーチ番号への参照");
        return (0f, IReach.notExchangeHands);
        throw new System.NotImplementedException();
    }

}
