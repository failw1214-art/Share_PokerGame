using UnityEngine;

/// <summary>
/// ポーカーの進行を管理するクラス
/// </summary>
public class PokerManager : MonoBehaviour
{
    public static PokerManager instance;

    private GameObject _Player;
    private GameObject _Enemy;

    [SerializeField] CardManager cardManager;
    [SerializeField] HandChecker handChecker;
    [SerializeField] CommandManager commandManager;
    [SerializeField] CompareHands compareHands;
    [SerializeField] ReachChecker reachChecker;

    private Hand[] hands = new Hand[2];
    private Hand playerHand;
    private Hand enemyHand;

    private PlayerBase[] players = new PlayerBase[2];
    private Player userPlayer;
    private Enemy enemyPlayer;

    private PlayerUIBase[] playerUIs = new PlayerUIBase[2];
    private PlayerUI userUI;
    private EnemyUI enemyUI;

    private int game = 0;
    private int maxgame = 10;
    private bool[] score;

    public int Game { get => game; set => game = value; }
    public int Maxgame { get => maxgame; set => maxgame = value; }
    public bool[] Score { get => score; set => score = value; }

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
        _Player = FindAnyObjectByType<Player>().gameObject;
        _Enemy = FindAnyObjectByType<Enemy>().gameObject;

        playerHand = hands[0] = _Player.GetComponent<Hand>();
        enemyHand = hands[1] = _Enemy.GetComponent<Hand>();

        players[0] = userPlayer = _Player.GetComponent<Player>();
        players[1] = enemyPlayer = _Enemy.GetComponent<Enemy>();

