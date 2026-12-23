using System;
using Newtonsoft.Json;
using PlumJsonAnimator.Common.Constants;
using PlumJsonAnimator.Common.Converters;
using PlumJsonAnimator.Common.States;
using PlumJsonAnimator.Models.Easing;

namespace PlumJsonAnimator.Common.Interfaces;

public abstract class IKeyframeType(IEasing curve, double time)
{
    protected double _time = time;
    public IEasing Curve { get; set; } = curve;

    public abstract IKeyframeTypeData GenerateJSONData();

    public String GenerateCode()
    {
        return JsonConvert.SerializeObject(GenerateJSONData(), Consts.JsonSettings);
    }
}

public class IKeyframeTypeData()
{
    [JsonProperty("time")]
    public Double? Time { get; set; }

    [JsonProperty("curve", NullValueHandling = NullValueHandling.Ignore)]
    [JsonConverter(typeof(EasingConverter))]
    public IEasing? Curve { get; set; } = new LinearEasing();

    [JsonProperty("x", NullValueHandling = NullValueHandling.Ignore)]
    public Double? X { get; set; }

    [JsonProperty("y", NullValueHandling = NullValueHandling.Ignore)]
    public Double? Y { get; set; }

    [JsonProperty("value", NullValueHandling = NullValueHandling.Ignore)]
    public Double? Value { get; set; }

    public bool ShouldSerializeCurve() => Curve is not LinearEasing && Curve is not null;
}
