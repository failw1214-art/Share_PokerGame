using NUnit.Framework.Internal;
using System;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class PlayerUIBase : MonoBehaviour
{
    //手札の画像を表示
    public TMP_Text[] hands;
    public Image[] CardImage;
    public TMP_Text handScore;
    public Slider sl_peten;
    public TMP_Text tx_PetenState;

    public virtual void PokerInitialize()
    {
        sl_peten.value = 0;
        tx_PetenState.text = Enum_PetenState.ToString(PetenState.Safe);
    }

    public virtual void Initialize() { }


    public List<int> DisplayHand(List<int> m_hand)
    {
        var hand = new List<int>(m_hand);
        hand.Sort();
        for (int i = 0; i < hand.Count; i++)
        {
            hands[i].text = (hand[i] + 1).ToString();
            DisplayHandImage(hand[i], i);
        }
        return hand;
    }

    public void DisplayHandImage(int cardID, int m_i)
    {
        var suit = cardID / 13;
        var num = cardID % 13 + 1;
        var path = num.ToString("D2");

        switch (suit)
        {
            case 0:
                path = "Club" + path;
                break;
            case 1:
                path = "Diamond" + path;
                break;
            case 2:
                path = "Heart" + path;
                break;
            case 3:
                path = "Spade" + path;
                break;
            default:
                Debug.LogError("重篤なエラー\n値バグ");
                return;
        }

        path = "Card/" + path;
        var texture = Resources.Load(path) as Texture2D;
        CardImage[m_i].sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
    }

    public void WriteHandScore(POKERHAND handStrength, int highCard)
    {
        handScore.text = handStrength + " [" + highCard + "]";
    }

    public void UpdateStateUI(PlayerBase player)
    {
        sl_peten.value = player.Petency;
        tx_PetenState.text = Enum_PetenState.ToString(player.PetenState);
    }
}
