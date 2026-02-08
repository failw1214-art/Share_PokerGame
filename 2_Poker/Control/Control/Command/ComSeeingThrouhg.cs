using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class ComSeeingThrouhg : Command
{
    [SerializeField] ToggleGroup ToggleGroup;
    [SerializeField] GameObject ToggelPrefab;
    private List<Toggle> toggles;
    private GameObject[] _tg;
    private GameObject ToggleParent;

    public override void Initialize()
    {
        if (ToggleParent == null)
        {
            ToggleParent = GameObject.Find("SeeingPanel");
        }

        if (_tg != null)
        {
            foreach (var tg in _tg)
            {
                Destroy(tg);
            }
        }

        _tg = new GameObject[Enum.GetValues(typeof(CheatType)).Length];
        toggles = new List<Toggle>();

        for (int i = 0; i < _tg.Length; i++)
        {
            var tg = Instantiate(ToggelPrefab);
            _tg[i] = tg;
            tg.transform.SetParent(ToggleParent.transform, false);
            toggles.Add(tg.GetComponent<Toggle>());
            toggles[i].group = ToggleGroup;

            var label = _tg[i].transform.Find("Label");
            label.GetComponent<Text>().text = Enum_CheatType.ToString((CheatType)i);

        }

    }

    public override void Setting(PlayerBase player, PlayerBase enemy, PokerTiming timing)
    {
        if(player.GetType() == typeof(Player))
        {
            for (int i = 0; i < toggles.Count; i++)
            {
                if (toggles[i].isOn)
                {
                    player.SeeCheatType = (CheatType)i;
                    return;
                }
            }

            Debug.LogError("重篤なエラー\n実行されない処理");
        }
        else
        {
            int rand = Random.Range(0, 3); //3=コマンドの数
            player.SeeCheatType = (CheatType)rand;
        }



    }

    public override void CommandAction(PlayerBase player, PlayerBase enemy, PokerTiming timing)
    {
        if(timing == PokerTiming.Compare
        && enemy.Command.GetType() == typeof(ComCheating)
        && player.SeeCheatType == enemy.ExecuteCheat.cheatType)
        {
            PokerManager.instance.GameSet();
            return;
        }

        //全ての手札を交換する
        if(timing == PokerTiming.Exchange)
        {
            CardManager.instance.ChangeCards(player.Hand, new List<int>() {0, 1, 2, 3, 4 });
        }
    }

    public override int Win(Command com)
    {
        return base.Win(com);
    }

    public override int Lose(Command com)
    {
        if(com.GetType() == typeof(ComNothing))
        {
            return 1;
        }
        else
        {
            return base.Lose(com);
        }
    }
}
