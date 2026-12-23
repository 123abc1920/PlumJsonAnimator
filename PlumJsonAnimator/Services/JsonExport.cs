using System.IO;
using Newtonsoft.Json;
using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.Enums;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.AppEntities;

namespace PlumJsonAnimator.Services
{
    /// <summary>
    /// Provides methods for exporting and importing json code from file
    /// </summary>
    public class JsonExport
    {
        private JsonValidator _jsonValidator;
        private JsonCode _jsonCode;
        private GlobalState _globalState;
        private LocalizationService _localizationService;

        public JsonExport(
            JsonValidator jsonValidator,
            JsonCode jsonCode,
            GlobalState globalState,
            LocalizationService localizationService
        )
        {
            _jsonValidator = jsonValidator;
            _jsonCode = jsonCode;
            _globalState = globalState;
            _localizationService = localizationService;
        }

        /// <summary>
        /// Exports current project into json code
        /// </summary>
        /// <param name="outFolder">The path to output folder</param>
        /// <param name="project">Project that has to be exported</param>
        public ExportResult exportSpineJson(string outFolder, Project? project)
        {
            if (project == null)
            {
                return ExportResult.PROJECT_IS_NULL;
            }

            string output = JsonConvert.SerializeObject(
                _jsonCode.GenerateJSONData(project),
                Consts.JsonSettings
            );

            if (Directory.Exists(outFolder))
            {
                var filePath = Path.Combine(outFolder, $"{project.Name}.json");
                if (!File.Exists(filePath))
                {
                    File.Create(filePath).Close();
                }
                File.WriteAllText(filePath, output);
                return ExportResult.SUCCESS;
            }

            return ExportResult.NO_FOLDER;
        }

        /// <summary>
        /// Import json code from file
        /// </summary>
        /// <param name="inputFile">Project</param>
        /// <param name="project"></param>
        public ExportResult importSpineJson(string inputFile, Project project)
        {
            if (File.Exists(inputFile))
            {
                string text = File.ReadAllText(inputFile);
                string result = _jsonValidator.Validate(text);
                if (result == _localizationService.GetMessage(LocalizationConsts.JSON_VALID))
                {
                    project!.Code = text;
                    return ExportResult.SUCCESS;
                }
                else
                {
                    return ExportResult.INCORRECT_JSON;
                }
            }
            return ExportResult.NO_FOLDER;
        }
    }
}
