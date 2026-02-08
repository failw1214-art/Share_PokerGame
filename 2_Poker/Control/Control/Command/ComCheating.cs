using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;


public class ComCheating : Command
{
    private Player player;

    [SerializeField] ToggleGroup ToggleGroup;
    [SerializeField] GameObject ToggelPrefab;
    private List<Toggle> toggles;
    private  GameObject[] _tg;
    private GameObject ToggleParent;
    private int MAX_TOGGLES = 3;

    private void Start()
    {
        player = Player.instance;
    }

    public override void Initialize()
    {

        if(ToggleParent == null)
        {
            ToggleParent = GameObject.Find("CheatingPanel");
        }

        if (_tg != null)
        {
            foreach (var tg in _tg)
            {
                Destroy(tg);
            }
        }

        _tg = new GameObject[player.ActiveCheats.Count];
        toggles = new List<Toggle>();
        for (int i = 0; i < player.ActiveCheats.Count; i++)
        {
            var tg = Instantiate(ToggelPrefab);
            _tg[i] = tg;
            tg.transform.SetParent(ToggleParent.transform, false);
            toggles.Add(tg.GetComponent<Toggle>());
            toggles[i].group = ToggleGroup;
        }

        for (int i = 0; i < MAX_TOGGLES; i++)
        {
            if(i >= _tg.Length)
            {
                break;
            }

            _tg[i].GetComponent<Toggle>().isOn = false;
            var label = _tg[i].transform.Find("Label");     
            var explain = _tg[i].transform.Find("Text (TMP)");

            label.GetComponent<Text>().text = player.ActiveCheats[i].CheatName;
            explain.GetComponent<TMP_Text>().text = player.ActiveCheats[i].CheatExplan;

        }
    }

    public override void Setting(PlayerBase player, PlayerBase enemy, PokerTiming timing)
    {
        if(player.GetType() == typeof(Player))
        {
            for(int i = 0; i<toggles.Count; i++)
            {
                if (toggles[i].isOn)
                {
                    player.ExecuteCheat = player.ActiveCheats[i];
                    return;
                }
            }

            player.ExecuteCheat = null;
        }
        else
        {
            if(player.ActiveCheats.Count == 0)
            {
                player.ExecuteCheat = null;
                return;
            }
            int rand = Random.Range(0, player.ActiveCheats.Count);
            player.ExecuteCheat = player.ActiveCheats[rand];
        }

    }

    public override void CommandAction(PlayerBase player, PlayerBase enemy, PokerTiming timing)
    {
        if (player.ExecuteCheat == null)
        {
            base.CommandAction(player, enemy, timing);
        }
        else
        {
            ///
            /// Ç±Ç±ÇèCê≥ÇµÇƒÇ¢Ç±Ç§
            /// player ->aru
            /// enemy ->aru
            /// timing ->aru
            /// player.ExecuteCheat ->aru
            /// ExcuteÇ™åƒÇ—èoÇπÇƒÇ¢Ç»Ç¢ÅH
            ///

            Debug.Log("player " + player
                + "\n" + "enmey " + enemy
                + "\n" + "timing " + timing
                + "\n" + "cheat" + player.ExecuteCheat);


            player.ExecuteCheat.Execute(player, enemy, timing);
        }
    }

    public override int Win(Command com)
    {
        return base.Win(com);
    }

    public override int Lose(Command com)
    {
        if (com.GetType() == typeof(ComSeeingThrouhg))
        {
            return 1;
        }
        else
        {
            return base.Lose(com);
        }
    }
}
