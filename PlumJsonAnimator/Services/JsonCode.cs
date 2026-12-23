using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using Newtonsoft.Json;
using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.AppEntities;
using PlumJsonAnimator.Models.SkeletonEntities;

// TODO: replace repetitions
// TODO: Logging
namespace PlumJsonAnimator.Services;

/// <summary>
/// Provides methods for converting project into json code
/// </summary>
public class JsonCode
{
    /// <summary>
    /// Contains information about json validation and provides updated validated data
    /// </summary>
    public class RegenerateResult
    {
        public required string Message { get; set; }
        public bool IsOk { get; set; }
        public object? UpdatedArray { get; set; }
    }

    private Prettify _prettify;
    private ProgramState _programState;
    private LocalizationService _localizationService;

    public JsonCode(
        ProgramState programState,
        Prettify prettify,
        LocalizationService localizationService
    )
    {
        _programState = programState;
        _prettify = prettify;
        _localizationService = localizationService;
    }

    /// <summary>
    /// Replaces irrelevant bones with relevant
    /// </summary>
    /// <param name="newBones">Dictionary obtained from the json code</param>
    /// <param name="oldBones">Dictionary obtained from the project</param>
    /// <returns>A dictionary containing only relevant data. The keys are names, the values are BoneData</returns>
    private Dictionary<string, BoneData> RegenerateBones(
        Dictionary<string, BoneData> newBones,
        Dictionary<string, BoneData> oldBones
    )
    {
        foreach (var kvp in newBones)
        {
            oldBones[kvp.Key] = kvp.Value;
        }

        var keysToRemove = oldBones.Keys.Except(newBones.Keys).ToList();
        foreach (var key in keysToRemove)
        {
            oldBones.Remove(key);
        }

        return oldBones;
    }

    /// <summary>
    /// Replaces irrelevant slots with relevant
    /// </summary>
    /// <param name="newSlots">Dictionary obtained from the json code</param>
    /// <param name="oldSlots">Dictionary obtained from the project</param>
    /// <returns>A dictionary containing only relevant data. The keys are names, the values are SlotData</returns>
    private Dictionary<string, SlotData> RegenerateSlots(
        Dictionary<string, SlotData> newSlots,
        Dictionary<string, SlotData> oldSlots
    )
    {
        foreach (var kvp in newSlots)
        {
            oldSlots[kvp.Key] = kvp.Value;
        }

        var keysToRemove = oldSlots.Keys.Except(newSlots.Keys).ToList();
        foreach (var key in keysToRemove)
        {
            oldSlots.Remove(key);
        }
        return oldSlots;
    }

    /// <summary>
    /// Replaces irrelevant skins with relevant
    /// </summary>
    /// <param name="newSkins">Dictionary obtained from the json code</param>
    /// <param name="oldSkins">Dictionary obtained from the project</param>
    /// <returns>A dictionary containing only relevant data. The keys are names, the values are SkinData</returns>
    private Dictionary<string, SkinData> RegenerateSkins(
        Dictionary<string, SkinData> newSkins,
        Dictionary<string, SkinData> oldSkins
    )
    {
        foreach (var kvp in newSkins)
        {
            oldSkins[kvp.Key] = kvp.Value;
        }

        var keysToRemove = oldSkins.Keys.Except(newSkins.Keys).ToList();
        foreach (var key in keysToRemove)
        {
            oldSkins.Remove(key);
        }
        return oldSkins;
    }

    /// <summary>
    /// Replaces irrelevant animations with relevant
    /// </summary>
    /// <param name="newAnimations">Dictionary obtained from the json code</param>
    /// <param name="oldAnimations">Dictionary obtained from the project</param>
    /// <returns>A dictionary containing only relevant data. The keys are names, the values are AnimayionData</returns>
    private Dictionary<string, AnimationData> RegenerateAnimations(
        Dictionary<string, AnimationData> newAnimations,
        Dictionary<string, AnimationData> oldAnimations
    )
    {
        foreach (var kvp in newAnimations)
        {
            oldAnimations[kvp.Key] = kvp.Value;
        }

        var keysToRemove = oldAnimations.Keys.Except(newAnimations.Keys).ToList();
        foreach (var key in keysToRemove)
        {
            oldAnimations.Remove(key);
        }
        return oldAnimations;
    }

    /// <summary>
    /// Generates project json data
    /// </summary>
    /// <param name="project">The project which have to be converted into json</param>
    /// <returns>CodeData</returns>
    public CodeData GenerateJSONData(Project project)
    {
        Dictionary<string, AnimationData> animations = new Dictionary<string, AnimationData>();
        for (int i = 0; i < project.Animations.Count; i++)
        {
            animations.Add(
                project.Animations[i].Name,
                project.Animations[i].GenerateJSONData(project.MainSkeleton)
            );
        }

        List<SlotData> slots = new List<SlotData>();
        foreach (Slot s in project!.Slots)
        {
            slots.Add(s.GenerateJSONData());
        }

        return new CodeData
        {
            Skeleton = project.GenerateMetaData(),
            Bones = project.MainSkeleton!.GenerateJSONData(),
            Slots = slots,
            Animations = animations,
            Skins = project.GenerateSkinsJSONData(),
        };
    }

