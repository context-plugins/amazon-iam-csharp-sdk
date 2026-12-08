using System.Net.Http;

namespace AmazonIam.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
