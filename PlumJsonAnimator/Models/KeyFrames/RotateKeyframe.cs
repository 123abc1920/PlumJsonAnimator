using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Common.Interfaces;

namespace PlumJsonAnimator.Models.KeyFarames;

public class RotateKeyFrame : IKeyframeType
{
    public double Value { get; private set; }

    public RotateKeyFrame(GlobalState globalState, double time, double value, IEasing easing)
        : base(globalState, easing, time)
    {
        Value = value;
    }

    public override IKeyframeTypeData GenerateJSONData()
    {
        return new IKeyframeTypeData
        {
            Time = _time,
            Curve = Curve,
            X = null,
            Y = null,
            Value = Value,
        };
    }
}
