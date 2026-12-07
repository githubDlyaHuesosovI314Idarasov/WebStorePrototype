using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.Base
{
    public record BaseUserMessage(String To, String Template, Dictionary<String, String> Data);
}
