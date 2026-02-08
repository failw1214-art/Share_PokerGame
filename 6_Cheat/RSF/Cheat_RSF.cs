using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "Data", menuName = "Cheat/RSF")]
public class Cheat_RSF : CheatSO
{
    public override void Execute(PlayerBase player, PlayerBase enemy, PokerTiming timing)
    {
        if (timing != this.cheatTiming) return;
        Debug.Log("CALL");
        var get_list = new List<int>() { 0 + 13 * 3, 9 + 13 * 3, 10 + 13 * 3, 11 + 13 * 3, 12 + 13 * 3 };
        var no_list = new List<int>();

        for(int i = 0; i < 5; i++)
        {
            var hand = player.Hand.HandCards[i];

            if (hand ==  0+13*3 ||
                hand ==  9+13*3 ||
                hand == 10+13*3 ||
                hand == 11+13*3 ||
                hand == 12+13*3  )
            {
                get_list.Remove(hand);
            }
            else
            {
                no_list.Add(i);
            }
        }

        if(get_list.Count != no_list.Count)
        {
            Debug.LogError("重篤なエラー\nカウントミス");
            return;
        }
        Debug.Log(string.Join(", ", get_list));
        Debug.Log(string.Join(", ", no_list));

        for(int i = 0; i < get_list.Count; i++)
        {
            CardManager.instance.ChangeCaradsOnControl(player.Hand, no_list[i], get_list[i]);
        }
        player.Hand.HandCards.RemoveAll(s => s.Equals(CardManager.instance.dummyNumber));
        player.Hand.HandCards.Sort();
    }
}
