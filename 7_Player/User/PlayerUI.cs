using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUI : PlayerUIBase
{
    private List<int> disposeNums;
    //private Player player;

    //交換する手札
    public Toggle[] isDisposed;
    //-Toggleは新たに処理を追加
    public TMP_Text command;
    public TMP_Text state;

    public override void PokerInitialize()
    {
        base.PokerInitialize();
    }

    public override void Initialize()
    {
        command.text = "---";
        state.text = "---";
        OffAllToggle();  
    }

    private void OffAllToggle()
    {
        for (int i = 0; i < isDisposed.Length; i++)
        {
            isDisposed[i].isOn = false;
        }
    }

    public List<int> GetDisposeNums()
    {
        disposeNums = new List<int>();

        for (int i = 0; i < isDisposed.Length; i++)
        {
            if (isDisposed[i].isOn)
            {
                disposeNums.Add(i);
            }
        }

        return disposeNums;
    }

    public void SetCommandText(Player player)
    {
        command.text = player.Command.GetType().Name;

        if (player.Command.GetType() == typeof(ComCheating))
        {
            if(player.ExecuteCheat != null)
            {
                state.text = player.ExecuteCheat.name;
            }
            else
            {
                state.text = "---";
                //Debug.LogError("重篤なエラー\nチートの指定");
            }

        }
        else if(player.Command.GetType() == typeof(ComSeeingThrouhg))
        {
            state.text = Enum_CheatType.ToString(player.SeeCheatType);
        }
    }

    public bool CheckiskeepingHand(int i)
    {
        return isDisposed[i].isOn;
    }

}
