using PlumJsonAnimator.Common.Enums;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Common.States;

namespace PlumJsonAnimator.Models.TransformModes;

class NoMode : Mode
{
    public NoMode(MainEntitiesState mainEntitiesState, ProgramState programState)
        : base(mainEntitiesState, programState)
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
