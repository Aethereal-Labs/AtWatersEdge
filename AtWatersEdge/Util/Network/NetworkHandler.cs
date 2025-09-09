using AtWatersEdge.Util.Config;
using ProtoBuf;
using Vintagestory.API.Client;
using Vintagestory.API.Common;
using Vintagestory.API.Config;
using Vintagestory.API.Server;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;

namespace AtWatersEdge.Util.Network
{
    public class NetworkHandler
    {
        internal void RegisterMessages(ICoreAPI api)
        {
            api.Network
                .RegisterChannel("atwatersedge_serverchannel")
                .RegisterMessageType(typeof(ServerConfigFromServerMessage))
                .RegisterMessageType(typeof(OnPlayerLoginMessage));
            ; 
        }

        #region Client
        IClientNetworkChannel clientChannel;
        ICoreClientAPI clientApi;
        public void InitializeClientSideNetworkHandler(ICoreClientAPI capi) {
            clientApi = capi;

            clientChannel = capi.Network.GetChannel("atwatersedge_serverchannel")
                .SetMessageHandler<ServerConfigFromServerMessage>(RecieveToolConfigAction);
            //;

        }

        //SetToolConfigValues received from Server
        private void RecieveToolConfigAction(ServerConfigFromServerMessage serverConfig)
        {
            //Fired when the server sends the ToolConfig information to the player's client after login

            //Set Client AtWatersEdge_Config from Server
            
            AtWatersEdgeConfig.Current.cattailUseConfigValues = serverConfig.cattailUseConfigValues;

            AtWatersEdgeConfig.Current.cattailSproutingToHarvestable = serverConfig.cattailSproutingToHarvestable;

            AtWatersEdgeConfig.Current.cattailHarvestableToFullGrown = serverConfig.cattailHarvestableToFullGrown;

            AtWatersEdgeConfig.Current.papyrusUseConfigValues = serverConfig.papyrusUseConfigValues;

            AtWatersEdgeConfig.Current.papyrusSproutingToHarvestable = serverConfig.papyrusSproutingToHarvestable;

            AtWatersEdgeConfig.Current.papyrusHarvestableToFullGrown = serverConfig.papyrusHarvestableToFullGrown;

            AtWatersEdgeConfig.Current.useDaysPerMonthmod = serverConfig.useDaysPerMonthmod;

            AtWatersEdgeConfig.Current.allowPlantOnLand = serverConfig.allowPlantOnLand;

        }
        #endregion

        #region server
        IServerNetworkChannel serverChannel;
        ICoreServerAPI serverApi;
        public void InitializeServerSideNetworkHandler(ICoreServerAPI api)
        {
            serverApi = api;

            //Listen for player join events
            api.Event.PlayerJoin += OnPlayerJoin;

            serverChannel = api.Network.GetChannel("atwatersedge_serverchannel")
                .SetMessageHandler<OnPlayerLoginMessage>(OnPlayerJoin);

        }

        private void OnPlayerJoin(IServerPlayer player)
        {
            OnPlayerJoin(player, new OnPlayerLoginMessage());
        }

        //Send a packet on the client channel containing a new instance of ToolConfigFromServerMessage
        //Which is pre-loaded on creation with all the values for Tool Config.
        private void OnPlayerJoin(IServerPlayer fromPlayer, OnPlayerLoginMessage packet)
        {
            serverChannel.SendPacket(new ServerConfigFromServerMessage(), fromPlayer);
        }

        #endregion

        [ProtoContract]
        class NetworkApiTestMessage
        {
            [ProtoMember(1)]
            public string message;
        }

        [ProtoContract]
        class NetworkApiTestResponse
        {
            [ProtoMember(1)]
            public string response;
        }

        [ProtoContract]
        class ServerConfigFromServerMessage
        {
            [ProtoMember(1)]
            public bool cattailUseConfigValues = AtWatersEdgeConfig.Current.cattailUseConfigValues;
            [ProtoMember(2)]
            public double cattailSproutingToHarvestable = AtWatersEdgeConfig.Current.cattailSproutingToHarvestable;
            [ProtoMember(3)]
            public double cattailHarvestableToFullGrown = AtWatersEdgeConfig.Current.cattailHarvestableToFullGrown;
            [ProtoMember(4)]
            public bool papyrusUseConfigValues = AtWatersEdgeConfig.Current.papyrusUseConfigValues;
            [ProtoMember(5)]
            public double papyrusSproutingToHarvestable = AtWatersEdgeConfig.Current.papyrusSproutingToHarvestable;
            [ProtoMember(6)]
            public double papyrusHarvestableToFullGrown = AtWatersEdgeConfig.Current.papyrusHarvestableToFullGrown;
            [ProtoMember(7)]
            public bool useDaysPerMonthmod = AtWatersEdgeConfig.Current.useDaysPerMonthmod = true;
            [ProtoMember(8)]
            public bool allowPlantOnLand = AtWatersEdgeConfig.Current.allowPlantOnLand = true;
        }

        [ProtoContract]
        class OnPlayerLoginMessage
        {
            [ProtoMember(1)]
            IPlayer[] player;
        }
    }
}
