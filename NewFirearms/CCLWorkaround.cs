using System.Collections.Generic;
using HarmonyLib;

namespace NewFirearms
{
    // CCL can't properly override some vanilla item behavior, so this shim exists.
    // The project intentionally keeps the compatibility layer small and explicit.
    [HarmonyPatch(typeof(Item), "SetupItems")]
    [HarmonyAfter("CasualtiesMP")]
    public static class CCLWorkaround
    {

        static void Postfix()
        {
            Item.GlobalItems["boxof12gauge"].useAction = delegate(Body body, Item item)
            {
                item.GetComponent<RshMag>().OnInventoryUse(body);
            };
            Item.GlobalItems["smallmagazine"].useAction = delegate(Body body, Item item)
            {
                item.GetComponent<RshMag>().OnInventoryUse(body);
            };
            Item.GlobalItems["riflemagazine"].useAction = delegate(Body body, Item item)
            {
                item.GetComponent<RshMag>().OnInventoryUse(body);
            };
            Item.GlobalItems["pistol"].useAction = delegate(Body body, Item item)
            {
                item.GetComponent<RshGun>().RemoveMag(body);
            };
            Item.GlobalItems["shotgun"].useAction = delegate(Body body, Item item)
            {
                item.GetComponent<RshGun>().RemoveMag(body);
            };
            Item.GlobalItems["rifle"].useAction = delegate(Body body, Item item)
            {
                item.GetComponent<RshGun>().RemoveMag(body);
            };
            Item.GlobalItems["makeshiftrifle"].useAction = delegate(Body body, Item item)
            {
                item.GetComponent<RshGun>().RemoveMag(body);
            };
        }
    }
}
