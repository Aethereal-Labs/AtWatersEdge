using atwatersedge.Items;
using AtWatersEdge.BlockEntities;
using AtWatersEdge.Blocks;
using AtWatersEdge.Util.Config;
using AtWatersEdge.Util.Network;
using System;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Server;

namespace AtWatersEdge
{
    public class AtWatersEdge : ModSystem
    {
        public static double daysPerMonthMod;
        NetworkHandler networkHandler;

        #region client
        public override void StartClientSide(ICoreClientAPI api)
        {
            networkHandler.InitializeClientSideNetworkHandler(api);

        }
        #endregion

        #region server
        public override void StartServerSide(ICoreServerAPI api)
        {
            networkHandler.InitializeServerSideNetworkHandler(api);
        }
        #endregion server

        public override void Start(ICoreAPI api)
        {
            networkHandler = new NetworkHandler();
            base.Start(api);

            //Register Block Entities
            api.RegisterBlockEntityClass("awebetransient", typeof(AWEBETransient));

            //Register Items
            api.RegisterItemClass("awereeditem", typeof(AWECattailRoot));

            //Register Blocks
            api.RegisterBlockClass("awereeds", typeof(AWEReeds));

            //Registers Channels and Message Types
            networkHandler.RegisterMessages(api);

            AtWatersEdgeConfig.createConfigFile(api);

            daysPerMonthMod = AtWatersEdgeConfig.Current.useDaysPerMonthmod?(float)api.World.Config.GetAsInt("daysPerMonth") / 9f:1f;
        }
    }
}
