using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;

public class Player : PlayerBase
{
    public static Player instance;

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

    public override void PokerInitialize()
    {
        base.PokerInitialize();

    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        Hand = GetComponent<Hand>();
    }

}
