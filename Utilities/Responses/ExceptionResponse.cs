using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Utilities.Responses
{
    public record ExceptionResponse(string Message, string? TraceId = null, IEnumerable<string>? Errors = null, string? Detail = null);
}
