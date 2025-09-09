using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Text;
using Vintagestory.API.Common;

namespace AtWatersEdge.Util.Config
{
    [ProtoContract()]
    class AtWatersEdgeConfig
    {
        [ProtoMember(1)]
        public bool cattailUseConfigValues = false;
        [ProtoMember(2)]
        public double cattailSproutingToHarvestable = 84;
        [ProtoMember(3)]
        public double cattailHarvestableToFullGrown = 168;
        [ProtoMember(4)]
        public bool papyrusUseConfigValues = false;
        [ProtoMember(5)]
        public double papyrusSproutingToHarvestable = 66;
        [ProtoMember(6)]
        public double papyrusHarvestableToFullGrown = 132;
        [ProtoMember(7)]
        public bool useDaysPerMonthmod = true;
        [ProtoMember(8)]
        public bool allowPlantOnLand = true;

        public AtWatersEdgeConfig()
        { }

        public static AtWatersEdgeConfig Current { get; set; }

        public static AtWatersEdgeConfig GetDefault()
        {
            AtWatersEdgeConfig defaultConfig = new();

            defaultConfig.cattailUseConfigValues = false;
            defaultConfig.cattailSproutingToHarvestable = 84;
            defaultConfig.cattailHarvestableToFullGrown = 168;
            defaultConfig.papyrusUseConfigValues = false;
            defaultConfig.papyrusSproutingToHarvestable = 66;
            defaultConfig.papyrusHarvestableToFullGrown = 132;
            defaultConfig.useDaysPerMonthmod = true;
            defaultConfig.allowPlantOnLand = true;

            return defaultConfig;
        }

        public static void createConfigFile(ICoreAPI api)
        {
            //Tool/Workstation Config
            //Check for Existing Config file, create one if none exists
            try
            {
                var Config = api.LoadModConfig<AtWatersEdgeConfig>("atwatersedge/atwatersedge_config.json");
                if (Config != null)
                {
                    api.Logger.Notification("At Waters Edge Mod Config successfully loaded.");
                    AtWatersEdgeConfig.Current = Config;
                }
                else
                {
                    api.Logger.Notification("No At Waters Edge Mod Config specified. Falling back to default settings");
                    AtWatersEdgeConfig.Current = AtWatersEdgeConfig.GetDefault();
                }
            }
            catch
            {
                AtWatersEdgeConfig.Current = AtWatersEdgeConfig.GetDefault();
                api.Logger.Error("At Waters Edge failed to load custom mod configuration. Falling back to default settings!");
            }
            finally
            {
                api.StoreModConfig(AtWatersEdgeConfig.Current, "atwatersedge/atwatersedge_config.json");
            }
        }
    }
}
