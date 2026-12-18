using PlumJsonAnimator.Common.Histories;
using PlumJsonAnimator.Common.Interfaces;

namespace PlumJsonAnimator.Services;

public class HistoryManager
{
    private readonly DoneHistory _done = new DoneHistory();
    private readonly UndoneHistory _undone = new UndoneHistory();

    public void DoCommand(IPlumCommand command)
    {
        command.Execute();

        _done.Add(command);
        _undone.Clear();
    }

    public void Undo()
    {
        IPlumCommand? command = _done.GetLast();
        command?.Undo();
        _undone.Add(command);
    }

    public void Redo()
    {
        IPlumCommand? command = _undone.GetLast();
        command?.Execute();
        _done.Add(command);
    }

    public void Clear()
    {
        _undone.Clear();
        _done.Clear();
    }
}
