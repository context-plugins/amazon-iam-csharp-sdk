using System;
using System.Text.Json.Serialization;
using AmazonIam.Core.Enum;

namespace AmazonIam.Models.Enums;

/// <summary>
/// The version of the global endpoint token. Version 1 tokens are valid only in Amazon Web Services Regions that are available by default. These tokens do not work in manually enabled Regions, such as Asia Pacific (Hong Kong). Version 2 tokens are valid in all Regions. However, version 2 tokens are longer and might affect systems where you temporarily store tokens. For information, see Activating and deactivating STS in an Amazon Web Services Region in the IAM User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<GlobalEndpointTokenVersion>))]
public sealed class GlobalEndpointTokenVersion : OpenStringEnum<GlobalEndpointTokenVersion>
{
    private GlobalEndpointTokenVersion(string value) : base(value)
    {
    }

    public static readonly GlobalEndpointTokenVersion V1Token = new("v1Token");

    public static readonly GlobalEndpointTokenVersion V2Token = new("v2Token");

    public TResult Match<TResult>(Func<TResult> onV1Token, Func<TResult> onV2Token, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == V1Token => onV1Token(),
            _ when this == V2Token => onV2Token(),
            _ => otherwise(Value)
        };

    public void Match(Action onV1Token, Action onV2Token, Action<string> otherwise)
    {
        if (this == V1Token) onV1Token();
        else if (this == V2Token) onV2Token();
        else otherwise(Value);
    }
}
