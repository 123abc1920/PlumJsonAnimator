using System;
using System.Threading;
using System.Threading.Tasks;
using PlumJsonAnimator.Common.States;

namespace PlumJsonAnimator.Services;

public class AutoSaver
{
    private PeriodicTimer? _autoSaveTimer;
    private CancellationTokenSource? _autoSaveCts;

    private readonly ProgramState _programState;
    private readonly MainEntitiesState _mainEntitiesState;
    private readonly JsonCode _jsonCode;

    public AutoSaver(
        ProgramState programState,
        MainEntitiesState mainEntitiesState,
        JsonCode jsonCode
    )
    {
        _programState = programState;
        _mainEntitiesState = mainEntitiesState;
        _jsonCode = jsonCode;
    }

    public async Task StartAutoSaveAsync(long seconds)
    {
        _autoSaveCts = new CancellationTokenSource();
        _autoSaveTimer = new PeriodicTimer(TimeSpan.FromSeconds(seconds));

        while (await _autoSaveTimer.WaitForNextTickAsync(_autoSaveCts.Token))
        {
            if (_programState.IsAutoSave)
            {
                _mainEntitiesState.CurrentProject?.AutoSaveProjectSettings(_jsonCode);
                _programState.LastSaveTime = DateTime.Now;
            }
        }
    }

    public void StopAutoSave()
    {
        _autoSaveCts?.Cancel();
        _autoSaveTimer?.Dispose();
    }
}
