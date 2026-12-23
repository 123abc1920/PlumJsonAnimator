namespace PlumJsonAnimator.Common.States;

public class AppSettingsState
{
    public string Theme { get; set; } = "light";
    public int FPS { get; set; } = 60;
    public string GlobalWorkspace { get; set; } = "PlumJsonAnimatorWorkspace";
    public string SettingsFileName { get; set; } = "settings.plmjsn";
}
