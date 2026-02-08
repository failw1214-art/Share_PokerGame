using UnityEngine;

/// <summary>
/// 二人の手札を比較するクラス
/// </summary>
public class CompareHands : MonoBehaviour
{

    //最後に見直しが必要
    //プレイヤーが勝てばtrue
    public bool CompareHand(PlayerBase player, PlayerBase enemy)
    {
        var isplayerWin = false;

        //プレイヤーが役で勝っているならば
        if (player.HandStrengh < enemy.HandStrengh)
        {
            isplayerWin = true;
        }
        //役が同じなら
        else if(player.HandStrengh == enemy.HandStrengh)
        {
            /*if(handstrength == 0
             */

            //プレイヤーのハイカードが大きければ
            if(player.Highcard_num > enemy.Highcard_num)
            {
                isplayerWin = true;
            }
            //ハイカードが同じなら
            else if(player.Highcard_num == enemy.Highcard_num)
            {
                //ハイカードのスートが勝っていれば
                if(player.Highcard_suit > enemy.Highcard_suit)
                {
                    isplayerWin = true;
                }
            }
        }

        return isplayerWin;

    }
}
