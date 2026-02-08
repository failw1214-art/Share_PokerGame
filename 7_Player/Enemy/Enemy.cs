using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.XR;

public class Enemy : PlayerBase
{
    private EnemyState enemystate;

    public EnemyState Enemystate { get => enemystate; set => enemystate = value; }

    private void Start()
    {
        Hand = GetComponent<Hand>();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public override void PokerInitialize()
    {
        base.PokerInitialize();

    }

    public void SetEnemyState(EnemyState state)
    {
        activeCheats = new List<CheatSO>();
        enemystate = state;
        for (int i = 0; i < enemystate.cheats.Count; i++)
        {
            activeCheats.Add(enemystate.cheats[i]);
        }

    }

}
