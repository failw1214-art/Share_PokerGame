using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.XR;

public class ReachFullHouse : IReach
{
    public (float, List<int>) DisposeHands(List<int> deckCards, List<int> handCards)
    {
        var hand = new List<int>(handCards);

        for (int i = 0; i < hand.Count; i++)
        {
            hand[i] = hand[i] % 13;
        }

        var frequencyMap = hand.GroupBy(n => n).ToDictionary(g => g.Key, g => g.Count());
        // 最大出現回数を取得
        int maxFrequency = frequencyMap.Values.Max();
        // 最大出現回数を持つすべてのキー（値）を取得
        var modes = frequencyMap.Where(kv => kv.Value == maxFrequency).Select(kv => kv.Key).ToList();

        var disposeID = new List<int>();
        var disposeCardsNum = new List<int>();

        for (int i = 0; i < hand.Count; i++)
        {
            bool isExcanged = true;
            for (int j = 0; j < modes.Count; j++)
            {
                if (modes[j] == hand[i])
                {
                    isExcanged = false;
                    break;

                }
            }

            if (isExcanged)
            {
                disposeID.Add(i);
                disposeCardsNum.Add(hand[i]);
            }
        }

        var probability = 0f;
        if (modes.Count == 1)
        {
            disposeCardsNum = modes;
            var count = 0f;

            for (int m = 0; m < disposeCardsNum.Count; m++)
            {
                for (int n = 0; n < deckCards.Count; n++)
                {
                    if (disposeCardsNum[m] == deckCards[n] % 13)
                    {
                        count++;
                    }
                }
            }

            probability = (float)count / (float)deckCards.Count;
        }
        else if (modes.Count == 2)
        {
            var _deck = new int[13];

            for (int k = 0; k < deckCards.Count; k++)
            {
                _deck[deckCards[k] % 13]++;
            }

            for (int l = 0; l < _deck.Length; l++)
            {
                if (modes[0] == l)
                {
                    continue;
                }

                var l_probability = (float)(_deck[l] * (_deck[l] - 1)) / (float)(_deck.Length / (_deck.Length - 1));
                probability = probability + l_probability;
            }
        }
        else
        {
            Debug.LogError("予期しないエラー\n予期しない最大値");
        }

        probability = probability * 100f;

        return (probability, disposeID);
        throw new System.NotImplementedException();
    }
}
