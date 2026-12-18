using System.Collections.Generic;
using PlumJsonAnimator.Common.Constants;

namespace PlumJsonAnimator.Common.Interfaces;

abstract class IHistory
{
    protected LinkedList<IPlumCommand> _commands = new LinkedList<IPlumCommand>();
    private readonly int MAX_CAPACITY = Consts.MAX_HISTORY_CAPACITY;

    public void Add(IPlumCommand? command)
    {
        if (command == null)
            return;

        _commands.AddLast(command);

        if (_commands.Count > MAX_CAPACITY)
        {
            _commands.RemoveFirst();
        }
    }

    public IPlumCommand? GetLast()
    {
        if (_commands.Count == 0)
            return null;

        IPlumCommand lastCommand = _commands.Last!.Value;
        _commands.RemoveLast();
        return lastCommand;
    }

    public void Clear()
    {
        _commands.Clear();
    }
}
