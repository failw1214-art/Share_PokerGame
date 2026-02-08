using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class TETOTETO : MonoBehaviour
{
    [SerializeField] List<int> hand;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    public void TestButton()
    {
        var (pro, dis) =FullHouseProbability(Deck.instance.DeckCards, hand);
        Debug.Log("PRO : " + pro);
        Debug.Log("DIS : " + string.Join(",", dis));
    }

    // Update is called once per frame

    public (float, List<int>) FullHouseProbability(List<int> m_deck, List<int> m_hand)
    {
        var hand = new List<int>(m_hand);

        for (int i = 0; i < hand.Count; i++)
        {
            hand[i] = hand[i] % 13;
        }

        var frequencyMap = hand.GroupBy(n => n).ToDictionary(g => g.Key, g => g.Count());
        // 最大出現回数を取得
        int maxFrequency = frequencyMap.Values.Max();
        // 最大出現回数を持つすべてのキー（値）を取得
        var modes = frequencyMap.Where(kv => kv.Value == maxFrequency).Select(kv => kv.Key).ToList();
        
        var koukan = new List<int>();
        var sagasu = new List<int>();

        for (int i = 0; i < hand.Count; i++)
        {
            bool kouka = true;
            for (int j = 0; j < modes.Count; j++)
            {
                if (modes[j] == hand[i])
                {
                    kouka = false;
                    break;

                }
            }

            if (kouka)
            {
                koukan.Add(i);
                sagasu.Add(hand[i]);
            }
        }

        var probability = 0f;
        if (modes.Count == 1)
        {
            sagasu = modes;
            var count = 0f;

            for (int m = 0; m < sagasu.Count; m++)
            {
                for (int n = 0; n < m_deck.Count; n++)
                {
                    if (sagasu[m] == m_deck[n] % 13)
                    {
                        count++;
                    }
                }
            }

            probability = (float)count / (float)m_deck.Count * 100f;
        }
        else if(modes.Count == 2)
        {
            var _deck = new int[13];

            for(int k = 0; k < m_deck.Count; k++)
            {
                _deck[m_deck[k] % 13]++;
            }

            for(int l = 0; l < _deck.Length; l++)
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

        return (probability, koukan);
    }
}
