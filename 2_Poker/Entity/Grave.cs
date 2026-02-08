using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Grave : MonoBehaviour
{
    public static Grave instance;

    private Deck deck;

    public int grave_cards = 0;
    public List<int> GraveCards = new List<int>();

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
        grave_cards = 0;
        GraveCards = new List<int>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        deck = Deck.instance;

        Initialize();
    }
}
