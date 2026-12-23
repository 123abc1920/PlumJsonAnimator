using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using PlumJsonAnimator.Common.Enums;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.AppEntities;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Formats.Gif;
using SixLabors.ImageSharp.PixelFormats;

namespace PlumJsonAnimator.Services
{
    /// <summary>
    /// Provides methods for exporting animations
    /// </summary>
    public class ImageExporter
    {
        public string ExportPath = "";
        public Control? Canvas
        {
            get => _mainEntitiesState.Canvas;
            set
            {
                if (_mainEntitiesState.Canvas != value)
                {
                    _mainEntitiesState.Canvas = value;
                }
            }
        }

        private AppSettingsState _appSettingsState;
        private ProgramState _programState;
        private MainEntitiesState _mainEntitiesState;
        private LocalizationService _localizationService;
        private CanvasRenderer _canvasRenderer;

        private bool oldIsDrawBones;
        private bool oldIsCaptureArea;
        private bool oldIsBasePose;

        public ImageExporter(
            AppSettingsState appSettingsState,
            ProgramState programState,
            MainEntitiesState mainEntitiesState,
            LocalizationService localizationService,
            CanvasRenderer canvasRenderer
        )
        {
            _appSettingsState = appSettingsState;
            _programState = programState;
            _mainEntitiesState = mainEntitiesState;
            _localizationService = localizationService;
            _canvasRenderer = canvasRenderer;
        }

        /// <summary>
        /// Catches canvas bitmap
        /// </summary>
        /// <param name="canvas">Canvas that contains graphics</param>
        private RenderTargetBitmap CatchCanvas(Control? canvas)
        {
            var captureBounds = _mainEntitiesState.CaptureArea!.GetRect();

            var result = new RenderTargetBitmap(
                new PixelSize((int)captureBounds.Width, (int)captureBounds.Height),
                new Vector(96, 96)
            );

            if (canvas == null)
            {
                return result;
            }

            var originalTransform = canvas.RenderTransform;

            try
            {
                canvas.RenderTransform = new TranslateTransform(-captureBounds.X, -captureBounds.Y);

                result.Render(canvas);
            }
            finally
            {
                canvas.RenderTransform = originalTransform;
            }

            return result;
        }

        public event EventHandler<int>? ProgressChanged;

        private void InvalidateUnnesseccories()
        {
            oldIsCaptureArea = _programState.CaptureMode;
            oldIsDrawBones = _programState.DrawBones;
            oldIsBasePose = _programState.SetBasePos;

            _programState.CaptureMode = false;
            _programState.DrawBones = false;
            _programState.SetBasePos = false;
        }

        private void ValidateUnnesseccories()
        {
            _programState.CaptureMode = oldIsCaptureArea;
            _programState.DrawBones = oldIsDrawBones;
            _programState.SetBasePos = oldIsBasePose;
        }

        /// <summary>
        /// Exports animation into array of png images
        /// </summary>
        /// <param name="start">Start animation time</param>
        /// <param name="end">End animation time</param>
        /// <param name="outputFolder">Folder with array of images</param>
        /// <param name="project"></param>
        public async Task<ExportResult> ExportAsPng(
            double start,
            double end,
            string outputFolder,
            Project project
        )
        {
            if (!Directory.Exists(outputFolder))
            {
                ProgressChanged?.Invoke(this, 0);
                return ExportResult.NO_FOLDER;
            }

            _canvasRenderer.LoopStop();
            InvalidateUnnesseccories();

            project!.CurrentAnimation!.CurrentTime = start;
            double endTime = Math.Min(project.CurrentAnimation.MaxTime(), end);

            var totalFrames = (int)((endTime - start) * _appSettingsState.FPS) + 1;
            int frameCount = 0;

            var i = 0;

            _mainEntitiesState.CurrentProject.CurrentAnimation.SetupBones();
            _canvasRenderer.RedrawCanvas(Canvas, false, false);
            var selectedItem = _mainEntitiesState.SelectedItem;
            _mainEntitiesState.SelectedItem = null;

            while (project.CurrentAnimation.CurrentTime <= endTime)
            {
                Canvas!.Measure(
                    new Avalonia.Size(double.PositiveInfinity, double.PositiveInfinity)
                );
                Canvas!.Arrange(new Rect(Canvas.Bounds.Size));

                using (RenderTargetBitmap bitmap = CatchCanvas(Canvas))
                {
                    var fileName = Path.Combine(outputFolder, $"{i:D8}.png");
                    using (var fileStream = File.Create(fileName))
                    {
                        bitmap.Save(fileStream);
                    }
                }

                frameCount++;
                var percent = (int)((double)frameCount / totalFrames * 100);
                ProgressChanged?.Invoke(this, percent);

                project.CurrentAnimation.Step(1.0 / (double)_appSettingsState.FPS);

                _canvasRenderer.RedrawCanvas(Canvas, false, false);

                await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(
                    () => { },
                    Avalonia.Threading.DispatcherPriority.Background
                );

                i++;
            }

            _canvasRenderer.RedrawCanvas(Canvas, false, false);
            _canvasRenderer.LoopStart();
            _mainEntitiesState.SelectedItem = selectedItem;
            ValidateUnnesseccories();

            ProgressChanged?.Invoke(this, 0);
            return ExportResult.SUCCESS;
        }

