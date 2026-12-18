namespace PlumJsonAnimator.Common.Interfaces;

public interface IPlumCommand
{
    void Execute();
    void Undo();
}