    /// <summary>
    /// Sets the project json data to project
    /// </summary>
    /// <param name="project">Project that has to get data</param>
    public void GenerateCode(Project project)
    {
        var _text = JsonConvert.SerializeObject(GenerateJSONData(project), Consts.JsonSettings);

        _text = _prettify.prettify(_text);
        project.Code = _text;
    }

    /// <summary>
    /// Regenerates bones from json
    /// </summary>
    /// <param name="bones">Dictionary with bones data. The keys are bones names, values are bones jsonifyed data.</param>
    /// <example>
    /// ValidResult result=regenerateBones(bones);
    /// if (!result.IsOk)
    /// {
    ///     //DO SOMETHING
    /// }
    /// </example>
    /// <returns>ValoidResult, where UpdatedArray is selected bones</returns>
    private RegenerateResult regenerateBones(List<BoneData> bones, Project project)
    {
        List<BoneData> newBones = bones;
        List<BoneData> oldBones = project.MainSkeleton!.GenerateJSONData();
        Dictionary<string, BoneData> updatedBones = RegenerateBones(
            newBones.ToDictionary(b => b.Name, b => b),
            oldBones.ToDictionary(b => b.Name, b => b)
        );

        int rootBonesCount = 0;
        foreach (BoneData b in updatedBones.Values)
        {
            if (b.Name == null)
            {
                return new RegenerateResult
                {
                    Message =
                        $"{_localizationService.GetMessage(LocalizationConsts.ERROR)}: {_localizationService.GetMessage(LocalizationConsts.BONE_NULL_NAME_ERROR)}",
                    IsOk = false,
                    UpdatedArray = null,
                };
            }
            if (b.Parent == null)
            {
                rootBonesCount++;
            }
            else
            {
                bool parent = updatedBones.ContainsKey(b.Parent);
                if (parent == false)
                {
                    var template = _localizationService.GetMessage(
                        LocalizationConsts.BONE_PARENT_NULL_ERROR
                    );
                    return new RegenerateResult
                    {
                        Message =
                            $"{_localizationService.GetMessage(LocalizationConsts.ERROR)}: {string.Format(template, b.Name)}",
                        IsOk = false,
                        UpdatedArray = null,
                    };
                }
            }
        }

        if (rootBonesCount > 1)
        {
            return new RegenerateResult
            {
                Message =
                    $"{_localizationService.GetMessage(LocalizationConsts.ERROR)}: {_localizationService.GetMessage(LocalizationConsts.SEVERAL_ROOT_BONES)}",
                IsOk = false,
                UpdatedArray = null,
            };
        }
        else if (rootBonesCount < 1)
        {
            return new RegenerateResult
            {
                Message =
                    $"{_localizationService.GetMessage(LocalizationConsts.ERROR)}: {_localizationService.GetMessage(LocalizationConsts.NO_ROOT_BONE)}",
                IsOk = false,
                UpdatedArray = null,
            };
        }

        return new RegenerateResult
        {
            Message = "",
            IsOk = true,
            UpdatedArray = updatedBones,
        };
    }

    /// <summary>
    /// Regenerates slots from json
    /// </summary>
    /// <param name="slots">Dictionary with slots data. The keys are slots names, values are slots jsonifyed data.</param>
    /// <example>
    /// ValidResult result=regenerateSlots(slots);
    /// if (!result.IsOk)
    /// {
    ///     //DO SOMETHING
    /// }
    /// </example>
    /// <returns>ValoidResult, where UpdatedArray is selected slots</returns>
    private RegenerateResult regenerateSlots(List<SlotData> slots, Project project)
    {
        List<SlotData> newSlots = slots;
        List<SlotData> oldSlots = project.GenerateSlotsJSONData();
        Dictionary<string, SlotData> updatedSlots = RegenerateSlots(
            newSlots.ToDictionary(b => b.Name, b => b),
            oldSlots.ToDictionary(b => b.Name, b => b)
        );

        foreach (SlotData s in updatedSlots.Values)
        {
            if (s.Name == null)
            {
                return new RegenerateResult
                {
                    Message =
                        $"{_localizationService.GetMessage(LocalizationConsts.SLOT_NULL_NAME)}",
                    IsOk = false,
                    UpdatedArray = null,
                };
            }
        }

        return new RegenerateResult
        {
            Message = "",
            IsOk = true,
            UpdatedArray = updatedSlots,
        };
    }

