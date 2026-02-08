using UnityEngine;
using TMPro;
using UnityEngine.UI;
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine.EventSystems;
using Unity.VisualScripting;

public class PrepareUIManager : MonoBehaviour
{
    public static PrepareUIManager instance;

    [SerializeField] GameObject TogglesParent;
    [SerializeField] GameObject ToggelPrefab;
    [SerializeField] TMP_Text t_cName;
    [SerializeField] TMP_Text t_cExplain;
    [SerializeField] TMP_Text t_cType;

    private List<CheatSO> c_acts;
    private GameObject[] activeToggle;
    private Toggle[] cheatToggles;
    private Button[] cExplainButton;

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
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Initialize(List<CheatSO> availableCheatList)
    {
        c_acts = availableCheatList;
        //トグルの破棄
        if (activeToggle != null)
        {
            foreach (var tg in activeToggle)
            {
                Destroy(tg);
            }
        }

        //アクティブなトグル・トグルオブジェクトの初期化
        cheatToggles = new Toggle[c_acts.Count];
        activeToggle = new GameObject[c_acts.Count];
        cExplainButton = new Button[c_acts.Count];

        //トグルUIに選択可能なチートを表示する
        for (int i = 0; i < c_acts.Count; i++)
        {
            //オブジェクトの初期化
            var tg = Instantiate(ToggelPrefab);
            activeToggle[i] = tg;
            tg.transform.SetParent(TogglesParent.transform, false);
            //チート名を表示させる
            var label = activeToggle[i].transform.Find("Label").gameObject;
            label.GetComponent<Text>().text = c_acts[i].CheatName;

            //トグルの初期化
            cheatToggles[i] = tg.GetComponent<Toggle>();
            cheatToggles[i].isOn = false;
            cheatToggles[i].onValueChanged.AddListener((isOn) => TurnOnToggle()); //イベントトリガーの登録

            //ボタンの取得
            var buttonObj = activeToggle[i].transform.Find("Button").gameObject;
            cExplainButton[i] = buttonObj.GetComponent<Button>();
            cExplainButton[i].onClick.AddListener(() => SetExpalinUI());
        }

        t_cName.text = "---";
        t_cExplain.text = "---";
        t_cType.text = "---";
    }


    //トグルがOn/Offされる度にこのメソッドが呼ばれる
    //トグルがOnにされるとき、MAXCHEATBRING以下なら登録
    //より多ければOnにせず、エラーメッセージを返す
    public void TurnOnToggle()
    {
        var selectedToggle = EventSystem.current.currentSelectedGameObject; //選択したトグルObjを取得
        var selectedToggleComponent = selectedToggle.GetComponent<Toggle>(); //トグルコンポーネント取得
        var selectedCheats = new List<CheatSO>();
        var selectedSO = ScriptableObject.CreateInstance<CheatSO>();

        for (int i = 0; i < cheatToggles.Length; i++)
        {
            //選択したトグルからチートを取得
            if (selectedToggleComponent == cheatToggles[i])
            {
                selectedSO = c_acts[i];
            }

            //選択されたトグルを選択済みリストに追加
            if (cheatToggles[i].isOn == true)
            {
                selectedCheats.Add(c_acts[i]);
            }

            //選択済みの数が規定以上ならば元に戻す
            if (selectedCheats.Count > CheatManager.instance._MAXCHEATBRING)
            {
                selectedToggle.GetComponent<Toggle>().isOn = false;
                selectedCheats.Remove(selectedSO);
                break;
            }
        }

        CheatManager.instance.SelectedCheats = selectedCheats;
    }

    public void SetExpalinUI()
    {
        var selectedObj = EventSystem.current.currentSelectedGameObject; //選択したトグルObjを取得
        var selectedButton = selectedObj.GetComponent<Button>(); //トグルコンポーネント取得
        var selectedSO = ScriptableObject.CreateInstance<CheatSO>();

        for (int i = 0; i < cExplainButton.Length; i++)
        {
            if(selectedButton == cExplainButton[i])
            {
                selectedSO = c_acts[i];
                break;
            }
        }

        if(selectedSO == null)
        {
            t_cName.text = "---";
            t_cExplain.text = "---";
            t_cType.text = "---";
            return;
        }

        t_cName.text = selectedSO.CheatName;
        t_cExplain.text = selectedSO.CheatExplan;
        t_cType.text = Enum_CheatType.ToString(selectedSO.cheatType);
    }


}
