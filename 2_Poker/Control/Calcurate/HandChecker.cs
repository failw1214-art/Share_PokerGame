using UnityEngine;
using TMPro;
using NUnit.Framework;
using System.Collections.Generic;
using System;
using Cysharp.Threading.Tasks;
using System.Linq;

public class HandChecker : MonoBehaviour
{
    public static HandChecker instance;
    private POKERHAND Hand;

    private const string NP = "No Pair";
    private const string  P = "Pair";
    private const string TP = "Two Pair";
    private const string TC = "Three Cards";
    private const string FC = "Four Cards";
    private const string FL = "Flush";
    private const string ST = "Straight";
    private const string FH = "Full House";

    private bool straight= false;
    private bool flush = false;
    private bool s_royal = false;
    private bool f_royal = false;
    private int maxsameNum = 0;
    private int kindNum = 0;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    //初期化
    public void Initialize()
    {
        Hand = POKERHAND.NoPair;
        
    }

    /// <summary>
    /// 現在の手札が持つ役を調べる
    /// </summary>
    /// <param name="hands"></param>手札
    /// <returns></returns>
    public POKERHAND HandCheck(List<int> hands)
    {
        straight = false;
        flush = false;
        s_royal = false;
        f_royal = false;
        maxsameNum = 0;
        kindNum = 0;

        var handNum = new int[5];
        var handsuit = new int[5];

        for (int i = 0; i < hands.Count; i++)
        {
            handNum[i] = hands[i] % 13;
            handsuit[i] = hands[i] / 13;
        }

        straight = CheckStraight(handNum);
        flush = CheckFlush(handsuit);
        (maxsameNum, kindNum) = CheckPair(handNum);
        DecideHand();

        return Hand;
    }

    //ストレートの判定
    //ストレートならtrue
    private bool CheckStraight(int[] numberOfHands)
    {
        var numberCount = new int[13];

        for(int i = 0; i < numberOfHands.Length; i++)
        {
            numberCount[numberOfHands[i]]++;
        }

        var straightCount = new int[10];

        for(int i = 0; i < 10; i++)
        {
            straightCount[i] = 0;

            if (numberCount[i] != 0)
            {
                for(int j = 0; j < numberOfHands.Length; j++)
                {
                    if (numberCount[(i+j) % 13] != 0)
                    {
                        straightCount[i]++;
                    }
                }

                if(straightCount[i] == 5)
                {
                    if(i == 9)
                    {
                        s_royal = true;
                    }

                    return true;
                }
            }

        }
        return false;
        
    }

    //フラッシュの判定
    //フラッシュならtrue
    private bool CheckFlush(int[] suitOfHands)
    {
        int samesuit = 0;
        for (int i = 0; i < suitOfHands.Length - 1; i++)
        {
            if (suitOfHands[i] == suitOfHands[i + 1])
            {
                samesuit++;
            }
            else
            {
                return false;
            }

            if (samesuit == 4)
            {
                if (suitOfHands[i] == 0)
                {
                    f_royal = true;
                }

                return true;
            }
        }

        return false;
    }

    //同数カードの判定
    //登場したカードの種類と最大の出現回数の二つでペアやスリーカード類の判別可能
    private (int, int) CheckPair(int[] hands)
    {
        Array.Sort(hands);
        var sameNum = 0;
        var maxsameNum = 0;
        var kindNum = 1;

        for(int i = 0; i < hands.Length - 1; i++)
        {
            if (hands[i] == hands[i + 1])
            {
                sameNum++;
            }
            else
            {
                sameNum = 0;
                kindNum++;
            }

            if(maxsameNum < sameNum)
            {
                maxsameNum = sameNum;
            }
        }

        return (maxsameNum, kindNum);
    }

