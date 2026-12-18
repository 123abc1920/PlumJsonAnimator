using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Common.States;

namespace PlumJsonAnimator.Models.KeyFarames;

public class TranslateKeyFrame : IKeyframeType
{
    public double X { get; private set; }
    public double Y { get; private set; }

    public TranslateKeyFrame(
        GlobalState globalState,
        double time,
        double x,
        double y,
        IEasing easing
    )
        : base(globalState, easing, time)
    {
        X = x;
        Y = y;
    }

    public override IKeyframeTypeData GenerateJSONData()
    {
        return new IKeyframeTypeData
        {
            Time = _time,
            Curve = Curve,
            X = X,
            Y = Y,
            Value = null,
        };
    }
}
