namespace PlumJsonAnimator.Common.Interfaces;

public interface ICommand
{
    void Execute();
    void Undo();
}