    //ハンドを決定する
    async void DecideHand()
    {
        Hand = POKERHAND.NoPair;

        if(straight && flush)
        {
            if (s_royal && f_royal)
            {
                Hand = POKERHAND.RoyalStraightFlush;
            }
            else
            {
                Hand = POKERHAND.StraightFlush;
            }
        }
        else if(straight)
        {
            Hand = POKERHAND.Straight;
        }else if (flush)
        {
            Hand = POKERHAND.Flush;
        }else if(kindNum == 2)
        {
            if(maxsameNum == 3)
            {
                Hand = POKERHAND.FourCards; ;
            }
            else
            {
                Hand = POKERHAND.FullHouse;
            }
        }
        else if(kindNum == 3)
        {
            if(maxsameNum == 2)
            {
                Hand = POKERHAND.ThreeCards;
            }
            else
            {
                Hand = POKERHAND.TwoPairs;
            }
        }else if(kindNum == 4)
        {
            Hand = POKERHAND.Pair;
        }
        else if(kindNum == 5)
        {
            Hand = POKERHAND.NoPair;
        }
        else
        {
            Hand = POKERHAND.NoPair;
            Debug.LogError("重篤なエラー\n役判定エラー");
        }

        await UniTask.Delay(10);

        //DisplayHandScore(Hand);
    }

    //分離した方がいいかもね
    //ハイカードの最大値とスートを調べる
    public (int, int) HandMaximum(List<int> hand, POKERHAND handStrenght)
    {
        var max = 0;
        var suit = 0;

        switch (handStrenght)
        {
            case POKERHAND.RoyalStraightFlush:
            case POKERHAND.StraightFlush:
            case POKERHAND.Straight:
            case POKERHAND.Flush:
            case POKERHAND.NoPair:
                (max, suit) = Maximum_NoPair(hand);
                break;
            case POKERHAND.FourCards:
            case POKERHAND.ThreeCards:
            case POKERHAND.TwoPairs:
            case POKERHAND.FullHouse:
            case POKERHAND.Pair:
                (max, suit) = Maximum_SameCards(hand);
                break;
            default:
                Debug.LogError("重篤なエラー\n役参照の失敗");
                break;
        }

        return (max, suit);
    }

    private (int, int) Maximum_NoPair(List<int> hand)
    {
        var m_hand = new List<int>(hand);
        for (int i = 0; i < hand.Count; i++)
        {
            m_hand[i] = (hand[i] + 12) % 13;
        }

        var m_max = m_hand[0];
        var m_suit = hand[0] / 13;
        for (int i = 1; i < m_hand.Count; i++)
        {
            if (m_max <= m_hand[i])
            {
                m_max = m_hand[i];
                m_suit = hand[i] / 13;
            }
        }

        return (m_max, m_suit);
    }

    private (int, int) Maximum_SameCards(List<int> hand)
    {
        var m_hand = new List<int>(hand);
        for (int i = 0; i < hand.Count; i++)
        {
            m_hand[i] = (hand[i] + 12) % 13;
        }

        m_hand.Sort();
        var m_max = 0;
        var m_suit = 0;
        for(int i = 0; i < m_hand.Count; i++)
        {
            var current = m_hand[i];
            for (int j = i+1; j < m_hand.Count; j++)
            {
                if(current == m_hand[j])
                {
                    if(current >= m_max)
                    {
                        m_max = current;
                        m_suit = hand[j] / 13;
                    }
                }
            }
        }

        return (m_max, m_suit);
    }

    //分離出来たらいいね
    /*
    void DisplayHandScore(POKERHAND _hand)
    {
        var m_handText = NP;
        switch (_hand)
        {
            case POKERHAND.RoyalStraightFlush:
                m_handText = "Royal" + ST + FL;
                break;
            case POKERHAND.StraightFlush:
                m_handText = ST + FL;
                break;
            case POKERHAND.Straight:
                m_handText = ST;
                break;
            case POKERHAND.Flush:
                m_handText = FL;
                break;
            case POKERHAND.FourCards:
                m_handText = FC;
                break;
            case POKERHAND.FullHouse:
                m_handText = FH;
                break;
            case POKERHAND.ThreeCards:
                m_handText = TC;
                break;
            case POKERHAND.TwoPairs:
                m_handText = TP;
                break;
            case POKERHAND.Pair:
                m_handText = P;
                break;
            case POKERHAND.NoPair:
                m_handText = NP;
                break;
            default:
                Debug.LogError("重篤なエラー\n存在しない役");
                break;
        }
    }*/
}
