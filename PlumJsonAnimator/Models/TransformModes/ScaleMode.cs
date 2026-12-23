using System;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Models.SkeletonEntities;
using PlumJsonAnimator.Common.Enums;

namespace PlumJsonAnimator.Models.TransformModes;

class ScaleMode : Mode
{
    private double? startX = null;
    private double? startY = null;

    public ScaleMode(MainEntitiesState mainEntitiesState, ProgramState programState)
        : base(mainEntitiesState, programState)
    {
        Type = TransformModeTypes.SCALE;
        Name = "scale";
    }

    public override void ClearMode()
    {
        startX = null;
        startY = null;
    }

    public override void Transform(IAnimatable item, double x, double y, IEasing easing)
    {
        if (startX == null || startY == null)
        {
            startX = x;
            startY = y;
            return;
        }
        var dx = 0.0;
        var dy = 0.0;
        if (Math.Abs(x - (double)startX) > Math.Abs(y - (double)startY))
        {
            if (x - (double)startX > 0)
            {
                dx = 0.01;
            }
            else
            {
                dx = -0.01;
            }
        }
        else
        {
            if (y - (double)startY > 0)
            {
                dy = 0.01;
            }
            else
            {
                dy = -0.01;
            }
        }

        item.Scale(item.ScaleX + dx, item.ScaleY + dy);
        startX = x;
        startY = y;

        if (item is Bone bone)
        {
            if (_programState.SetBasePos == false)
            {
                var animation = _mainEntitiesState.CurrentProject?.GetCurrentAnimation();
                if (animation != null && !animation.IsRun)
                {
                    animation.ScaleBone(bone, bone.ScaleX, bone.ScaleY, easing);
                }
            }
        }
    }
}
