using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class PokerUIManager : MonoBehaviour
{
    public static PokerUIManager instance;

    [SerializeField] CanvasGroup scoreUI;
    [SerializeField] CanvasGroup playerUI;
    [SerializeField] CanvasGroup enemyHandUI;
    [SerializeField] CanvasGroup commandUI;
    [SerializeField] CanvasGroup pokerUI;
    [SerializeField] CanvasGroup compareUI;
    [SerializeField] CanvasGroup resultUI;

    [SerializeField] TMP_Text wineerText;
    [SerializeField] Image[] img_pScore;
    [SerializeField] Image[] img_eScore;

    [SerializeField] Sprite[] sprite_Score;

    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(instance);
        }
    }

    //初期化
    public void Initialize()
    {
        Show(scoreUI);
        Hide(commandUI);
        Hide(pokerUI);
        Hide(enemyHandUI);
        Hide(compareUI);
        Hide(resultUI);

        for (int i = 0; i < img_pScore.Length; i++)
        {
            img_pScore[i].sprite = sprite_Score[2];
            img_eScore[i].sprite = sprite_Score[2];
        }
    }

    //勝敗のテキストを表示する
    public void UpdateResult(bool playerWin, int game)
    {
        if (playerWin == true)
        {
            wineerText.text = "Win!!!!";
            
        }
        else
        {
            wineerText.text = "Lose...";
        }

        img_pScore[game].sprite = sprite_Score[Convert.ToInt32(playerWin)];
        img_eScore[game].sprite = sprite_Score[Convert.ToInt32(!playerWin)];
    }


    public void SetUI(PokerTiming timing)
    {
        // ① 選択解除（超重要）
        EventSystem.current.SetSelectedGameObject(null);

        // ② 全部隠す
        Hide(commandUI);
        Hide(pokerUI);
        Hide(enemyHandUI);
        Hide(compareUI);
        Hide(resultUI);

        // ③ 必要なUIだけ表示
        switch (timing)
        {
            case PokerTiming.Beginning:
                Show(commandUI);
                break;
            case PokerTiming.Commanding:
                Show(pokerUI);
                break;
            case PokerTiming.Exchange:
                Show(enemyHandUI);
                Show(compareUI);
                break;
            case PokerTiming.Compare:
                Show(resultUI);
                break;
        }
    }

    void Show(CanvasGroup cg)
    {
        cg.alpha = 1f;
        cg.interactable = true;
        cg.blocksRaycasts = true;
    }

    void Hide(CanvasGroup cg)
    {
        cg.alpha = 0f;
        cg.interactable = false;
        cg.blocksRaycasts = false;
    }
}
