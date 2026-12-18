using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Models.SkeletonEntities;
using PlumJsonAnimator.Common.Enums;

namespace PlumJsonAnimator.Models.TransformModes;

class TransformMode : Mode
{
    public TransformMode(GlobalState globalState)
        : base(globalState)
    {
        Type = TransformModeTypes.TRANSLATE;
        Name = "transform";
    }

    public override void ClearMode() { }

    public override void Transform(IAnimatable item, double x, double y, IEasing easing)
    {
        item.Move(x, y);
        if (item is Bone bone)
        {
            if (_globalState.SetBasePos == false)
            {
                var animation = _globalState.CurrentProject?.GetCurrentAnimation();
                if (animation != null && !animation.IsRun)
                {
                    animation.TranslateBone(bone, bone.X, bone.Y, easing);
                }
            }
        }
    }
}
