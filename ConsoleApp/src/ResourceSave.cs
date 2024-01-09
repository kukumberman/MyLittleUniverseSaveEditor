using System;
using System.Collections.Generic;

namespace MyLittleUniverse
{
    public sealed class ResourceSave : SaveBase
    {
        public List<ResourceSaveData> r;

        public ResourceSaveData GetResource(ResourceType type)
        {
            var existingResource = r.Find(entry => entry.Type == type);

            if (existingResource == null)
            {
                throw new Exception("Save file is probably corrupted");
            }

            return existingResource;
        }
    }
}
