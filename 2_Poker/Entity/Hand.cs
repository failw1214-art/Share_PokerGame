using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// èD‚ğŠÇ—‚·‚éƒNƒ‰ƒX
/// </summary>
public class Hand : MonoBehaviour
{
    public int handcardsNum = 0;
    [SerializeField] List<int> handCards = new List<int>();

    public List<int> HandCards { get => handCards; set => handCards = value; }

    public void Initialize()
    {
        handcardsNum = 0;
        HandCards = new List<int>();
    }

}
