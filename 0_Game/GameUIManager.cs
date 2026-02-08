using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

/// <summary>
/// ゲームの進行に欠かせないUIを管理するクラス
/// </summary>
public class GameUIManager : MonoBehaviour
{
    public static GameUIManager instance;

    //[SerializeField] CanvasGroup beginingCanvas;
    //[SerializeField] CanvasGroup talkingCanvas;
    [SerializeField] CanvasGroup preparingCanvas;
    [SerializeField] CanvasGroup playingCanvas;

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

    private void Start()
    {
        Show(preparingCanvas);
        Hide(playingCanvas);
    }

    public void SetCanvas(GameTiming gameTiming)
    {
        EventSystem.current.SetSelectedGameObject(null);

        Hide(preparingCanvas);
        Hide(playingCanvas);


        switch (gameTiming)
        {
            case GameTiming.Begining:
                break;
            case GameTiming.Preparing:
                Show(preparingCanvas);
                //////////////
                break;
            case GameTiming.Playing:
                Show(playingCanvas);
                //////////////
                break;
            case GameTiming.Talking:
                break;
            default:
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
