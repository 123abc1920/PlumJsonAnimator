using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.Factories;
using PlumJsonAnimator.Common.Interfaces;
using PlumJsonAnimator.Models.AppEntities;
using PlumJsonAnimator.Services;

namespace PlumJsonAnimator.Common.States;

/// <summary>
/// Data exchange service
/// </summary>
public class GlobalState : INotifyable
{
    // private PanelState _panelState;
    // private InfoPanelFactory _infoPanelFactory;

    // public GlobalState(
    //     LocalizationService localizationService,
    //     PanelState panelState,
    //     InfoPanelFactory infoPanelFactory
    // )
    // {
    //     JsonError = new JsonError(localizationService);
    //     _panelState = panelState;
    //     _infoPanelFactory = infoPanelFactory;

    //     SettingsFileName = $"settings{Consts.ProgramExt}";
    //     AutoSaveFile = $"autosave{Consts.ProgramExt}";
    // }
}
