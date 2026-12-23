using System;
using CommunityToolkit.Mvvm.ComponentModel;
using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.Enums;

namespace PlumJsonAnimator.Common.States;

public partial class ProgramState : ObservableObject
{
    public bool IsAutoSave { get; set; } = true;
    public long AutoSaveSec { get; set; } = 300;
    public int CanvasHeight { get; set; } = Consts.BaseCanvasSize;
    public int CanvasWidth { get; set; } = Consts.BaseCanvasSize;
    public double ZoomCanvas { get; set; } = 1;
    public bool DrawBones { get; set; } = true;
    public bool SetBasePos { get; set; } = true;
    public bool CaptureMode { get; set; } = false;
    public int CurrentTab { get; set; }
    public readonly string? AutoSaveFile;
    public EasingTypes CurrentEasingType { get; set; } = EasingTypes.LINEAR;

    [ObservableProperty]
    private DateTime _lastSaveTime;

    public event Action TimeUpdated;
    public void OnTimeUpdated()
    {
        TimeUpdated?.Invoke();
    }
}
