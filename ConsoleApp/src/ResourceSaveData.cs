using System;
using Newtonsoft.Json;
using CodeStage.AntiCheat.ObscuredTypes;

namespace MyLittleUniverse
{
    public sealed class ResourceSaveData
    {
        // type as ResourceType
        public int t;

        // old amount
        public int a;

        // amount
        [Obsolete]
        [JsonIgnore]
        public ObscuredInt a2;

        // total
        public int c;

        [JsonIgnore]
        public ResourceType Type
        {
            get { return (ResourceType)this.t; }
            set { this.t = (int)value; }
        }

        [JsonIgnore]
        public int Total
        {
            get { return this.c; }
            set { this.c = value; }
        }

        [JsonIgnore]
        public int Amount
        {
            get { return this.a; }
            set { this.a = value; }
        }
    }
}
