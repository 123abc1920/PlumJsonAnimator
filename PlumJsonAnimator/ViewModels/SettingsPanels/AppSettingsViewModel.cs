using System.Collections.Generic;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.PopupWindows;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Services;

namespace PlumJsonAnimator.ViewModels;

public partial class AppSettingsViewModel : ViewModelBase
{
    public string FfmpegPath
    {
        get { return _appSettings._appSettings.Ffmpeg; }
        set
        {
            if (_appSettings._appSettings.Ffmpeg != value || value == null || value == "")
            {
                _appSettings._appSettings.Ffmpeg = value;
                OnPropertyChanged(nameof(FfmpegPath));
            }
        }
    }

    public List<string> Themes { get; set; } = new List<string>() { "light", "dark" };
    public string CurrentTheme
    {
        get => AppSettingsState.Theme;
        set
        {
            if (AppSettingsState.Theme != value)
            {
                AppSettingsState.Theme = value;
                OnPropertyChanged(nameof(CurrentTheme));
            }
        }
    }

    public void SaveSettings(AppSettingsData data)
    {
        bool isSuccess = PlumApp.SaveSettings(data);

        if (isSuccess)
        {
            Popups.ShowPopup(
                GetMessage(LocalizationConsts.SAVED),
                GetMessage(LocalizationConsts.INFO_MESSAGE)
            );
        }
    }

    public AppSettingsViewModel(
        ProgramState programState,
        MainEntitiesState mainEntitiesState,
        AppSettingsState appSettingsState,
        Dialogs dialogs,
        AppSettings appSettings,
        LocalizationService localizationService,
        ImageExporter imageExporter,
        ViewModelFactory viewModelFactory,
        PlumApp plumApp
    )
        : base(
            programState,
            mainEntitiesState,
            appSettingsState,
            dialogs,
            appSettings,
            localizationService,
            imageExporter,
            viewModelFactory,
            plumApp
        )
    {
        CurrentTheme = appSettings._appSettings.Theme;
    }
}
