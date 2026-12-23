using System;
using System.Threading.Tasks;
using Newtonsoft.Json;

namespace PlumJsonAnimator.Common.Constants;

public static class Consts
{
    public const int MaxHistoryCapacity = 50;
    public const string ResourceDragData = "Resource";
    public const string ProgramExt = ".plmjsn";
    public const int BaseCanvasSize = 1000;
    public static readonly JsonSerializerSettings JsonSettings = new JsonSerializerSettings
    {
        Formatting = Formatting.Indented,
        NullValueHandling = NullValueHandling.Ignore,
        DefaultValueHandling = DefaultValueHandling.IgnoreAndPopulate,
    };

    public static ParallelOptions GetParallelOptions()
    {
        int processorCount = Environment.ProcessorCount;
        var parallelOptions = new ParallelOptions { MaxDegreeOfParallelism = processorCount };
        return parallelOptions;
    }
}
