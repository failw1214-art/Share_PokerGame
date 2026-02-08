using UnityEngine;

public class Debug_Hand : MonoBehaviour
{
    public static Debug_Hand instance;
    public bool onDebugHandControlle = false;


    private void Awake()
    {
        if(instance == null)
        {
            instance = this;
        }
        else
        {
            Destroy(instance);
        }
    }

    
}