        playerUIs[0] = userUI = _Player.GetComponent<PlayerUI>();
        playerUIs[1] = enemyUI = _Enemy.GetComponent<EnemyUI>();
    }

    //ゲームの初期化
    //ゲームのエントリポイント
    public void PokerInitialize(int gameLevel)
    {
        PokerUIManager.instance.Initialize();
        userPlayer.PokerInitialize();
        enemyPlayer.PokerInitialize();
        cardManager.Initialize();
        handChecker.Initialize();
        commandManager.Initialize();
        reachChecker.Initialize();
        userUI.PokerInitialize();
        enemyUI.PokerInitialize();
        enemyPlayer.SetEnemyState(EnemyManager.instance.EnemyStates[gameLevel]);


        Game = 0;
        score = new bool[Maxgame];

        Initialize();
    }


    private void Initialize()
    {
        PokerUIManager.instance.SetUI(PokerTiming.Beginning);
        commandManager.UpdateCommand(userPlayer.ActiveCheats.Count);

        userUI.Initialize();
        enemyUI.Initialize();

        //ハンドを配る
        for (int i = 0; i < hands.Length; i++)
        {
            //カードを配る
            cardManager.CardDistribute(hands[i]);
            //ハンドの強さを調べる
            players[i].HandStrengh = handChecker.HandCheck(hands[i].HandCards);
            //ハイカードを調べる
            (players[i].Highcard_num, players[i].Highcard_suit) =
                handChecker.HandMaximum(hands[i].HandCards, players[i].HandStrengh);
        }
    }

    /// <summary>
    /// コマンドを確認する
    /// </summary>
    public void ConfirmCommand()
    {
        //プレイヤー側のコマンドの確定
        //=============================================================
        //選択したコマンドを確定する
        userPlayer.Command = commandManager.ConfirmCommand(userPlayer, enemyPlayer);
        //コマンドに応じたステータスをPlayerに保持させる
        userPlayer.Command.Setting(userPlayer, enemyPlayer, PokerTiming.Commanding);
        //コマンドに応じたアクションを実行する
        userPlayer.Command.CommandAction(userPlayer, enemyPlayer, PokerTiming.Commanding);
        //実行するコマンドをUIに表示
         userUI.SetCommandText(userPlayer);
        //=============================================================

        //敵側のコマンドの確定
        //=============================================================
        //何かしらのロジックにより確定
        enemyPlayer.Command = commandManager.ConfirmCommand(enemyPlayer, userPlayer);
        enemyPlayer.Command.Setting(enemyPlayer, userPlayer, PokerTiming.Commanding);
        enemyPlayer.Command.CommandAction(enemyPlayer, userPlayer, PokerTiming.Commanding);
        //=============================================================

        PokerUIManager.instance.SetUI(PokerTiming.Commanding);

    }

    //手札の交換を行う
    //選択したイカサマに応じた手札交換が可能にするコードを書く
    public void ChangeButton()
    {
        Debug.Log("PUSH");
        //プレイヤー側の交換
        //=============================================================
        //交換する手札番号を取得
        userPlayer.DisposeNums = userUI.GetDisposeNums();
        //交換時のコマンド行動(ただの交換もこれで呼び出される)
        //userPlayer.Command.CommandAction(userPlayer, enemyPlayer, PokerTiming.Exchange);
        //交換後の手札の表示
        userUI.DisplayHand(playerHand.HandCards);
        //=============================================================

        //敵側の交換
        //=============================================================
        //交換する手札番号の取得
        //敵のリーチを捨て札を調べる
        enemyPlayer.DisposeNums = reachChecker.SurveyReach
            (enemyHand.HandCards, enemyPlayer.HandStrengh);
        //交換時のコマンド行動(ただの交換もこれで呼び出される)
        //enemyPlayer.Command.CommandAction(enemyPlayer, userPlayer, PokerTiming.Exchange);
        //交換後の手札を隠す
        enemyUI.HideMyCards();
        //=============================================================


        //交換後の役のチェック
        for (int i = 0; i < hands.Length; i++)
        {
            //ハンドの強さを調べる
            players[i].HandStrengh = handChecker.HandCheck(hands[i].HandCards);
            //ハイカードを調べる
            (players[i].Highcard_num, players[i].Highcard_suit) =
                handChecker.HandMaximum(hands[i].HandCards, players[i].HandStrengh);
        }

        PokerUIManager.instance.SetUI(PokerTiming.Exchange);


    }

    //二人の手札を比較する
    //今はボタン押下で呼び出すが、コールされる予定
    public void CompareHand()
    {

        //敵側の手札を表示する
        enemyUI.DisplayHand(enemyHand.HandCards);

        //両プレイヤーの役を表示する
        for(int i = 0; i < playerUIs.Length; i++)
        {
            playerUIs[i].WriteHandScore(players[i].HandStrengh, players[i].Highcard_num);
        }

        //勝者判定(True：プレイヤー勝利　Lose：プレイヤー敗北)
        var winner = compareHands.CompareHand(userPlayer,enemyPlayer);
        score[game] = winner;

        userPlayer.Command.CommandAction(userPlayer, enemyPlayer, PokerTiming.Compare);
        enemyPlayer.Command.CommandAction(enemyPlayer, userPlayer, PokerTiming.Compare);



        for (int i = 0; i < players.Length; i++)
        {
            var u_p = i % players.Length == 0 ? true :false;  //アップデートしているキャラは自キャラか？
            //プレイヤーのステートを更新
            //(第二引数)　自キャラならそのままbool値を渡す、敵キャラなら反転して渡す
            players[i].StateUpdate(players[(i+1)% players.Length], !(winner ^ u_p));
            playerUIs[i].UpdateStateUI(players[i]);
        }

        //勝者を表示する
        PokerUIManager.instance.UpdateResult(winner, game);

        PokerUIManager.instance.SetUI(PokerTiming.Compare);

    }

    //ゲームを初期状態に戻す
    public void Reset()
    {
        game++;

        if (Game == Maxgame ||
            userPlayer.WinCount == 5 ||
            enemyPlayer.WinCount == 5)
        {
            GameSet();
            return;
        }

        //手札をすべて墓地へ送る
        for (int i = 0; i < hands.Length; i++)
        {
            cardManager.ResetHand(hands[i]);
        }
        Initialize();
    }

    public void GameSet()
    {

        Debug.Log("GAME!!!!");
        
    }
}
