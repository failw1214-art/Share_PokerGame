using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ReachFourCards : IReach
{
    public (float, List<int>) DisposeHands(List<int> deckCards, List<int> handCards)
    {
        var m_probability = 0f;
        var disposeID = new List<int>();  ///////////////////////////
        var count = 0;
        var hand = new List<int>(handCards);

        for (int i = 0; i < hand.Count; i++)
        {
            hand[i] = hand[i] % 13;
        }

        //Å•p’l‚ð‹‚ß‚é
        var mode = hand.GroupBy(x => x).OrderByDescending(g => g.Count()).Select(g => g.Key).First();

        for (int i = 0; i < hand.Count; i++)
        {
            if (hand[i] != mode)
            {
                disposeID.Add(i);
            }
        }

        for (int i = 0; i < deckCards.Count; i++)
        {
            if (deckCards[i] % 13 == mode)
            {
                count++;
            }
        }

        m_probability = IReach.Combination(count, deckCards.Count, disposeID.Count) * 100f;
        return (m_probability, disposeID);
        throw new System.NotImplementedException();
    }
}
