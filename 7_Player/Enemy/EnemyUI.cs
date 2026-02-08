using System.IO;
using UnityEngine;

public class EnemyUI : PlayerUIBase
{
    public override void PokerInitialize()
    {
        base.PokerInitialize();
    }

    public override void Initialize()
    {
        HideMyCards();
    }

    public void HideMyCards()
    {
        for(int i = 0; i < CardImage.Length; i++)
        {
            hands[i].text = "  H";
            var texture = Resources.Load("Card/Joker_Color") as Texture2D;
            CardImage[i].sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.zero);
        }
    }
}
