using UnityEngine;

public class ComNothing : Command
{
    public override void Initialize()
    {

    }

    public override void Setting(PlayerBase player, PlayerBase enemy, PokerTiming timing)
    {
        base.Setting(player, enemy, timing);
    }

    public override void CommandAction(PlayerBase player, PlayerBase enemy, PokerTiming timing)
    {
        var m_pm = PokerManager.instance;
        if(timing == PokerTiming.Compare
        && enemy.Command.GetType() == typeof(ComCheating)
        && m_pm.Score[m_pm.Game])
        {
            m_pm.GameSet();
            return;
        }

        base.CommandAction(player, enemy, timing);
    }

    public override int Win(Command com)
    {
        if (com.GetType() == typeof(ComCheating))
        {
            return base.Win(com);
        }
        else
        {
            return base.Win(com);
        }
    }

    public override int Lose(Command com)
    {
        return base.Lose(com);
    }
}
