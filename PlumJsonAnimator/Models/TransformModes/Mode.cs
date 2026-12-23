using PlumJsonAnimator.Common.Enums;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.Common;

namespace PlumJsonAnimator.Models.TransformModes;

/// <summary>
/// Mode for no transformations
/// </summary>
public abstract class Mode
{
    public TransformModeTypes Type { get; set; }
    public string Name { get; set; } = "";

    protected MainEntitiesState _mainEntitiesState;
    protected ProgramState _programState;

    public Mode(MainEntitiesState mainEntitiesState, ProgramState appSettingsState)
    {
        _mainEntitiesState = mainEntitiesState;
        _programState = appSettingsState;
    }

    public abstract void ClearMode();

    public abstract void Transform(IAnimatable item, double a, double b, IEasing easing);
}
