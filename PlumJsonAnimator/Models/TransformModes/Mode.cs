using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Models.Common;
using PlumJsonAnimator.Common.Enums;

namespace PlumJsonAnimator.Models.TransformModes;

/// <summary>
/// Mode for no transformations
/// </summary>
public abstract class Mode
{
    public TransformModeTypes Type { get; set; }
    public string Name { get; set; } = "";

    protected GlobalState _globalState;

    public Mode(GlobalState globalState)
    {
        _globalState = globalState;
    }

    public abstract void ClearMode();

    public abstract void Transform(IAnimatable item, double a, double b, IEasing easing);
}
