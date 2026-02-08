using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class CheatManager : MonoBehaviour
{    
    //仮置き
    //そのうちゲームの進行を管理するクラス(GameManagerなど)に書き換える
    public int gameLevel = 0;

    public static CheatManager instance;

    [SerializeField] int MAXCHEATBRING = 3;
    [SerializeField] GameObject TogglesParent; //
    [SerializeField] GameObject ToggelPrefab; //
    [SerializeField] CheatSO[] cheats;
    
    private List<CheatSO> selectedCheats;
    private List<CheatSO> availableCheatList;

    public List<CheatSO> AvailableCheatList { get => availableCheatList; set => availableCheatList = value; }
    public List<CheatSO> SelectedCheats { get => selectedCheats; set => selectedCheats = value; }
    public int _MAXCHEATBRING { get => MAXCHEATBRING; set => MAXCHEATBRING = value; }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(this);
        }
    }

    //初期化
    public void Initialize(int gameLevel)
    {
        //チートリストの初期化
        AvailableCheatList = new List<CheatSO>();

        //ゲームレベル以下のチートのみを選択可能にする
        for (int i = 0; i < cheats.Length; i++)
        {
            if ((int)cheats[i].cheatLevel <= gameLevel)
            {
                AvailableCheatList.Add(cheats[i]);
            }
        }

        PrepareUIManager.instance.Initialize(availableCheatList);
    }

    //チートの確定
    public void ConfirmActiveCheats()
    {
        if(selectedCheats　!= null)
        {
            Player.instance.ActiveCheats = selectedCheats;
        }
        else
        {
            Player.instance.ActiveCheats = new List<CheatSO>();
        }
    }
}
