using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR;

public class ReachThreeCards : IReach
{
    public (float, List<int>) DisposeHands(List<int> deckCards, List<int> handCards)
    {
        var m_probability = 0f;
        var disposeID = new List<int>();  ///////////////////////////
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
            }
        }

        var count = 0;
        for (int j = 0; j < deckCards.Count; j++)
        {
            if (mode == deckCards[j] % 13)
            {
                count++;
            }
        }

        m_probability = IReach.Combination(count, deckCards.Count, disposeID.Count) * 100f;

        return (m_probability, disposeID);
        throw new System.NotImplementedException();
    }
}
