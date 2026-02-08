using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public interface IReach
{
    protected static List<int> notExchangeHands = new List<int>();

    (float, List<int>) DisposeHands(List<int> deckCards, List<int> handCards);

    protected static float Combination(int m_count, int m_deck, int cangeCards)
    {
        var bunsi = 1f;
        var bunbo = 1f;

        for (int i = 0; i < cangeCards; i++)
        {
            bunsi = (float)bunsi * (float)(m_deck - m_count - i);
            bunbo = (float)bunbo * (float)(m_deck - i);
        }

        if (bunsi / bunbo > 1 || bunbo == 0f)
        {
            Debug.LogError("重篤なエラー\n確率計算のミス");
            return 0f;
        }

        return 1f - bunsi / bunbo;
    }
}


