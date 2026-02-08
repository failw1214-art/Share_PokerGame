using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR;

public class ReachTwoPairs : IReach
{
    public (float, List<int>) DisposeHands(List<int> deckCards, List<int> handCards)
    {
        var m_probability = 0f;
        var disposeID = new List<int>();  ///////////////////////////
        var disposeNum = new List<int>();
        var hand = new List<int>(handCards);

        for (int i = 0; i < hand.Count; i++)
        {
            hand[i] = hand[i] % 13;
        }

        var mode = hand.GroupBy(x => x).OrderByDescending(g => g.Count()).Select(g => g.Key).First();

        for (int i = 0; i < hand.Count; i++)
        {
            if (hand[i] != mode)
            {
                disposeID.Add(i);
                disposeNum.Add(hand[i]);
            }
        }

        var countList = new int[disposeNum.Count];
        for (int i = 0; i < disposeNum.Count; i++)
        {
            var count = 0;
            for (int j = 0; j < deckCards.Count; j++)
            {
                if (disposeNum[i] == deckCards[j] % 13)
                {
                    count++;
                }
            }
            countList[i] = count;
        }

        m_probability = 0f;
        var remainNo = 99;
        for (int i = 0; i < countList.Length; i++)
        {
            var curepro = IReach.Combination(countList[i], deckCards.Count, 2) * 100f;

            if (m_probability < curepro)
            {
                m_probability = curepro;
                remainNo = disposeID[i];
            }
        }

        if (remainNo == 99)
        {
            Debug.LogError("重篤なエラー\n3カード");
            return (0f, IReach.notExchangeHands);
        }
        disposeID.Remove(remainNo);
        return (m_probability, disposeID);
    }
}
