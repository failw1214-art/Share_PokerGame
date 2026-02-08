using System.Collections.Generic;
using UnityEngine;

public class Deck : MonoBehaviour
{
    public static Deck instance;

    public List<int> DeckCards = new List<int>();
    public int deck_cards = 0;
    int MAX_DECK = 52;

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

    public void Initialize()
    {
        deck_cards = MAX_DECK;  //ŽRŽD‚ð52–‡‚É–ß‚·
        DeckCards = new List<int>();
        for (int i = 0; i < MAX_DECK; i++)
        {
            DeckCards.Add(i);
        }
    }
}
