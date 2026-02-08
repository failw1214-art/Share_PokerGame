using UnityEngine;

public class GameManager : MonoBehaviour
{
    public int gameLevel = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameUIManager.instance.SetCanvas(GameTiming.Preparing);
        CheatManager.instance.Initialize(gameLevel);
    }

    public void ConfirmPrepared()
    {
        //敵を設定する
        //タイミングそのうちは変える（というかステートの観点からおかしい）
        

        CheatManager.instance.ConfirmActiveCheats();

        GameUIManager.instance.SetCanvas(GameTiming.Playing);
        
        
        PokerManager.instance.PokerInitialize(gameLevel);
    }


}