        /// <summary>
        /// Exports animation into array of jpg images
        /// </summary>
        /// <param name="start">Start animation time</param>
        /// <param name="end">End animation time</param>
        /// <param name="outputFolder">Folder with array of images</param>
        /// <param name="project"></param>
        public async Task<ExportResult> ExportAsJpg(
            double start,
            double end,
            string outputFolder,
            Project project
        )
        {
            if (!Directory.Exists(outputFolder))
            {
                ProgressChanged?.Invoke(this, 0);
                return ExportResult.NO_FOLDER;
            }

            _canvasRenderer.LoopStop();
            InvalidateUnnesseccories();

            project!.CurrentAnimation!.CurrentTime = start;
            double endTime = Math.Min(project.CurrentAnimation.MaxTime(), end);

            var totalFrames = (int)((endTime - start) * _appSettingsState.FPS) + 1;
            int frameCount = 0;

            var i = 0;

            _mainEntitiesState.CurrentProject.CurrentAnimation.SetupBones();
            _canvasRenderer.RedrawCanvas(Canvas, false, false);
            var selectedItem = _mainEntitiesState.SelectedItem;
            _mainEntitiesState.SelectedItem = null;

            while (project.CurrentAnimation.CurrentTime <= endTime)
            {
                Canvas!.Measure(
                    new Avalonia.Size(double.PositiveInfinity, double.PositiveInfinity)
                );
                Canvas!.Arrange(new Rect(Canvas.Bounds.Size));

                using (RenderTargetBitmap bitmap = CatchCanvas(Canvas))
                {
                    var fileName = Path.Combine(outputFolder, $"{i:D8}.jpg");
                    using (var fileStream = File.Create(fileName))
                    {
                        bitmap.Save(fileStream);
                    }
                }

                frameCount++;
                var percent = (int)((double)frameCount / totalFrames * 100);
                ProgressChanged?.Invoke(this, percent);

                project.CurrentAnimation.Step(1.0 / (double)_appSettingsState.FPS);

                _canvasRenderer.RedrawCanvas(Canvas, false, false);

                await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(
                    () => { },
                    Avalonia.Threading.DispatcherPriority.Background
                );

                i++;
            }

            _canvasRenderer.RedrawCanvas(Canvas, false, false);
            _canvasRenderer.LoopStart();
            _mainEntitiesState.SelectedItem = selectedItem;
            ValidateUnnesseccories();

            ProgressChanged?.Invoke(this, 0);
            return ExportResult.SUCCESS;
        }

