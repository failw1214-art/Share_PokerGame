using Cysharp.Threading.Tasks;
using System.Threading.Tasks;
using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;
using System;
using Unity.VisualScripting;

/// <summary>
/// カードの配布や移動を管理するクラス
/// </summary>
public class CardManager : MonoBehaviour
{
    public static CardManager instance;

    private GameObject Player;
    private GameObject Enemy;

    private PlayerUI playerUI;
    private Deck deck;
    private Hand playerHand;
    private Hand enemyHand;
    private Grave grave;
    private HandChecker handChecker;

    public int remain = 52;
    int MAX_CARD = 5;
    int TOTAL_CARDS = 52;
    public int dummyNumber = 99;

    public enum CARD_STATE
    {
        NOT_DRAWED = 0,
        DRAWED,
        DISPOSED,
    }

    public CARD_STATE[] cardState = new CARD_STATE[52];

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

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Player = FindAnyObjectByType<Player>().gameObject;
        Enemy = FindAnyObjectByType<Enemy>().gameObject;

        handChecker = HandChecker.instance;
        deck = Deck.instance;
        grave = Grave.instance;
        playerHand = Player.GetComponent<Hand>();
        enemyHand = Enemy.GetComponent<Hand>();
        playerUI = Player.GetComponent<PlayerUI>();
}

    //初期化　全てのカードをまだ引かれていないステートにする
    public void Initialize()
    {
        for (int i = 0; i < TOTAL_CARDS; i++)
        {
            GoNotDrawed(i);
        }
        remain = TOTAL_CARDS;  //山札を52枚に戻す

        deck.Initialize();
        grave.Initialize();
        playerHand.Initialize();
        enemyHand.Initialize();

    }


    /// /////////////////////////////////////////////////////////
    //ステート変更

    //ドローされていないステートに変更する
    public void GoNotDrawed(int i)
    {
        //ToDeck(i);
        cardState[i] = CARD_STATE.NOT_DRAWED;

    }

    //ドローされたステートに変更する
    public void GoDrawed(int i, Hand Hand)
    {
        ToHand(i, Hand);
        cardState[i] = CARD_STATE.DRAWED;

    }

    //捨て札ステートに変更する
    public void GoDisposed(int i, Hand playerHand)
    {
        if ((i < 0) || (TOTAL_CARDS <= i))
        {
            return;
        }
        ToGrave(i, playerHand);
        cardState[i] = CARD_STATE.DISPOSED;

    }
    /// <summary>
    /// ///////////////////////////////////////////////////
    /// </summary>


    ////////////////////////////////////////////////
    ///カード操作

    //山札をシャッフル
    private void Shuffle()
    {
        for (int i = 0; i < TOTAL_CARDS; i++)
        {
            if (cardState[i] == CARD_STATE.DISPOSED)
            {
                GoNotDrawed(i);
                ToDeck(i);
            }
            remain = TOTAL_CARDS - MAX_CARD;

        }
    }

    //カードを山札から引く
    public int Draw(Hand Hand)
    {
        int cardNo;

        do
        {
            cardNo = (int)UnityEngine.Random.Range(0f, 51f);
        } while (cardState[cardNo] != CARD_STATE.NOT_DRAWED);

        GoDrawed(cardNo, Hand);

        if ((--remain) == 0)
        {
            Shuffle();
        }

        return cardNo;
    }

    //カードのステータスがドロー済みか否か
    public bool Drawed(int no)
    {
        if (cardState[no] == CARD_STATE.NOT_DRAWED)
        {
            return false;
        }
        else
        {
            return true;
        }
    }
    /// //////////////////////////////////////////
    /// s
    /// 

    ///引数Handの手札に5枚のカードを配布する
    ///
    public void CardDistribute(Hand hand)
    {
        for (int j = 0; j < 5; j++)
        {
            hand.HandCards[j] = Draw(hand);
        }
        hand.HandCards.Sort();
        
        //handを活用したポリフォーフィズムを実装しろ
        playerUI.DisplayHand(playerHand.HandCards);
    }

    ///プレイヤーのハンドをすべて捨て、リセットする
    ///
    public void ResetHand(Hand hand)
    {
        int handCount = hand.HandCards.Count;
        for(int i = 0; i < handCount; i++)
        {
            GoDisposed(hand.HandCards[0], hand);
        }

    }

    /// <summary>
    /// 指定された札を交換する
    /// </summary>
    /// <param name="player"></param> 捨てるプレイヤー（自機or敵）
    /// <param name="disposeNums"></param>捨てる札番号（０～４）
    public void ChangeCards(Hand player, List<int> disposeNums)
    {
        for (int i = 0; i < disposeNums.Count; i++)
        {
            player.HandCards.Insert(disposeNums[i] + 1, dummyNumber);
            GoDisposed(player.HandCards[disposeNums[i]], player);
            Draw(player);
        }
        player.HandCards.RemoveAll(s => s.Equals(dummyNumber));
        player.HandCards.Sort();
    }

    /// <summary>
    /// 任意の手札を拾ってくる
    /// 番号のカードが既に引かれているならランダムに持ってくる
    /// </summary>
    /// <param name="disposeID"></param>捨てるカードの要素番号
    /// <param name="getCardNum"></param>カードの番号
    public void ChangeCaradsOnControl(Hand player, int disposeID, int getCardNum)
    {
         player.HandCards.Insert(disposeID + 1, dummyNumber);
         GoDisposed(player.HandCards[disposeID], player);
        if (cardState[getCardNum] == CARD_STATE.NOT_DRAWED)
        {
            DrawOnCheat(player, getCardNum);
        }
        else
        {
            Draw(player);
        }


    }

    //任意のカードを引く
    public int DrawOnCheat(Hand player, int cardNo)
    {
        GoDrawed(cardNo, playerHand);

        if ((--remain) == 0)
        {
            Shuffle();
        }

        return cardNo;
    }

    //インターフェース実装した方がよくね？
    //////////////////////////////////////////////////////
    //デッキ→手札
    private void ToHand(int ID, Hand Hand)
    {
        deck.DeckCards.Remove(ID);
        deck.deck_cards--;
        Hand.HandCards.Add(ID);
        Hand.handcardsNum++;
    }

    //墓地→デッキ
    private void ToDeck(int ID)
    {
        grave.GraveCards.Remove(ID);
        deck.DeckCards.Add(ID);
        deck.deck_cards++;
    }

    //手札→墓地
    private void ToGrave(int ID, Hand hand)
    {
        hand.HandCards.Remove(ID);
        hand.handcardsNum--;
        grave.GraveCards.Add(ID);
        grave.grave_cards++;
    }
    /////////////////////////////////////////////////////
}
