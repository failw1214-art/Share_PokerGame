using UnityEngine;
using TMPro;
using NUnit.Framework;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using System;

/*現在の手札がリーチになっているか判別するクラス
 * リーチの基準は「手札を一枚交換することで、ワンペア以外の役が成り立つハンド」としている
 * リーチの時は、リーチになっている役とその確率を計算する
 * 最も確率が大きい役は代表して扱う
 * 
 * 主にCPUのハンド交換の基準を設けることを目的としたクラスである
 */
public class ReachChecker : MonoBehaviour
{
    private string[] ReachText = new string[7]
    {"FourCards", "FullHouse", "Straight", "Flush", "ThreeCards", "TwoPairs", "None"};

    public static ReachChecker instance;

    [SerializeField] TMP_Text mostProText;
    [SerializeField] TMP_Text percentText;

    private Deck deck;
    private IReach[] reachs = new IReach[]
        {new ReachFourCards(), new ReachFullHouse(), new ReachStraight(), new ReachFlush(),
         new ReachThreeCards(), new ReachTwoPairs(), new ReachNone()};

    private float[] probability = new float[Enum.GetValues(typeof(REACHHAND)).Length];
    private List<int>[] disposeIDs = new List<int>[Enum.GetValues(typeof(REACHHAND)).Length];
    private List<int> notExchangeHands = new List<int>();

    private const int R_FC = (int)REACHHAND.FourCards;
    private const int R_FH = (int)REACHHAND.FullHouse;
    private const int R_ST = (int)REACHHAND.Straight;
    private const int R_FL = (int)REACHHAND.Flush;
    private const int R_TC = (int)REACHHAND.TreeCards;
    private const int R_TP = (int)REACHHAND.TwoPairs;
    private const int R_NONE = (int)REACHHAND.None;


    /// test you no hensuu
    private List<int> disposeNums = new List<int>();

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

    //初期化関数
    public void Initialize()
    {
        mostProText.text = ReachText[R_NONE];
        percentText.text = "0.0%";
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        deck = Deck.instance;
        disposeIDs[R_NONE] = new List<int>() {0, 1, 2, 3, 4};
    }

    //現在のハンドがリーチとなる役を探す
    //返り値は度の手札を捨てれば良いかのみ
    //関数名と返り値どちらも修正する予定
    public List<int> SurveyReach(List<int> hands, POKERHAND HAND)
    {
        var handCards = new List<int>(hands);
        var deckCards = deck.DeckCards;
        probability = new float[System.Enum.GetValues(typeof(REACHHAND)).Length];

        //インターフェース実装しよう
        switch (HAND)
        {
            case POKERHAND.ThreeCards:
                (probability[R_FC], disposeIDs[R_FC]) = reachs[R_FC].DisposeHands(deckCards, handCards);
                (probability[R_FH], disposeIDs[R_FH]) = reachs[R_FH].DisposeHands(deckCards, handCards);
                break;

            case POKERHAND.TwoPairs:
                (probability[R_FH], disposeIDs[R_FH]) = reachs[R_FH].DisposeHands(deckCards, handCards);
                break;

            case POKERHAND.Pair:
                (probability[R_ST], disposeIDs[R_ST]) = reachs[R_ST].DisposeHands(deckCards, handCards);
                (probability[R_FL], disposeIDs[R_FL]) = reachs[R_FL].DisposeHands(deckCards, handCards);
                (probability[R_TC], disposeIDs[R_TC]) = reachs[R_TC].DisposeHands(deckCards, handCards);
                (probability[R_TP], disposeIDs[R_TP]) = reachs[R_TP].DisposeHands(deckCards, handCards);
                break;

            case POKERHAND.NoPair:
                (probability[R_ST], disposeIDs[R_ST]) = reachs[R_ST].DisposeHands(deckCards, handCards);
                (probability[R_FL], disposeIDs[R_FL]) = reachs[R_FL].DisposeHands(deckCards, handCards);
                break;

            default:
                DisplayDoneHand();
                return notExchangeHands;
        }
        //////////////////////////////////////////////////////Debug.Log(string.Join(", ", probability));
        var (maxProbability, handID, potentialHand) = CompareHandValue(probability);
        disposeNums = new List<int>(disposeIDs[handID]);
        //DisplayReach(maxProbability, handID, potentialHand);
        return disposeNums;

    }

    /*全てのリーチ確率を比較し、その最大値を判別する関数
     * 最大値をとる役の名前とその確率、現在の手が0%より高い確率で取りうる役を返す
     * 
     */
    private (float, int, List<int>) CompareHandValue(float[] m_probability)
    {
        var maxP = 0f;
        var handID = R_NONE;
        var m_potential = new List<int>();

        for(int i = 0; i < m_probability.Length; i++)
        {
            if (m_probability[i] > 0)
            {
                m_potential.Add(i);
            }
            if(maxP < m_probability[i])
            {
                maxP = m_probability[i];
                handID = i;
            }
        }

        //全ての確率が0%の時、役がないことを返す
        if(m_potential.Count == 0)
        {
            m_potential.Add(R_NONE);
        }

        return (maxP, handID, m_potential);
    }

    private void DisplayReach(float m_probability, int m_ID, List<int> m_potential)
    {
        var m_hand = "";

        for(int i = 0; i < m_potential.Count; i++)
        {
            m_hand = ReachText[m_potential[i]] + m_hand;
        }
        //handText.text = m_hand;
        mostProText.text = ReachText[m_ID];
        percentText.text = m_probability + "%";
    }

    private void DisplayDoneHand()
    {
        //handText.text = "HAND";
        mostProText.text = "HAND";
        percentText.text = "Done";
    }
}
