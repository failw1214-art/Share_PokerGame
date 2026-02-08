using UnityEngine;
using TMPro;
using System.Collections.Generic;

/// <summary>
/// プレイヤーのコマンド（アクション）を操作するクラス
/// </summary>
public class CommandManager : MonoBehaviour
{
    public static CommandManager instance;
    [SerializeField] TMP_Dropdown Dropdown;
    [SerializeField] GameObject[] Panels;
    [SerializeField] List<Command> commands;

    private int commandParameter = 3;
    private Command com_Cheat;
    private TMP_Dropdown.OptionData op_Cheat;
    private List<Command> p_com;
    private List<Command> e_com;

    private const int BRAFF = 0;
    private const int POINTOUT = 1;
    private const int CHEAT = 2;
    private const int MAXCOM = 3;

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
        p_com = commands;
        e_com = commands;
    }

    //初期化
    public void Initialize()
    {
        Dropdown.value = 0;
        commandParameter = Dropdown.value;
        com_Cheat = p_com[CHEAT];
        op_Cheat = Dropdown.options[CHEAT];
        DisplayCommandContent(commandParameter);
        for(int i = 0; i < Panels.Length; i++)
        {
            Panels[i].SetActive(false);
        }
    }

    //コマンド選択のドロップダウンで選択したとき呼ばれる
    public void CommandDropdown()
    {
        commandParameter = Dropdown.value;
        DisplayCommandContent(commandParameter);
        CallCommandInitialize(commandParameter);
    }

    //選択したコマンドに応じた初期化
    private void CallCommandInitialize(int m_commandParameter)
    {
        if (m_commandParameter >= p_com.Count) return;
        p_com[m_commandParameter].Initialize();
    }

    //選択したコマンドに応じたUIの表示
    private void DisplayCommandContent(int m_commandParameter)
    {
        for(int i = 0; i < Panels.Length; i++)
        {
            if(i == m_commandParameter)
            {
                Panels[i].SetActive(true);
                continue;
            }

            Panels[i].SetActive(false);
        }
    }

    public void UpdateCommand(int actives)
    {
        if (actives == 0)
        {
            if (!p_com.Contains(com_Cheat)) return;
            p_com.Remove(com_Cheat);
            Dropdown.options.Remove(op_Cheat);

        }
        else
        {
            if (p_com.Count == MAXCOM) return;
            p_com.Add(com_Cheat);
            Dropdown.options.Add(op_Cheat);
        }
    }

    public Command ConfirmCommand(PlayerBase player, PlayerBase enemy)
    {
        if(player.GetType() == typeof(Player))
        {
            commandParameter = Dropdown.value;
            return p_com[commandParameter];
        }
        else
        {
            //敵の戦術決定ルーチン
            var tension = 0f;  //空間の緊張感
            tension = Random.Range(0f, 1f);
            var e_player = (Enemy)player;  //Enemystateのためのアップキャスト
            
            //ペアが出来ていなければ
            if(e_player.HandStrengh == POKERHAND.NoPair)
            {
                //イカサマが選べるか
                var isCheatable = (e_com.Count == MAXCOM) ? true : false;

                if (!isCheatable)
                {
                    //選べなければ強制的に指摘
                    return e_com[POINTOUT];
                }

                //度胸が緊張感を上回ったら
                if(tension < e_player.Enemystate.courage)
                {
                    return e_com[CHEAT];
                }
                else
                {
                    return e_com[POINTOUT];
                }
            }
            else
            {
                //度胸が緊張感を上回ったら
                if (tension < e_player.Enemystate.courage)
                {
                    return e_com[BRAFF];
                }
                else
                {
                    return e_com[POINTOUT];
                }
            }
        }

        //到達不可だがエラー検出のため記載
        Debug.LogError("重篤なエラー\nコマンド指定ミス");
        return e_com[POINTOUT];
    }
}
