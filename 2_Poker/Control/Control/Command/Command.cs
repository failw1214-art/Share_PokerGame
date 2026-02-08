using UnityEngine;

public class Command : MonoBehaviour
{
    public virtual void Initialize()
    {

    }

    public virtual void Setting(PlayerBase player, PlayerBase enemy, PokerTiming timing)
    {

    }

    public virtual void CommandAction(PlayerBase player, PlayerBase enemy, PokerTiming timing)
    {
        if (timing != PokerTiming.Exchange) return;

        CardManager.instance.ChangeCards(player.Hand, player.DisposeNums);
    }

    public virtual int Win(Command com)
    {
        return 0;
    }

    public virtual int Lose(Command com)
    {
        return 0;
    }


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
