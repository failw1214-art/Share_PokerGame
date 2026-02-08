using UnityEngine;
using System;
using System.Collections.Generic;

/// <summary>
/// ReachCheckクラスのSurveyReach関数のテスト用クラス
/// handsにテストしたい手札を入れて結果を確認する
/// </summary>
public class ReachTest :MonoBehaviour
{
    [SerializeField] List<int> hands = new() { 0, 1, 2, 3, 4 };
    POKERHAND hand = POKERHAND.NoPair;

    /// <summary>
    /// Buttonから呼び出す
    /// </summary>
    public void ReachTestButton()
    {
        var result = ReachChecker.instance.SurveyReach(hands, hand);

        Debug.Log(String.Join(",", result));

    }
}
