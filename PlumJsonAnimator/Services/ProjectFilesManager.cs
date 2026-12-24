using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Platform.Storage;
using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.AppEntities;
using PlumJsonAnimator.Models.Resources;
using static PlumJsonAnimator.Services.JsonCode;

namespace PlumJsonAnimator.Services
{
    /// <summary>
    /// Provides methods for work with project files
    /// </summary>
    public class ProjectFilesManager
    {
        private MainEntitiesState _mainEntitiesState;
        private LocalizationService _localizationService;
        private JsonCode _jsonCode;
        private HistoryManager _historyManager;

        public ProjectFilesManager(
            MainEntitiesState mainEntitiesState,
            LocalizationService localizationService,
            JsonCode jsonCode,
            HistoryManager historyManager
        )
        {
            _mainEntitiesState = mainEntitiesState;
            _localizationService = localizationService;
            _jsonCode = jsonCode;
            _historyManager = historyManager;
        }

        /// <summary>
        /// Open dialog for open existing projects
        /// </summary>
        /// <param name="window">Width of main canvas</param>
        public async Task<string?> OpenProjectDialog(Window window)
        {
            var storageProvider = window.StorageProvider;

            var fileTypeFilter = new FilePickerFileType[]
            {
                new($"*{Consts.ProgramExt}") { Patterns = new[] { $"*{Consts.ProgramExt}" } },
            };

            var result = await storageProvider.OpenFilePickerAsync(
                new FilePickerOpenOptions
                {
                    Title =
                        $"{_localizationService.GetMessage(LocalizationConsts.SELECT_SETTINGS_FILE)}",
                    AllowMultiple = false,
                    FileTypeFilter = fileTypeFilter,
                }
            );

            return result?.FirstOrDefault()?.Path.LocalPath;
        }

        /// <summary>
        /// Return real project directory in file system
        /// </summary>
        /// <param name="project">Project</param>
        public string GetProjectDir(Project? project)
        {
            if (project == null)
            {
                return "";
            }

            string projectPath = Path.Combine(project.ProjectPath, project.Name);

            if (!Directory.Exists(projectPath))
            {
                Directory.CreateDirectory(projectPath);
            }
            if (!Directory.Exists(Path.Combine(projectPath, "res")))
            {
                Directory.CreateDirectory(Path.Combine(projectPath, "res"));
            }

            return projectPath;
        }

        public void CreateProjectDir(Project project)
        {
            Directory.CreateDirectory(project.GetFullProjectPath());
            Directory.CreateDirectory(Path.Combine(project.GetFullProjectPath(), "res"));
            project.SaveProjectSettings();
        }

        public string CopyRes(string resName, string filePath, Project? project)
        {
            if (project == null)
            {
                return "";
            }

            string projectPath = Path.Combine(
                _mainEntitiesState.CurrentProject!.ProjectPath,
                _mainEntitiesState.CurrentProject.Name
            );
            string resDir = Path.Combine(projectPath, "res");

            if (File.Exists(filePath))
            {
                string ext = Path.GetExtension(filePath);
                string resPath = Path.Combine(resDir, $"{resName}{ext}");
                File.Copy(filePath, resPath, true);

                return ext;
            }

            return "";
        }

        public bool DeleteResource(string name, string ext, Project? project)
        {
            if (project == null)
            {
                return false;
            }

            try
            {
                string projectPath = Path.Combine(project.ProjectPath, project.Name);
                string resDir = Path.Combine(projectPath, "res");
                string resPath = Path.Combine(resDir, $"{name}{ext}");

                if (File.Exists(resPath))
                {
                    File.Delete(resPath);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"{_localizationService.GetMessage(LocalizationConsts.DELETE_ERROR)}: {ex.Message}"
                );
                return false;
            }
        }

        public void RenameProject(string oldDir, string newDir)
        {
            if (Directory.Exists(oldDir) && oldDir != newDir)
            {
                Directory.Move(oldDir, newDir);
            }
        }

        /// <summary>
        /// Sets new pathes to project resource objects after moving project into another directory
        /// </summary>
        /// <param name="project"></param>
        public void MoveRes(Project project)
        {
            foreach (Res res in project.Resources)
            {
                res.SetPath(Path.Combine(project.ProjectPath, project.Name));
            }
        }

        public void RenameFile(string oldFile, string newName)
        {
            var newFile = Path.Combine(
                _mainEntitiesState.CurrentProject.GetFullProjectPath(),
                newName
            );

            if (File.Exists(oldFile) && oldFile != newFile)
            {
                File.Move(oldFile, newFile);
            }
        }

        /// <summary>
        /// Cipies all project files into new directory
        /// </summary>
        /// <param name="oldDir"></param>
        /// <param name="newDir"></param>
        public void CopyDir(string oldDir, string newDir)
        {
            if (Directory.Exists(oldDir) && oldDir != newDir)
            {
                Directory.CreateDirectory(newDir);

                var files = Directory.GetFiles(oldDir);
                var options = Consts.GetParallelOptions();
                Parallel.ForEach(
                    files,
                    options,
                    file =>
                    {
                        try
                        {
                            string fileName = Path.GetFileName(file);
                            string destFile = Path.Combine(newDir, fileName);
                            File.Copy(file, destFile, true);
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"Error copying {file}: {ex.Message}");
                        }
                    }
                );

                foreach (string subDir in Directory.GetDirectories(oldDir))
                {
                    string dirName = Path.GetFileName(subDir);
                    string destDir = Path.Combine(newDir, dirName);
                    CopyDir(subDir, destDir);
                }

                Directory.Delete(oldDir, true);
            }
        }

        /// <summary>
        /// Load all resources into project
        /// </summary>
        /// <param name="project"></param>
        public void LoadRes(Project project)
        {
            string directoryPath = Path.Combine(project.ProjectPath, project.Name, "res");
            string[] extensions = { "*.png", "*.jpg", "*.jpeg" };

            try
            {
                var allFiles = extensions
                    .SelectMany(ext => Directory.GetFiles(directoryPath, ext))
                    .Select(filePath =>
                    {
                        return new ImageRes(
                            this,
                            filePath,
                            Path.GetFileNameWithoutExtension(filePath),
                            Path.GetExtension(filePath)
                        );
                    })
                    .ToList();

                foreach (var imageRes in allFiles)
                {
                    project.Resources.Add(imageRes);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine(
                    $"{_localizationService.GetMessage(LocalizationConsts.ERROR)}: {ex.Message}"
                );
            }
        }

        /// <summary>
        /// Get path to resources folder
        /// </summary>
        /// <param name="project"></param>
        /// <param name="resName">Resource name with extension</param>
        public String GetResDir(Project? project, String resName)
        {
            if (project == null)
                return "";

            return Path.Combine(GetProjectDir(project), "res", resName);
        }

        public void InitProject(Project project)
        {
            _mainEntitiesState.CurrentProject = project;

            LoadRes(project);

            RegenerateResult regenerateResult = _jsonCode.Regenerate(project, true);
            _mainEntitiesState.JsonError.IsOk = regenerateResult.IsOk;
            _mainEntitiesState.JsonError.ErrorText = regenerateResult.Message;

            _historyManager.Clear();
        }
    }
}
