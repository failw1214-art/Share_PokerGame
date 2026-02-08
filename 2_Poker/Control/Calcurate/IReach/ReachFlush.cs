using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR;

public class ReachFlush : IReach
{
    public (float, List<int>) DisposeHands(List<int> deckCards, List<int> handCards)
    {
        var hand = new List<int>(handCards);
        var probability = 0f;
        var disposeID = new List<int>() { 99 };
        var samesuit = 0;
        var maxsuit = 0;

        for (int i = 0; i < hand.Count; i++)
        {
            hand[i] = hand[i] / 13;
        }

        for (int i = 0; i < hand.Count - 1; i++)
        {
            if (hand[i] == hand[i + 1])
            {
                samesuit++;
            }
            else
            {
                samesuit = 0;
            }

            if (maxsuit < samesuit)
            {
                maxsuit = samesuit;
            }
        }

        if (maxsuit == 5)
        {
            return (100f, IReach.notExchangeHands);
        }
        else if (maxsuit < 4)
        {
            return (0f, new List<int> { 0, 1, 2, 3, 4 });
        }

        var modesuit = hand.GroupBy(x => x).OrderByDescending(g => g.Count()).Select(g => g.Key).First();

        for (int i = 0; i < deckCards.Count; i++)
        {
            if (deckCards[i] / 13 != modesuit)
            {
                disposeID[0] = i;
            }
        }

        var count = 0;
        for (int i = 0; i < deckCards.Count; i++)
        {
            if (modesuit == deckCards[i] / 13)
            {
                count++;
            }
        }

        probability = (float)count / (float)deckCards.Count * 100f;

        return (probability, disposeID);
    }
}
