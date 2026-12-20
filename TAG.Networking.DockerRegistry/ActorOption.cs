using System;
using Waher.Persistence;

namespace TAG.Networking.DockerRegistry
{
    public class ActorOption
    {
        public CaseInsensitiveString Name = CaseInsensitiveString.Empty;
        public object? Value = null;

        public ActorOption()
        {

        }

        public ActorOption(CaseInsensitiveString Name, object? Value)
        {
            this.Name = Name;
            this.Value = Value;
        }
    }
}
