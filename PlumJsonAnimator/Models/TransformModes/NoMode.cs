using PlumJsonAnimator.Common.Enums;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.Interfaces;

namespace PlumJsonAnimator.Models.TransformModes;

class NoMode : Mode
{
    public NoMode(GlobalState globalState)
        : base(globalState)
    {
        Type = TransformModeTypes.NO;
        Name = "";
    }

    public override void ClearMode() { }

    public override void Transform(IAnimatable item, double a, double b, IEasing easing)
    {
        return;
    }
}
