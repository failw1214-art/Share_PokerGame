using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class ReachStraight : IReach
{
    public (float, List<int>) DisposeHands(List<int> deckCards, List<int> handCards)
    {
        var hand = new List<int>(handCards);
        var survayNum = new List<int>();
        var probability = 0f;
        var disposeID = new List<int>() { 99 };
        var reachID = 99;
        var maxconsecutive = 0;
        var numberCount = new int[13];

        //数字のみに変換
        for (int i = 0; i < hand.Count; i++)
        {

            numberCount[hand[i] % 13]++;
        }

        for (int i = 0; i < hand.Count; i++)
        {
            hand[i] = hand[i] % 13;
        }

        var straightCount = new int[10];
        reachID = 99;

        //1~10から始まるストレートそれぞれで、該当するカードが何枚出現するか
        //ex hand = {6, 7, 9, 10,11} のとき
        //6のストレートになりうる値は 6, 7, 8, 9, 10
        //今回では上記の値のうち{6, 7, 9, 10}が該当する
        //なので straightCount[6-1] = 4
        for (int i = 0; i < 10; i++)
        {
            straightCount[i] = 0;

            if (numberCount[i] != 0)
            {
                for (int j = 0; j < hand.Count; j++)
                {
                    if (numberCount[(i + j) % 13] != 0)
                    {
                        straightCount[i]++;
                    }
                }

                if (reachID == 0)
                {
                    if (maxconsecutive < straightCount[i])
                    {
                        maxconsecutive = straightCount[i];
                        reachID = i;
                    }
                }
                else
                {
                    if (maxconsecutive <= straightCount[i])
                    {
                        maxconsecutive = straightCount[i];
                        reachID = i;
                    }
                }


            }

            if (maxconsecutive == 5)
            {
                return (100f, IReach.notExchangeHands);
            }

        }

        //11-Aの連番を調べる(x, 11, 12, 13, A)
        //上記の方法だと11開始の時、2をストレートに含めてしまうので例外的に処理
        var exceptionCount = 0;
        for (int k = 10; k < 14; k++)
        {
            if (numberCount[k % 13] != 0)
            {
                exceptionCount++;
            }
        }

        if (maxconsecutive <= exceptionCount)
        {
            maxconsecutive = exceptionCount;
            reachID = 10;
        }

        //4以下ならリーチでないので0%として返す
        if (maxconsecutive < 4) return (0f, new List<int> { 0, 1, 2, 3, 4 });


        for (int L = reachID; L < hand.Count + reachID; L++)
        {
            var onHand = false;
            for (int m = 0; m < hand.Count; m++)
            {
                if (L % 13 == hand[m])
                {
                    onHand = true;
                    break;
                }
            }

            if (!onHand)
            {

                if (L < 14)
                {
                    survayNum = new List<int>() { L % 13 };
                }
                else
                {
                    survayNum = new List<int>();
                }


                if (reachID > 0 && L == hand.Count + reachID - 1)
                {
                    survayNum.Add(reachID - 1);
                }
            }
        }


        for (int r = 0; r < hand.Count; r++)
        {
            if (1 < numberCount[hand[r]])
            {
                disposeID[0] = r;
                break;
            }

            if (reachID == 10)
            {
                if (0 < hand[r] && hand[r] < reachID)
                {
                    disposeID[0] = r;
                    break;
                }
            }
            else
            {
                if (!(reachID <= hand[r] && hand[r] < reachID + hand.Count))
                {
                    disposeID[0] = r;
                    break;
                }
            }
        }

        var count = 0;
        for (int n = 0; n < survayNum.Count; n++)
        {
            for (int p = 0; p < deckCards.Count; p++)
            {
                if (survayNum[n] == deckCards[p] % 13)
                {
                    count++;
                }
            }
        }

        for (int q = 0; q < survayNum.Count; q++)
        {
            if (survayNum[q] > 13)
            {
                Debug.LogError("重篤なエラー\n探索数ミス " + q + "番目");
            }
        }

        if (disposeID[0] < 0 || 4 < disposeID[0])
        {
            Debug.LogError("重篤なエラー\n捨て札指定ミス");
        }

        probability = (float)count / (float)deckCards.Count * 100f;
        return (probability, disposeID);
        throw new System.NotImplementedException();
    } 
}
