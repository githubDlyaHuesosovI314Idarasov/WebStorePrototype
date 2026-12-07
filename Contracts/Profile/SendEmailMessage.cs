using Contracts.Base;
using System;
using System.Collections.Generic;
using System.Text;

namespace Contracts.Profile
{
    public record SendEmailMessage : BaseUserMessage
    {
        public SendEmailMessage(String To, String Template, Dictionary<String, String> Data) : base(To, Template, Data) { }
    }
}
