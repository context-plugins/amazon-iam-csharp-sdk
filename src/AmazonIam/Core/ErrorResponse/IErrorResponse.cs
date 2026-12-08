using System.Threading;
using System.Threading.Tasks;
using AmazonIam.Core.Models;

namespace AmazonIam.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
