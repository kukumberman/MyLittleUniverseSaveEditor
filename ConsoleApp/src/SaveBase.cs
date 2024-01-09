using System;
using Newtonsoft.Json;

namespace MyLittleUniverse
{
    public abstract class SaveBase
    {
        public string savedVersion;

        [Obsolete]
        [JsonIgnore]
        public string cloudUpdateEnqueued;
    }
}