        /// <summary>
        /// Exports animation into gif file
        /// </summary>
        /// <param name="start">Start animation time</param>
        /// <param name="end">End animation time</param>
        /// <param name="outputFile">Gif file</param>
        /// <param name="project"></param>
        public async Task<ExportResult> ExportAsGif(
            double start,
            double end,
            string outputFile,
            Project project
        )
        {
            if (!File.Exists(outputFile))
            {
                try
                {
                    File.Create(outputFile).Close();
                }
                catch
                {
                    ProgressChanged?.Invoke(this, 0);
                    return ExportResult.NO_FOLDER;
                }
            }

            if (File.Exists(outputFile))
            {
                _canvasRenderer.LoopStop();
                InvalidateUnnesseccories();

                project!.CurrentAnimation!.CurrentTime = start;
                double endTime = Math.Min(project.CurrentAnimation.MaxTime(), end);

                var totalFrames = (int)((endTime - start) * _appSettingsState.FPS) + 1;
                int frameCount = 0;

                List<Image<Rgba32>> frames = new List<Image<Rgba32>>();

                _mainEntitiesState.CurrentProject.CurrentAnimation.SetupBones();
                _canvasRenderer.RedrawCanvas(Canvas, false, false);
                var selectedItem = _mainEntitiesState.SelectedItem;
                _mainEntitiesState.SelectedItem = null;

                while (project.CurrentAnimation.CurrentTime <= endTime)
                {
                    Canvas!.Measure(
                        new Avalonia.Size(double.PositiveInfinity, double.PositiveInfinity)
                    );
                    Canvas!.Arrange(new Avalonia.Rect(Canvas.Bounds.Size));

                    using (RenderTargetBitmap bitmap = CatchCanvas(Canvas))
                    {
                        using (var stream = new MemoryStream())
                        {
                            bitmap.Save(stream);
                            stream.Position = 0;

                            var frameImage = SixLabors.ImageSharp.Image.Load<Rgba32>(stream);
                            frames.Add(frameImage);
                        }
                    }

                    frameCount++;
                    var percent = (int)((double)frameCount / totalFrames * 100);
                    ProgressChanged?.Invoke(this, percent);

                    project.CurrentAnimation.Step(1.0 / (double)_appSettingsState.FPS);

                    _canvasRenderer.RedrawCanvas(Canvas, false, false);

                    await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(
                        () => { },
                        Avalonia.Threading.DispatcherPriority.Background
                    );
                }

                if (frames.Count > 0)
                {
                    int gifFrameDelay = (int)Math.Round(100.0 / _appSettingsState.FPS);

                    using (var gif = frames[0].CloneAs<Rgba32>())
                    {
                        gif.Metadata.GetGifMetadata().RepeatCount = 0;

                        gif.Frames.RootFrame.Metadata.GetGifMetadata().DisposalMethod =
                            GifDisposalMethod.RestoreToBackground;
                        gif.Frames.RootFrame.Metadata.GetGifMetadata().FrameDelay = gifFrameDelay;

                        for (int i = 1; i < frames.Count; i++)
                        {
                            var frame = frames[i].Frames.RootFrame;
                            frame.Metadata.GetGifMetadata().DisposalMethod =
                                GifDisposalMethod.RestoreToBackground;
                            frame.Metadata.GetGifMetadata().FrameDelay = gifFrameDelay;
                            gif.Frames.AddFrame(frame);
                        }

                        var encoder = new GifEncoder();
                        gif.Save(outputFile, encoder);
                    }

                    foreach (var frame in frames)
                    {
                        frame.Dispose();
                    }
                }

                _canvasRenderer.RedrawCanvas(Canvas, false, false);
                _canvasRenderer.LoopStart();
                _mainEntitiesState.SelectedItem = selectedItem;
                ValidateUnnesseccories();

                ProgressChanged?.Invoke(this, 0);
                return ExportResult.SUCCESS;
            }

            ProgressChanged?.Invoke(this, 0);
            ValidateUnnesseccories();
            return ExportResult.NO_FOLDER;
        }

