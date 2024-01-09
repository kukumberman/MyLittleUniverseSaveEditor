using System;
using System.Collections.Generic;

namespace MyLittleUniverse
{
    public static class Cheeto
    {
        public static List<ResourceType> CheatCheckList = new List<ResourceType>
        {
            ResourceType.DragonstoneAir,
            ResourceType.DragonstoneFire,
            ResourceType.DragonstoneLight,
            ResourceType.DragonstonePoison,
            ResourceType.DragonstoneShadow,
            ResourceType.DragonstoneWater,
            ResourceType.CyclopeEye,
            ResourceType.CerberusCollar,
            ResourceType.EmeraldTablet,
            ResourceType.Farmer,
            ResourceType.HarpieWings,
            ResourceType.MedusaHead,
            ResourceType.MinotaurHead,
            ResourceType.PoseidonCrown,
            ResourceType.PurificationStaff,
            ResourceType.SoulCleopatra,
            ResourceType.SourceCore,
            ResourceType.Tailor,
            ResourceType.Troll
        };

        [Obsolete]
        public static void SetResourcesAmount(List<ResourceSaveData> resources, int amount)
        {
            for (int i = 0, length = resources.Count; i < length; i++)
            {
                if (CheatCheckList.Contains((ResourceType)resources[i].t))
                {
                    continue;
                }

                resources[i].a2.SetInt(amount);
            }
        }
    }
}
