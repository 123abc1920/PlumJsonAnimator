using System;
using System.IO;
using Newtonsoft.Json;
using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Services;

namespace PlumJsonAnimator.Models.AppEntities;

/// <summary>
/// Provides methods for work with project settings. It is in "{projectDir}/{projectName}/settings.plmjsn ususally.
/// </summary>
public class ProjectSettings
{
    private AppSettings _appSettings;
    private AppSettingsState _appSettingsState;
    private ProgramState _programState;

    private const string BASE_ANIM =
        "{'skeleton':{'spine':'4.3.2'},'bones':[{'name':'root','x':100.0,'y':100.0}],'slots':[],'skins':[{'name':'default','attachments':{}}],'animations':{'anim0':{'bones':{},'drawOrder':[]}}}";

    private SettingsData _settingsData;

    public ProjectSettings(
        AppSettings appSettings,
        AppSettingsState appSettingsState,
        ProgramState programState
    )
    {
        _appSettings = appSettings;
        _appSettingsState = appSettingsState;
        _programState = programState;

        _settingsData = new SettingsData()
        {
            Path = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.UserProfile),
                _appSettingsState.GlobalWorkspace
            ),
            Name = "NewProject",
            Spine = "4.3.2",
            Anim = BASE_ANIM,
        };
    }

    public ProjectSettings(
        string settingsPathFile,
        AppSettings appSettings,
        AppSettingsState appSettingsState,
        ProgramState programState
    )
        : this(appSettings, appSettingsState, programState)
    {
        if (!File.Exists(settingsPathFile))
        {
            string directoryPath = Path.GetDirectoryName(settingsPathFile);
            string projectName = Path.GetFileName(directoryPath);
            string workspacePath = Path.GetDirectoryName(directoryPath);
            _settingsData.Path = workspacePath;
            _settingsData.Name = projectName;
            SaveSettings();
        }
        else
        {
            SettingsData? settingsData = ReadSettings(settingsPathFile);
            if (settingsData != null)
            {
                string directoryPath = Path.GetDirectoryName(settingsPathFile);
                string projectName = Path.GetFileName(directoryPath);
                string workspacePath = Path.GetDirectoryName(directoryPath);
                _settingsData = settingsData;
                _settingsData.Name = projectName;
                _settingsData.Path = workspacePath;
            }
        }
    }

    public ProjectSettings(
        string path,
        string name,
        AppSettings appSettings,
        AppSettingsState appSettingsState,
        ProgramState programState
    )
        : this(appSettings, appSettingsState, programState)
    {
        if (!File.Exists(path))
        {
            _settingsData.Path = path;
            _settingsData.Name = name;
            SaveSettings();
        }
        else
        {
            SettingsData? settingsData = ReadSettings(path);
            if (settingsData != null)
            {
                _settingsData = settingsData;
            }
        }
    }

    public SettingsData GetSettingsData()
    {
        return _settingsData;
    }

    public void ExistOrCreateProjectDirs()
    {
        if (!Directory.Exists(_appSettings._appSettings!.Workspace))
        {
            Directory.CreateDirectory(_appSettings._appSettings!.Workspace);
        }

        if (!Directory.Exists(Path.Combine(_appSettings._appSettings!.Workspace, "res")))
        {
            Directory.CreateDirectory(Path.Combine(_appSettings._appSettings!.Workspace, "res"));
        }

        if (
            !File.Exists(
                Path.Combine(
                    _appSettings._appSettings!.Workspace,
                    _appSettingsState.SettingsFileName
                )
            )
        )
        {
            File.Create(
                    Path.Combine(
                        _appSettings._appSettings!.Workspace,
                        _appSettingsState.SettingsFileName
                    )
                )
                .Close();
        }
    }

    public void SaveSettings()
    {
        string settingsPath = Path.Combine(
            _appSettings._appSettings!.Workspace,
            _appSettingsState.SettingsFileName
        );

        ExistOrCreateProjectDirs();

        File.WriteAllText(
            settingsPath,
            JsonConvert.SerializeObject(_settingsData, Consts.JsonSettings)
        );
    }

    private void WriteProjectInFile(string filePath, string jsonifyedProject)
    {
        ExistOrCreateProjectDirs();

        _settingsData.Anim = jsonifyedProject;

        ExistOrCreateProjectDirs();

        File.WriteAllText(
            filePath,
            JsonConvert.SerializeObject(_settingsData, Consts.JsonSettings)
        );
    }

    public void WriteProjectJSON(string jsonifyedProject)
    {
        string settingsPath = Path.Combine(
            _appSettings._appSettings!.Workspace,
            _appSettingsState.SettingsFileName
        );
        WriteProjectInFile(settingsPath, jsonifyedProject);
    }

    public void WriteAutoSave(string jsonifyedProject)
    {
        string settingsPath = Path.Combine(
            _appSettings._appSettings!.Workspace,
            _programState.AutoSaveFile
        );
        Console.WriteLine(settingsPath);
        WriteProjectInFile(settingsPath, jsonifyedProject);
    }

    private SettingsData? ReadFile(string settingsPath)
    {
        ExistOrCreateProjectDirs();

        var settings = JsonConvert.DeserializeObject<SettingsData>(File.ReadAllText(settingsPath));

        if (settings != null)
        {
            settings.Path = Directory
                .GetParent(Directory.GetParent(settingsPath).FullName)
                .FullName;

            return settings;
        }

        return null;
    }

    public SettingsData? ReadSettings()
    {
        string settingsPath = Path.Combine(
            _appSettings._appSettings!.Workspace,
            _appSettingsState.SettingsFileName
        );

        return ReadFile(settingsPath);
    }

    public SettingsData? ReadSettings(string? path)
    {
        if (path != null)
        {
            return ReadFile(path);
        }
        return null;
    }
}

/// <summary>
/// Contains jsonifyed settings data
/// </summary>
public class SettingsData
{
    [JsonIgnore]
    public required string Path { get; set; }

    [JsonIgnore]
    public required string Name { get; set; }

    [JsonProperty("project_spine")]
    public required string Spine { get; set; }

    [JsonProperty("project_anim")]
    public required string Anim { get; set; }
}