        /// <summary>
        /// Exports animation into mp4 file
        /// </summary>
        /// <param name="start">Start animation time</param>
        /// <param name="end">End animayion time</param>
        /// <param name="outputFile">Output MP4 file</param>
        /// <param name="ffmpegPath">Path to ffmpeg exe</param>
        /// <param name="project"></param>
        public async Task<ExportResult> ExportAsMp4(
            double start,
            double end,
            string outputFile,
            string ffmpegPath,
            Project project
        )
        {
            if (!File.Exists(ffmpegPath))
            {
                ProgressChanged?.Invoke(this, 0);
                return ExportResult.NO_FFMPEG;
            }

            _canvasRenderer.LoopStop();
            InvalidateUnnesseccories();

            project!.CurrentAnimation!.CurrentTime = start;
            _mainEntitiesState.CurrentProject.CurrentAnimation.SetupBones();
            _canvasRenderer.RedrawCanvas(Canvas, false, false);
            var selectedItem = _mainEntitiesState.SelectedItem;
            _mainEntitiesState.SelectedItem = null;

            Canvas!.Measure(new Avalonia.Size(double.PositiveInfinity, double.PositiveInfinity));
            Canvas!.Arrange(new Rect(Canvas.Bounds.Size));

            using (var testBitmap = CatchCanvas(Canvas))
            {
                if (testBitmap == null)
                {
                    _canvasRenderer.LoopStart();
                    _mainEntitiesState.SelectedItem = selectedItem;
                    ProgressChanged?.Invoke(this, 0);
                    ValidateUnnesseccories();
                    return ExportResult.FFMPEG_ERROR;
                }

                var size = testBitmap.PixelSize;
                int width = size.Width;
                int height = size.Height;

                if (width <= 0 || height <= 0)
                {
                    _canvasRenderer.LoopStart();
                    _mainEntitiesState.SelectedItem = selectedItem;
                    ProgressChanged?.Invoke(this, 0);
                    ValidateUnnesseccories();
                    return ExportResult.FFMPEG_ERROR;
                }

                string arguments =
                    $"-f rawvideo -pix_fmt bgra "
                    + $"-s {width}x{height} "
                    + $"-r {_appSettingsState.FPS} "
                    + $"-i - "
                    + $"-c:v libx264 "
                    + $"-preset medium "
                    + $"-tune animation "
                    + $"-crf 15 "
                    + $"-pix_fmt yuv420p "
                    + $"-movflags +faststart "
                    + $"-y "
                    + $"\"{outputFile}\"";

                var process = new Process
                {
                    StartInfo = new ProcessStartInfo
                    {
                        FileName = ffmpegPath,
                        Arguments = arguments,
                        UseShellExecute = false,
                        RedirectStandardInput = true,
                        RedirectStandardError = true,
                        CreateNoWindow = true,
                    },
                };

                StringBuilder errorOutput = new StringBuilder();
                process.ErrorDataReceived += (sender, e) =>
                {
                    if (!string.IsNullOrEmpty(e.Data))
                    {
                        errorOutput.AppendLine(e.Data);
                        Console.WriteLine($"FFmpeg: {e.Data}");
                    }
                };

                process.Start();
                process.BeginErrorReadLine();

                double endTime = Math.Min(project.CurrentAnimation.MaxTime(), end);
                int frameCount = 0;
                bool error = false;
                var totalFrames = (int)((endTime - start) * _appSettingsState.FPS) + 1;

                using (var stdin = process.StandardInput.BaseStream)
                {
                    while (project.CurrentAnimation.CurrentTime <= endTime)
                    {
                        Canvas!.Measure(
                            new Avalonia.Size(double.PositiveInfinity, double.PositiveInfinity)
                        );
                        Canvas!.Arrange(new Avalonia.Rect(Canvas.Bounds.Size));

                        using (RenderTargetBitmap bitmap = CatchCanvas(Canvas))
                        {
                            var currentSize = bitmap.PixelSize;

                            if (currentSize.Width != width || currentSize.Height != height)
                            {
                                Console.WriteLine(
                                    $"Размер кадра не совпадает: {currentSize.Width}x{currentSize.Height}, ожидалось: {width}x{height}"
                                );
                                error = true;
                                break;
                            }

                            int stride = width * 4;
                            int bufferSize = height * stride;
                            var buffer = new byte[bufferSize];

                            var handle = GCHandle.Alloc(buffer, GCHandleType.Pinned);
                            try
                            {
                                bitmap.CopyPixels(
                                    new Avalonia.PixelRect(0, 0, width, height), // Явно указываем Avalonia.PixelRect
                                    handle.AddrOfPinnedObject(),
                                    bufferSize,
                                    stride
                                );
                            }
                            finally
                            {
                                handle.Free();
                            }

                            try
                            {
                                await stdin.WriteAsync(buffer);
                                frameCount++;
                                var percent = (int)((double)frameCount / totalFrames * 100);
                                ProgressChanged?.Invoke(this, percent);
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine(
                                    $"{_localizationService.GetMessage(LocalizationConsts.ERROR)}: {ex.Message}"
                                );
                                error = true;
                                break;
                            }
                        }

                        project.CurrentAnimation.Step(1.0 / (double)_appSettingsState.FPS);

                        _canvasRenderer.RedrawCanvas(Canvas, false, false);

                        await Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(
                            () => { },
                            Avalonia.Threading.DispatcherPriority.Background
                        );
                    }

                    if (!error)
                    {
                        stdin.Flush();
                    }
                }

                _canvasRenderer.RedrawCanvas(Canvas, false, false);
                _canvasRenderer.LoopStart();
                _mainEntitiesState.SelectedItem = selectedItem;

                if (!process.WaitForExit(10000))
                {
                    process.Kill();
                    Console.WriteLine("FFmpeg timeout");
                    ProgressChanged?.Invoke(this, 0);
                    ValidateUnnesseccories();
                    return ExportResult.FFMPEG_ERROR;
                }

                Console.WriteLine($"FFmpeg exit code: {process.ExitCode}");

                if (
                    process.ExitCode == 0
                    && File.Exists(outputFile)
                    && new FileInfo(outputFile).Length > 0
                )
                {
                    ProgressChanged?.Invoke(this, 0);
                    ValidateUnnesseccories();
                    return ExportResult.SUCCESS;
                }
                else
                {
                    ProgressChanged?.Invoke(this, 0);
                    ValidateUnnesseccories();
                    return ExportResult.FFMPEG_ERROR;
                }
            }
        }
    }
}
