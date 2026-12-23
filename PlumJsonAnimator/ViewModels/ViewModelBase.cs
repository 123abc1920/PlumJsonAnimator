using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using CommunityToolkit.Mvvm.ComponentModel;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Common.PopupWindows;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models;
using PlumJsonAnimator.Models.AppEntities;
using PlumJsonAnimator.Services;

namespace PlumJsonAnimator.ViewModels;

public class ViewModelBase : ObservableObject, INotifyPropertyChanged
{
    public ProgramState ProgramState { get; set; }
    public MainEntitiesState MainEntitiesState { get; set; }
    public AppSettingsState AppSettingsState { get; set; }
    protected Dialogs _dialogs;
    protected AppSettings _appSettings;
    protected LocalizationService _localizationService;
    protected ImageExporter _imageExporter;
    protected ViewModelFactory _viewModelFactory;
    public PlumApp PlumApp { get; set; }

    public List<string> Langs
    {
        get => _localizationService.Langs;
    }
    public string CurrentLang
    {
        get => _localizationService._currentLang;
        set
        {
            if (_localizationService._currentLang != value)
            {
                _localizationService._currentLang = value;
                OnPropertyChanged(nameof(CurrentLang));
            }
        }
    }

    public CaptureArea? GetCaptureArea()
    {
        return MainEntitiesState.CaptureArea;
    }

    protected ViewModelBase(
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
    {
        ProgramState = programState;
        MainEntitiesState = mainEntitiesState;
        AppSettingsState = appSettingsState;

        _dialogs = dialogs;
        _appSettings = appSettings;
        _localizationService = localizationService;
        _imageExporter = imageExporter;
        _viewModelFactory = viewModelFactory;
        PlumApp = plumApp;

        ProgramState.PropertyChanged += (s, e) =>
        {
            if (e.PropertyName == nameof(MainEntitiesState.CurrentProject))
            {
                OnPropertyChanged(nameof(CurrentProject));
            }
        };
    }

    public Project? CurrentProject
    {
        get => MainEntitiesState.CurrentProject;
    }

    private bool _isAnimMode = true;
    public bool IsAnimMode
    {
        set
        {
            if (_isAnimMode != value)
            {
                _isAnimMode = value;
                OnPropertyChanged(nameof(IsAnimMode));
            }
        }
        get => _isAnimMode;
    }

    public void RenameProject(SettingsData settingsData)
    {
        bool isSuccess = PlumApp.RenameProject(settingsData);

        if (isSuccess)
        {
            Popups.ShowPopup(
                GetMessage(LocalizationConsts.SAVED),
                GetMessage(LocalizationConsts.INFO_MESSAGE)
            );
        }
    }

    protected void OpenRenameDialog(IRenamable? renamableObject)
    {
        if (renamableObject != null)
        {
            RenameViewModel? viewModel =
                _viewModelFactory.GetViewModel(DialogType.RENAME) as RenameViewModel;

            if (viewModel is null)
            {
                return;
            }

            viewModel.RenamableObject = renamableObject;
            _dialogs.ShowDialog(
                GetMessage(LocalizationConsts.RENAME),
                viewModel,
                DialogType.RENAME
            );
        }
    }

    public string GetMessage(LocalizationConsts constStr)
    {
        return PlumApp.GetMessage(constStr);
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected new virtual void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }

    protected bool SetProperty<T>(
        ref T field,
        T value,
        [CallerMemberName] string? propertyName = null
    )
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return false;

        field = value;
        OnPropertyChanged(propertyName);
        return true;
    }
}
