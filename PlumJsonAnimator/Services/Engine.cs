using System;
using Avalonia.Controls;
using Avalonia.Threading;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.SkeletonEntities;

namespace PlumJsonAnimator.Services
{
    /// <summary>
    /// Plays animation and update time
    /// </summary>
    public class Engine
    {
        private DispatcherTimer _animationLoop = new DispatcherTimer();
        private Animation? _currentAnimation;

        private ProgramState _programState;
        private AppSettingsState _appSettingsState;
        private MainEntitiesState _mainEntitiesState;
        private CanvasRenderer _canvasRenderer;

        public Engine(
            ProgramState globalState,
            AppSettingsState appSettingsState,
            MainEntitiesState mainEntitiesState,
            CanvasRenderer canvasRenderer
        )
        {
            _programState = globalState;
            _appSettingsState = appSettingsState;
            _canvasRenderer = canvasRenderer;
            _mainEntitiesState = mainEntitiesState;

            _animationLoop.Interval = TimeSpan.FromSeconds(1.0 / (double)_appSettingsState.FPS);
            _animationLoop.Tick += AnimStep;
        }

        private void AnimStep(object? sender, EventArgs e)
        {
            if (_currentAnimation != null)
            {
                _currentAnimation.Step(1.0 / (double)_appSettingsState.FPS);
                _programState.OnTimeUpdated();
            }
        }

        /// <summary>
        /// Starts or stops animation and set it in MainEngine
        /// </summary>
        /// <param name="animation">Runned animation</param>
        public void runAnimation(Animation? animation)
        {
            if (animation == null)
            {
                return;
            }

            if (animation.IsRun)
            {
                _animationLoop.Stop();
                animation.IsRun = false;
            }
            else
            {
                _animationLoop.Start();
                animation.IsRun = true;
            }

            _currentAnimation = animation;
        }

        private void UpdateCanvas(object? sender, EventArgs e)
        {
            if (_programState.CurrentTab == 0)
            {
                if (_mainEntitiesState.Canvas is not null)
                {
                    UpdateCanvas(_mainEntitiesState.Canvas);
                }
            }
        }

        public void UpdateCanvas(Control control)
        {
            _canvasRenderer.RedrawCanvas(control);
        }
    }
}
