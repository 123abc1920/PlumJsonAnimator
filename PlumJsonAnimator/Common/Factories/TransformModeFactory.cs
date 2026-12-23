using System.Collections.Generic;
using PlumJsonAnimator.Common.Enums;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.TransformModes;

namespace PlumJsonAnimator.Common.Factories;

/// <summary>
/// Creates transform modes
/// </summary>
public class TransformModeFactory
{
    private readonly Dictionary<TransformModeTypes, Mode> _modes;

    public TransformModeFactory(MainEntitiesState mainEntitiesState, ProgramState programState)
    {
        _modes = new Dictionary<TransformModeTypes, Mode>
        {
            [TransformModeTypes.NO] = new NoMode(mainEntitiesState, programState),
            [TransformModeTypes.TRANSLATE] = new TransformMode(mainEntitiesState, programState),
            [TransformModeTypes.ROTATE] = new RotateMode(mainEntitiesState, programState),
            [TransformModeTypes.SCALE] = new ScaleMode(mainEntitiesState, programState),
            [TransformModeTypes.SHEAR] = new ShearMode(mainEntitiesState, programState),
        };
    }

    public Mode CreateMode(Mode old, TransformModeTypes type)
    {
        if (old.Type == type)
        {
            return _modes[TransformModeTypes.NO];
        }

        return _modes.TryGetValue(type, out var mode) ? mode : _modes[TransformModeTypes.NO];
    }
}
