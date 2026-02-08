using System.Collections.Generic;
using UnityEngine;

public class PlayerBase : MonoBehaviour
{

    private Hand hand; //Handクラス
    public POKERHAND handStrengh = 0;  //自分の手札の役の強さ
    public Command command;  //コマンドクラス
    private int highcard_num = 0;  //手札で最も強力なカードの数字
    private int highcard_suit = 0;  //手札で最も強力なカードのスート
    private List<int> disposeNums = new List<int>();  //交換する手札を番号で管理
    private CheatType seeCheatType;  //指摘する場所
    public List<CheatSO> activeCheats;  //ゲーム中に選択できる全てのイカサマ
    private List<CheatSO> disableCheats;
    private CheatSO executeCheat;  //このゲームで実行するイカサマ
    private float petency = 0.0f;  //現在の疑われゲージ
    private float minPentency = 0.0f;  //疑われゲージの最小値
    private float maxPetency = 1.0f;  //疑われゲージの最大値
    private PetenState petenState = PetenState.Safe;  //現在の疑われステート
    private float varPetency = 0.34f;  //一度疑われる度に変化する量
    private int winCount = 0;

    public POKERHAND HandStrengh { get => handStrengh; set => handStrengh = value; }
    public int Highcard_num { get => highcard_num; set => highcard_num = value; }
    public int Highcard_suit { get => highcard_suit; set => highcard_suit = value; }
    public List<int> DisposeNums { get => disposeNums; set => disposeNums = value; }
    public Command Command { get => command; set => command = value; }
    public Hand Hand { get => hand; set => hand = value; }
    public CheatType SeeCheatType { get => seeCheatType; set => seeCheatType = value; }
    public List<CheatSO> ActiveCheats { get => activeCheats; set => activeCheats = value; }
    public CheatSO ExecuteCheat { get => executeCheat; set => executeCheat = value; }
    public float Petency { get => petency; set => petency = value; }
    public PetenState PetenState { get => petenState; set => petenState = value; }
    public float MaxPetency { get => maxPetency; set => maxPetency = value; }
    public float VarPetency { get => varPetency; set => varPetency = value; }
    public float MinPentency { get => minPentency; set => minPentency = value; }
    public List<CheatSO> DisableCheats { get => disableCheats; set => disableCheats = value; }
    public int WinCount { get => winCount; set => winCount = value; }

    public virtual void PokerInitialize()
    {
        petency = minPentency;
        DisableCheats = new List<CheatSO>();
        ExecuteCheat = null;
        WinCount = 0;
    }

    public void StateUpdate(PlayerBase other, bool isWin)
    {
        var com_other = other.Command;
        var coefficeint = 0;
        if (isWin)
        {
            coefficeint = Command.Win(com_other);
            winCount++;
        }
        else
        {
            coefficeint = Command.Lose(com_other);
        }

        petency = coefficeint * varPetency + petency;
        var newPetenState = PetenState.Safe;

        if(petency < minPentency)
        {
            petency = minPentency;
        }else if(maxPetency < petency)
        {
            petency = maxPetency;
        }

        if(petency == maxPetency)
        {
            newPetenState = PetenState.Peten;
        }else if(maxPetency * 2 / 3 < petency)
        {
            newPetenState = PetenState.Denger;
        }else if(maxPetency / 3 < petency)
        {
            newPetenState = PetenState.Caution;
        }
        else
        {
            newPetenState = PetenState.Safe;
        }

        if((int)PetenState < (int)newPetenState)
        {
            //使用不可イカサマ追加
            if (ExecuteCheat == null)
            {
                if (0 < activeCheats.Count)
                {
                    //一番最初の要素を順々に抜いてくね
                    DisableCheats.Add(ActiveCheats[0]);
                    ActiveCheats.Remove(DisableCheats[DisableCheats.Count - 1]); //最後の要素を削除
                }

            }
            else
            {
                DisableCheats.Add(ExecuteCheat);
                ActiveCheats.Remove(ExecuteCheat); //最後の要素を削除

            }
        }
        else if((int)newPetenState < (int)PetenState)
        {
            //使用可能イカサマの復活
            activeCheats.Add(DisableCheats[DisableCheats.Count - 1]);
            //使用不可イカサマの減算
            DisableCheats.RemoveAt(DisableCheats.Count-1); //最後の要素を削除
        }
        PetenState = newPetenState;

    }
}
