using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName ="Date", menuName="EnemyState")]
public class EnemyState : ScriptableObject
{
    public string cname = "";
    [TextArea(1, 6)]
    public string cheatExplan = "";
    public List<CheatSO> cheats;
    [Range(0f, 1f)]
    public float courage;  //“x‹¹’l
    public Stance stance;
    
}

public enum Stance
{
    Careful,
    Audacious,
}
