using System;
using Avalonia.Controls;
using Avalonia.Threading;
using PlumJsonAnimator.Common.States;
using static PlumJsonAnimator.Services.JsonCode;

namespace PlumJsonAnimator.Services;

public class CanvasRenderer
{
    private DispatcherTimer _canvasLoop = new DispatcherTimer();

    private JsonCode _jsonCode;
    private JsonValidator _jsonValidator;
    private ProgramState _programState;
    private AppSettingsState _appSettingsState;
    private MainEntitiesState _mainEntitiesState;

    public CanvasRenderer(
        ProgramState programState,
        AppSettingsState appSettingsState,
        MainEntitiesState mainEntitiesState,
        JsonCode jsonCode,
        JsonValidator jsonValidator
    )
    {
        _programState = programState;
        _jsonCode = jsonCode;
        _jsonValidator = jsonValidator;
        _appSettingsState = appSettingsState;
        _mainEntitiesState = mainEntitiesState;

        _canvasLoop.Interval = TimeSpan.FromMilliseconds(1000 / _appSettingsState.FPS);
        _canvasLoop.Tick += UpdateCanvas;
        _canvasLoop.Start();
    }

    public void LoopStart()
    {
        _canvasLoop.Start();
    }

    public void LoopStop()
    {
        _canvasLoop.Stop();
    }

    private void UpdateCanvas(object? sender, EventArgs e)
    {
        if (_mainEntitiesState.Canvas is not null)
        {
            RedrawCanvas(_mainEntitiesState.Canvas);
        }
    }

    public void RedrawCanvas(Control canvas, bool? b = null, bool? a = null)
    {
        if (_programState.CurrentTab == 0)
        {
            canvas?.InvalidateVisual();

            if (_mainEntitiesState.CurrentProject is null)
                return;

            _jsonCode.GenerateCode(_mainEntitiesState.CurrentProject);
        }
        else if (_programState.CurrentTab == 1)
        {
            CanGenerateProject();
        }
    }

    public bool CanGenerateProject()
    {
        _mainEntitiesState.JsonError.ErrorText = _jsonValidator.Validate(
            _mainEntitiesState.CurrentProject.Code
        );
        if (_mainEntitiesState.JsonError.IsOk)
        {
            RegenerateResult validateResult = _jsonCode.Regenerate(
                _mainEntitiesState.CurrentProject,
                false
            );
            if (!validateResult.IsOk)
            {
                _mainEntitiesState.JsonError.ErrorText = validateResult.Message;
                return false;
            }
        }
        return true;
    }
}