    /// <summary>
    /// Regenerates skins from json
    /// </summary>
    /// <param name="skins">Dictionary with skins data. The keys are skins names, values are skins jsonifyed data.</param>
    /// <example>
    /// ValidResult result=regenerateSkins(skins);
    /// if (!result.IsOk)
    /// {
    ///     //DO SOMETHING
    /// }
    /// </example>
    /// <returns>ValoidResult, where UpdatedArray is selected skins</returns>
    private RegenerateResult regenerateSkins(List<SkinData> skins, Project project)
    {
        List<SkinData> newSkins = skins;
        List<SkinData> oldSkins = project.GenerateSkinsJSONData();
        Dictionary<string, SkinData> updatedSkins = RegenerateSkins(
            newSkins.ToDictionary(b => b.Name, b => b),
            oldSkins.ToDictionary(b => b.Name, b => b)
        );

        foreach (SkinData s in updatedSkins.Values)
        {
            if (s.Name == null)
            {
                return new RegenerateResult
                {
                    Message =
                        $"{_localizationService.GetMessage(LocalizationConsts.SLOT_NULL_NAME)}",
                    IsOk = false,
                    UpdatedArray = null,
                };
            }
        }

        return new RegenerateResult
        {
            Message = "",
            IsOk = true,
            UpdatedArray = updatedSkins,
        };
    }

    /// <summary>
    /// Regenerates animations from json
    /// </summary>
    /// <param name="animations">Dictionary with animations data. The keys are animations names, values are animations jsonifyed data.</param>
    /// <example>
    /// ValidResult result=regenerateAnimations(animations);
    /// if (!result.IsOk)
    /// {
    ///     //DO SOMETHING
    /// }
    /// </example>
    /// <returns>ValoidResult, where UpdatedArray is selected animations</returns>
    private RegenerateResult regenerateAnimations(
        Dictionary<string, AnimationData> animations,
        Project project
    )
    {
        Dictionary<string, AnimationData> newAnimations = animations;
        Dictionary<string, AnimationData> oldAnimations = project.GenerateAnimationsJSONData();
        Dictionary<string, AnimationData> updatedAnimations = RegenerateAnimations(
            newAnimations,
            oldAnimations
        );

        return new RegenerateResult
        {
            Message = "",
            IsOk = true,
            UpdatedArray = updatedAnimations,
        };
    }

    /// <summary>
    /// Regenerates project from its json code
    /// </summary>
    /// <param name="project">Project</param>
    /// <param name="needRegeneration">If true, recreates all project objects, else just validate</param>
    /// <example>
    /// ValidResult result=regenerate(project);
    /// if (!result.IsOk)
    /// {
    ///     //DO SOMETHING
    /// }
    /// </example>
    /// <returns>ValoidResult, where UpdatedArray is empty</returns>
    // TODO: разделить валиацию и регенерацию
    public RegenerateResult Regenerate(Project project, bool needRegeneration)
    {
        if (project.Code == null || project.Code == "")
        {
            return new RegenerateResult
            {
                Message = $"{_localizationService.GetMessage(LocalizationConsts.EMPTY_JSON)}",
                IsOk = false,
            };
        }

        var codeData = JsonConvert.DeserializeObject<CodeData>(project.Code);

        if (codeData == null)
        {
            return new RegenerateResult { Message = "", IsOk = false };
        }

        var boneResult = regenerateBones(codeData.Bones, project);
        if (!boneResult.IsOk)
        {
            return new RegenerateResult { Message = boneResult.Message, IsOk = false };
        }

        var slotResult = regenerateSlots(codeData.Slots, project);
        if (!slotResult.IsOk)
        {
            return new RegenerateResult { Message = slotResult.Message, IsOk = false };
        }

        var skinResult = regenerateSkins(codeData.Skins, project);
        if (!skinResult.IsOk)
        {
            return new RegenerateResult { Message = skinResult.Message, IsOk = false };
        }

        var animationResult = regenerateAnimations(codeData.Animations, project);
        if (!animationResult.IsOk)
        {
            return new RegenerateResult { Message = animationResult.Message, IsOk = false };
        }

        if (needRegeneration == true)
        {
            project.RegenerateProject(
                (Dictionary<string, BoneData>)boneResult.UpdatedArray,
                (Dictionary<string, SlotData>)slotResult.UpdatedArray,
                (Dictionary<string, SkinData>)skinResult.UpdatedArray,
                (Dictionary<string, AnimationData>)animationResult.UpdatedArray,
                _programState
            );
        }

        return new RegenerateResult { Message = "", IsOk = true };
    }
}

/// <summary>
/// Jsonifyed project
/// </summary>
public class CodeData
{
    [JsonProperty("skeleton")]
    public required MetaData Skeleton { get; set; }

    [JsonProperty("bones")]
    public required List<BoneData> Bones { get; set; }

    [JsonProperty("slots")]
    public required List<SlotData> Slots { get; set; }

    [JsonProperty("skins")]
    public required List<SkinData> Skins { get; set; }

    [JsonProperty("animations")]
    public required Dictionary<string, AnimationData> Animations { get; set; }
}
