using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using ETModel.Proto;
using GameClass;
using ILRuntime.CLR.Method;
using ILRuntime.CLR.TypeSystem;
using ILRuntime.Runtime.Enviorment;
using ILRuntime.Runtime.Generated;
using ILRuntime.Runtime.Intepreter;
using SuperScrollView;
using UnityEngine;
using UnityEngine.EventSystems;

namespace ETModel
{
    public static class ILHelper
    {
        public static void InitILRuntime(ILRuntime.Runtime.Enviorment.AppDomain appdomain)
        {
            // 注册重定向函数

            // 注册委托
            appdomain.DelegateManager.RegisterMethodDelegate<List<object>>();
            appdomain.DelegateManager.RegisterMethodDelegate<AChannel, System.Net.Sockets.SocketError>();
            appdomain.DelegateManager.RegisterMethodDelegate<byte[], int, int>();
            appdomain.DelegateManager.RegisterMethodDelegate<IResponse>();
            appdomain.DelegateManager.RegisterMethodDelegate<Session, object>();
            appdomain.DelegateManager.RegisterMethodDelegate<Session, ushort, MemoryStream>();
            appdomain.DelegateManager.RegisterMethodDelegate<Session>();
            appdomain.DelegateManager.RegisterMethodDelegate<ILTypeInstance>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Google.Protobuf.Adapt_IMessage.Adaptor>();
            appdomain.DelegateManager.RegisterMethodDelegate<Google.Protobuf.Adapt_IMessage.Adaptor>();
            appdomain.DelegateManager.RegisterMethodDelegate<string, Action<UnityEngine.U2D.SpriteAtlas>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<string, bool>();
            appdomain.DelegateManager.RegisterMethodDelegate<object>();
            appdomain.DelegateManager.RegisterMethodDelegate<string>();
            appdomain.DelegateManager.RegisterMethodDelegate<object, object>();
            appdomain.DelegateManager.RegisterMethodDelegate<object, object, object>();
            appdomain.DelegateManager.RegisterMethodDelegate<BaseEventData>();
            appdomain.DelegateManager.RegisterMethodDelegate<PointerEventData>();
            appdomain.DelegateManager.RegisterMethodDelegate<AxisEventData>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Vector3>();
            appdomain.DelegateManager.RegisterMethodDelegate<Vector3>();
            appdomain.DelegateManager.RegisterMethodDelegate<float>();
            appdomain.DelegateManager.RegisterFunctionDelegate<float>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Vector2>();
            appdomain.DelegateManager.RegisterMethodDelegate<Vector2>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Color>();
            appdomain.DelegateManager.RegisterMethodDelegate<Color>();
            appdomain.DelegateManager.RegisterMethodDelegate<int>();
            appdomain.DelegateManager.RegisterFunctionDelegate<int>();
            appdomain.DelegateManager.RegisterFunctionDelegate<int, bool>();
            appdomain.DelegateManager.RegisterFunctionDelegate<int, int, bool>();
            appdomain.DelegateManager.RegisterFunctionDelegate<int, int, int>();
            appdomain.DelegateManager.RegisterFunctionDelegate<float, bool>();
            appdomain.DelegateManager.RegisterFunctionDelegate<LoopListView, int, LoopListViewItem>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Action<Single>, ETModel.ETTask>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.PetBaseProperties, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.Item, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<string, Sprite>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Vector2Int, int>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.PetBaseProperties, Excel.PetBaseProperties, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Google.Protobuf.Adapt_IMessage.Adaptor, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<GameClass.ExcelLoader>();
            appdomain.DelegateManager.RegisterFunctionDelegate<MistTipsParma, object>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.String>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ETModel.ETTask>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Int32, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<MistUnitPropTypeEnum, long, long>();
            appdomain.DelegateManager.RegisterFunctionDelegate<string, List<string>, GameObject>();
            appdomain.DelegateManager.RegisterMethodDelegate<RectTransform, bool, bool, float>();
            appdomain.DelegateManager.RegisterFunctionDelegate<int, int>();
            appdomain.DelegateManager.RegisterMethodDelegate<Transform, TextAnchor, Vector2, int, int>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.UI.Image, System.String, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<GPPlatform.Login.Output>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Int32, UnityEngine.GameObject>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.GameObject>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.MistSeasonReward, System.Int32>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Collections.Generic.List<ILRuntime.Runtime.Intepreter.ILTypeInstance>>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.String, System.String>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.ResourceCopy, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Single, System.String>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.Vector3, UnityEngine.TextAnchor, UnityEngine.Vector2, System.Int32, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.String, System.String, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Collections.Generic.Dictionary<System.String, System.Int32>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Object, ILRuntime.Runtime.Intepreter.ILTypeInstance>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, System.String>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Google.Protobuf.Adapt_IMessage.Adaptor, double>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.PetSkillLevelConfig, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.PetSkillLevelConfig, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Collections.Generic.List<System.Int32>, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, System.DateTime>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.ValueTuple<System.String, System.Boolean>, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.UI.RawImage, SpineShower>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.UI.RawImage>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Spine.Animation, System.String>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Int32, System.Int32>();
            appdomain.DelegateManager.RegisterMethodDelegate<GameClass.MistUnit>();
            appdomain.DelegateManager.RegisterMethodDelegate<ETModel.Proto.SC_MistForestTeamInfo>();
            appdomain.DelegateManager.RegisterMethodDelegate<ETModel.Proto.EnumMistTipsType, System.Collections.Generic.IEnumerable<ETModel.Proto.MistTipsParma>>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Collections.Generic.List<Google.Protobuf.Adapt_IMessage.Adaptor>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Spine.Animation, System.String>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.MainLineCheckPoint, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.PetUpProperties, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.Gift, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<GameClass.UI.LinkImageText.HrefInfo>();
            appdomain.DelegateManager.RegisterMethodDelegate<GameClass.UI.LocalizationImage>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Int32, String>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.String, System.Collections.Generic.List<System.String>>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Action>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Collections.Generic.List<Google.Protobuf.Adapt_IMessage.Adaptor>, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ETModel.Proto.FightParamTypeEnum, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Int32, ETModel.Proto.FightParamTypeEnum>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.String, System.Int32>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Int32, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Collections.Generic.List<System.Int32>, System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<UnityEngine.Vector3, UnityEngine.Vector3>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Object[]>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.Playables.PlayableDirector>();
            appdomain.DelegateManager.RegisterFunctionDelegate<GPPlatform.CustomServiceGetWoinfos.WoInfo, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Google.Protobuf.Adapt_IMessage.Adaptor, System.String>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Int64, System.String>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, ILRuntime.Runtime.Intepreter.ILTypeInstance>();
            appdomain.DelegateManager.RegisterMethodDelegate<ETModel.Proto.MistTeamInfo>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Boolean, System.Int32>();
            appdomain.DelegateManager.RegisterMethodDelegate<GameClass.EnumErrorOp>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Collections.Generic.KeyValuePair<System.Int32, System.Int32>, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<GPPlatform.ServerList.ServerInfo, System.String>();
            appdomain.DelegateManager.RegisterFunctionDelegate<GPPlatform.ServerList.ServerInfo, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.PetUpConsume, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<SuperScrollView.LoopListView, SuperScrollView.LoopListViewItem>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Int64, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, System.TimeSpan>();
            appdomain.DelegateManager.RegisterFunctionDelegate<GPPlatform.Login.Output, ETModel.ETTask>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Int32, Google.Protobuf.Adapt_IMessage.Adaptor>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Int32, ILRuntime.Runtime.Intepreter.ILTypeInstance>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Double>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.String, ILRuntime.Runtime.Intepreter.ILTypeInstance>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.String, GameClass.AudioAssetLoader.AudioAssetType>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.String, System.String>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Int64>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Int64>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Single, System.Single>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.String, UnityEngine.GameObject>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.PetRuneExp, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Collections.Generic.List<System.Int32>, GameClass.CellObject>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Collections.Generic.Dictionary<System.Int32, System.Collections.Generic.Dictionary<System.Int32, ILRuntime.Runtime.Intepreter.ILTypeInstance>>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.PetRuneExp, System.Int32>();
            appdomain.DelegateManager.RegisterMethodDelegate<GameClass.EnumErrorOp, System.Int32[]>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Google.Protobuf.Adapt_IMessage.Adaptor, ILRuntime.Runtime.Intepreter.ILTypeInstance>();
            appdomain.DelegateManager.RegisterFunctionDelegate<LocalEffectLoader, GameObject>();
            //appdomain.DelegateManager.RegisterFunctionDelegate<PlayerStatisticData, IEnumerable<PetStatisticData>>();
            //appdomain.DelegateManager.RegisterFunctionDelegate<PetStatisticData, StatisticData>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Threading.Tasks.Task<GPPlatform.UserLoginApproach>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<C_StatisticData, long>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.Purchasing.InitializationFailureReason>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.Vector3, UnityEngine.TextAnchor, UnityEngine.Vector2, System.Int32>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.Video.VideoPlayer>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Collections.Generic.KeyValuePair<System.Int32, System.Boolean>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Google.Protobuf.Adapt_IMessage.Adaptor, System.Int32>();
            appdomain.DelegateManager.RegisterMethodDelegate<GameClass.Buff>();
            appdomain.DelegateManager.RegisterMethodDelegate<int>();
            appdomain.DelegateManager.RegisterMethodDelegate<int, List<int>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<GPPlatform.ServerList.ServerInfo, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.ActivityBossReward, System.Collections.Generic.IEnumerable<System.Collections.Generic.List<System.Int32>>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.MainLineCheckPointEvent, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Int32, ETModel.ETTask>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Object, System.String>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Int32, UnityEngine.Color>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Google.Protobuf.Adapt_IMessage.Adaptor, System.Int64>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Int32, System.Collections.IEnumerator>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Collections.Generic.List<System.String>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<long, string>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Threading.Tasks.Task<GPPlatform.BindIdCardResult>>();
            appdomain.DelegateManager.RegisterMethodDelegate<List<int>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Threading.Tasks.Task>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Int32, System.String, System.Threading.Tasks.Task>();
            appdomain.DelegateManager.RegisterMethodDelegate<GPPlatform.AntiBindIdCard.Output>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.PetBaseProperties, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Collections.Generic.KeyValuePair<System.String, ILRuntime.Runtime.Intepreter.ILTypeInstance>, ILRuntime.Runtime.Intepreter.ILTypeInstance>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, System.Int64>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Threading.Tasks.Task<System.Int32>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<UnityEngine.GameObject, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<List<string>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Type, string>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, Google.Protobuf.Adapt_IMessage.Adaptor>();
            appdomain.DelegateManager.RegisterMethodDelegate<ETModel.Proto.EnumMistTipsType, System.Collections.Generic.IList<ETModel.Proto.MistTipsParma>>();
            appdomain.DelegateManager.RegisterMethodDelegate<Google.Protobuf.Collections.RepeatedField<Google.Protobuf.Adapt_IMessage.Adaptor>, Google.Protobuf.Adapt_IMessage.Adaptor>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Collections.Generic.KeyValuePair<System.String, ILRuntime.Runtime.Intepreter.ILTypeInstance>, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Threading.Tasks.Task<GPPlatform.HyzLoginUserInput>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.ShopConfig, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.ShopConfig, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, System.Double>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.ArenaRankingReward, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.MainLineMission, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Text.RegularExpressions.Match, System.String>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Collections.Generic.KeyValuePair<System.Int32, System.Collections.Generic.List<ILRuntime.Runtime.Intepreter.ILTypeInstance>>, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.Advertisements.ShowResult>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, float>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.GoConfig, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Linq.IGrouping<System.Int32, Excel.GoConfig>, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, ILRuntime.Runtime.Intepreter.ILTypeInstance, System.Int32>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Collections.Generic.Dictionary<System.String, System.Int32>, UnityEngine.UI.Image>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Linq.IGrouping<System.Int32, Excel.GoConfig>, System.Collections.Generic.List<Excel.GoConfig>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.GoldExchange, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Net.Sockets.SocketError>();
            appdomain.DelegateManager.RegisterMethodDelegate<IMModel.CodeEnum, System.String, System.Collections.Generic.List<IMModel.ChatContent>>();
            appdomain.DelegateManager.RegisterMethodDelegate<IMModel.ChatContent>();
            appdomain.DelegateManager.RegisterMethodDelegate<IMModel.CodeEnum, System.String>();
            appdomain.DelegateManager.RegisterMethodDelegate<IMModel.CodeEnum, System.String, System.Collections.Generic.List<IMModel.ChannelInfo>>();
            appdomain.DelegateManager.RegisterMethodDelegate<IMModel.CodeEnum, System.String, System.Collections.Generic.Dictionary<System.String, System.Int64>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Int32, System.Int32, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.GoConfig, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Collections.Generic.IList<UnityEngine.Vector3Int>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Collections.Generic.List<System.Int32>, System.String>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Collections.Generic.KeyValuePair<System.Int64, ILRuntime.Runtime.Intepreter.ILTypeInstance>, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<global::UnitUIModel>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.TimeSpan, System.String>();
            appdomain.DelegateManager.RegisterMethodDelegate<Spine.TrackEntry>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Linq.IGrouping<ILRuntime.Runtime.Intepreter.ILTypeInstance, Excel.PetGemConfig>, Excel.PetGemConfig>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.PetGemConfig, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, ILRuntime.Runtime.Intepreter.ILTypeInstance>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Collections.Generic.KeyValuePair<System.Int32, ILRuntime.Runtime.Intepreter.ILTypeInstance>, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Collections.Generic.KeyValuePair<System.Int32, ILRuntime.Runtime.Intepreter.ILTypeInstance>, ILRuntime.Runtime.Intepreter.ILTypeInstance>();
            appdomain.DelegateManager.RegisterFunctionDelegate<TheWarPetInfo, bool>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ILTypeInstance, int>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ETModel.TheWarTeamData.TeamSlot, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<GameClass.BattlePlayerInfo, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Collections.Generic.List<System.Int32>, System.Int32>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Collections.Generic.ICollection<ILRuntime.Runtime.Intepreter.ILTypeInstance>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.String, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<long, BattlePlayerInfo>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.PetResonanceCfg, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<GameClass.FunctionType, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, System.Int64>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ETModel.TheWarPetInfo, ILRuntime.Runtime.Intepreter.ILTypeInstance>();
            appdomain.DelegateManager.RegisterFunctionDelegate<UnityEngine.Vector2, System.Single>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Google.Protobuf.Adapt_IMessage.Adaptor, System.Object>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.PetResonanceCfg, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Linq.IGrouping<System.Int32, ILRuntime.Runtime.Intepreter.ILTypeInstance>, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ETModel.TheWarItem.BuffDescribtor, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ETModel.TheWarItem, bool>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.ValueTuple<System.String, System.Boolean>, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<TheWarPetInfo, int>();
            appdomain.DelegateManager.RegisterFunctionDelegate<TheWarStationTroopsData, int>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.Playerskill, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Int32, ILRuntime.Runtime.Intepreter.ILTypeInstance>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.VoidStoneConfig, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.DateTime>();
            appdomain.DelegateManager.RegisterMethodDelegate<GPPlatform.CreatePayOrder.Output>();
            appdomain.DelegateManager.RegisterFunctionDelegate<IMModel.ChannelInfo, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<GPPlatform.IPlatformAPI, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.Vector3, UnityEngine.TextAnchor, UnityEngine.Vector2, System.Int32, System.Collections.Generic.List<System.Object>>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.Purchasing.Product, UnityEngine.Purchasing.PurchaseFailureReason>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.String, UnityEngine.Transform, UnityEngine.GameObject>();
            appdomain.DelegateManager.RegisterMethodDelegate<BestHTTP.HTTPRequest, BestHTTP.HTTPResponse>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.String, System.Int32, UnityEngine.UI.Image>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.String, System.Int32, UnityEngine.Component>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.SpriteRenderer, System.String>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Type, UnityEngine.Transform, global::MistUnitHudItem>();
            appdomain.DelegateManager.RegisterMethodDelegate<global::MistUnitHudItem>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ETModel.Proto.MistNpcTaskData, System.Int32>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Int32, System.Single>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.Vector3, UnityEngine.TextAnchor, UnityEngine.Vector2, System.Int32, System.Int32, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<FightLogic_Hotfix.Scripts.Skill.PetClass, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Int32, System.Collections.Generic.List<System.Int32>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<SuperScrollView.LoopListViewItem, SuperScrollView.LoopListViewItem, System.Int32>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Collections.Generic.IList<Google.Protobuf.Adapt_IMessage.Adaptor>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<global::CImage, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<GPPlatform.AntiBindIdCard.Output, System.Threading.Tasks.Task<GPPlatform.AntiBindIdCard.Output>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<UnityEngine.Transform, UnityEngine.Transform, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.CrossArenaHonor, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<Google.Protobuf.Collections.RepeatedField<Google.Protobuf.Adapt_IMessage.Adaptor>>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.String, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<Google.Protobuf.Adapt_IMessage.Adaptor, Google.Protobuf.Adapt_IMessage.Adaptor>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.CrossArenaTaskAward, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<System.Collections.Generic.IList<Google.Protobuf.Adapt_IMessage.Adaptor>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<UnityEngine.Transform, UnityEngine.Transform, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Google.Protobuf.Adapt_IMessage.Adaptor, Google.Protobuf.Adapt_IMessage.Adaptor, System.Int32>();
            appdomain.DelegateManager.RegisterMethodDelegate<ETModel.Proto.MistLootPackItemDict>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.PetBaseProperties, System.Int64>();
            appdomain.DelegateManager.RegisterMethodDelegate<Google.Protobuf.Adapt_IMessage.Adaptor, Google.Protobuf.Collections.RepeatedField<Google.Protobuf.Adapt_IMessage.Adaptor>, Google.Protobuf.Adapt_IMessage.Adaptor>();
            appdomain.DelegateManager.RegisterMethodDelegate<ETModel.Proto.BattleCMD_ExplodeReward>();
            appdomain.DelegateManager.RegisterMethodDelegate<UnityEngine.Renderer, System.String>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.StoneRiftScience, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.StoneRiftScience, System.Int32>();
            appdomain.DelegateManager.RegisterFunctionDelegate<global::RoleSpineLoader, UnityEngine.GameObject>();
            appdomain.DelegateManager.RegisterFunctionDelegate<System.Linq.IGrouping<System.Int32, ILRuntime.Runtime.Intepreter.ILTypeInstance>, System.Collections.Generic.List<ILRuntime.Runtime.Intepreter.ILTypeInstance>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Excel.StoneRiftEffect, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<ILRuntime.Runtime.Intepreter.ILTypeInstance, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ETModel.Proto.MistAlchemyData, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ETModel.Proto.MistVipSkillData, System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<ETModel.Proto.MistShowData, System.Boolean>();
            appdomain.DelegateManager.RegisterMethodDelegate<Excel.TrainingPoint>();
            appdomain.DelegateManager.RegisterMethodDelegate<global::UniWebView, System.Int32, System.String>();
            appdomain.DelegateManager.RegisterMethodDelegate<global::UniWebView, global::UniWebViewMessage>();
            appdomain.DelegateManager.RegisterFunctionDelegate<global::UniWebView, System.Boolean>();

            appdomain.DelegateManager.RegisterDelegateConvertor<global::UniWebView.PageFinishedDelegate>((act) =>
            {
                return new global::UniWebView.PageFinishedDelegate((webView, statusCode, url) =>
                {
                    ((Action<global::UniWebView, System.Int32, System.String>)act)(webView, statusCode, url);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<global::UniWebView.MessageReceivedDelegate>((act) =>
            {
                return new global::UniWebView.MessageReceivedDelegate((webView, message) =>
                {
                    ((Action<global::UniWebView, global::UniWebViewMessage>)act)(webView, message);
                });
            });


            appdomain.DelegateManager.RegisterDelegateConvertor<System.Func<GPPlatform.AntiBindIdCard.Output, System.Threading.Tasks.Task>>((act) =>
            {
                return new System.Func<GPPlatform.AntiBindIdCard.Output, System.Threading.Tasks.Task>((arg) =>
                {
                    return ((Func<GPPlatform.AntiBindIdCard.Output, System.Threading.Tasks.Task>)act)(arg);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<System.Comparison<UnityEngine.Transform>>((act) =>
            {
                return new System.Comparison<UnityEngine.Transform>((x, y) =>
                {
                    return ((Func<UnityEngine.Transform, UnityEngine.Transform, System.Int32>) act)(x, y);
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<System.Comparison<SuperScrollView.LoopListViewItem>>((act) =>
            {
                return new System.Comparison<UnityEngine.Transform>((x, y) =>
                {
                    return ((Func<UnityEngine.Transform, UnityEngine.Transform, System.Int32>)act)(x, y);
                });
            });
            
            appdomain.DelegateManager.RegisterDelegateConvertor<System.Comparison<SuperScrollView.LoopListViewItem>>((act) =>
            {
                return new System.Comparison<SuperScrollView.LoopListViewItem>((x, y) =>
                {
                    return ((Func<SuperScrollView.LoopListViewItem, SuperScrollView.LoopListViewItem, System.Int32>)act)(x, y);
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<System.Action<UnityEngine.Vector3, UnityEngine.TextAnchor, UnityEngine.Vector2, System.Int32, System.Int32, System.Int32>>((act) =>
            {
                return new System.Action<UnityEngine.Vector3, UnityEngine.TextAnchor, UnityEngine.Vector2, System.Int32, System.Int32, System.Int32>((arg1, arg2, arg3, arg4, arg5, arg6) =>
                {
                    ((Action<UnityEngine.Vector3, UnityEngine.TextAnchor, UnityEngine.Vector2, System.Int32, System.Int32, System.Int32>)act)(arg1, arg2, arg3, arg4, arg5, arg6);
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<BestHTTP.OnRequestFinishedDelegate>((act) =>
            {
                return new BestHTTP.OnRequestFinishedDelegate((originalRequest, response) =>
                {
                    ((Action<BestHTTP.HTTPRequest, BestHTTP.HTTPResponse>)act)(originalRequest, response);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<System.Predicate<Google.Protobuf.Adapt_IMessage.Adaptor>>((act) =>
            {
                return new System.Predicate<Google.Protobuf.Adapt_IMessage.Adaptor>((obj) =>
                {
                    return ((Func<Google.Protobuf.Adapt_IMessage.Adaptor, System.Boolean>)act)(obj);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<System.Comparison<ILRuntime.Runtime.Intepreter.ILTypeInstance>>((act) =>
                {
                    return new System.Comparison<ILRuntime.Runtime.Intepreter.ILTypeInstance>((x, y) =>
                    {
                        return ((Func<ILRuntime.Runtime.Intepreter.ILTypeInstance, ILRuntime.Runtime.Intepreter.ILTypeInstance, System.Int32>)act)(x, y);
                    });
                });

            appdomain.DelegateManager.RegisterDelegateConvertor<UnityEngine.Events.UnityAction<UnityEngine.Vector2>>((act) =>
            {
                return new UnityEngine.Events.UnityAction<UnityEngine.Vector2>((arg0) =>
                {
                    ((Action<UnityEngine.Vector2>)act)(arg0);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<UnityEngine.Video.VideoPlayer.EventHandler>((act) =>
            {
                return new UnityEngine.Video.VideoPlayer.EventHandler((source) =>
                {
                    ((Action<UnityEngine.Video.VideoPlayer>)act)(source);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<global::TimeScaleChangeDelegate>((act) =>
            {
                return new global::TimeScaleChangeDelegate((newValue, oldValue) =>
                {
                    ((Action<System.Single, System.Single>)act)(newValue, oldValue);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<DG.Tweening.Core.DOSetter<System.Int64>>((act) =>
            {
                return new DG.Tweening.Core.DOSetter<System.Int64>((pNewValue) =>
                {
                    ((Action<System.Int64>)act)(pNewValue);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<System.Text.RegularExpressions.MatchEvaluator>((act) =>
            {
                return new System.Text.RegularExpressions.MatchEvaluator((match) =>
                {
                    return ((Func<System.Text.RegularExpressions.Match, System.String>)act)(match);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<DG.Tweening.Core.DOGetter<System.Int64>>((act) =>
            {
                return new DG.Tweening.Core.DOGetter<System.Int64>(() =>
                {
                    return ((Func<System.Int64>)act)();
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<System.Predicate<ILRuntime.Runtime.Intepreter.ILTypeInstance>>((act) =>
            {
                return new System.Predicate<ILRuntime.Runtime.Intepreter.ILTypeInstance>((obj) =>
                {
                    return ((Func<ILRuntime.Runtime.Intepreter.ILTypeInstance, System.Boolean>)act)(obj);
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<UnityEngine.Events.UnityAction<UnityEngine.EventSystems.BaseEventData>>((act) =>
            {
                return new UnityEngine.Events.UnityAction<UnityEngine.EventSystems.BaseEventData>((arg0) =>
                {
                    ((Action<UnityEngine.EventSystems.BaseEventData>)act)(arg0);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<DG.Tweening.Core.DOGetter<UnityEngine.Vector3>>((act) =>
            {
                return new DG.Tweening.Core.DOGetter<UnityEngine.Vector3>(() =>
                {
                    return ((Func<UnityEngine.Vector3>)act)();
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<DG.Tweening.Core.DOSetter<UnityEngine.Vector3>>((act) =>
            {
                return new DG.Tweening.Core.DOSetter<UnityEngine.Vector3>((pNewValue) =>
                {
                    ((Action<UnityEngine.Vector3>)act)(pNewValue);
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<DG.Tweening.Core.DOSetter<System.Int32>>((act) =>
            {
                return new DG.Tweening.Core.DOSetter<System.Int32>((pNewValue) =>
                {
                    ((Action<System.Int32>)act)(pNewValue);
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<DG.Tweening.TweenCallback>((act) =>
            {
                return new DG.Tweening.TweenCallback(() =>
                {
                    ((Action)act)();
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<DG.Tweening.Core.DOGetter<System.Int32>>((act) =>
            {
                return new DG.Tweening.Core.DOGetter<System.Int32>(() =>
                {
                    return ((Func<System.Int32>)act)();
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<Spine.AnimationState.TrackEntryDelegate>((act) =>
            {
                return new Spine.AnimationState.TrackEntryDelegate((trackEntry) =>
                {
                    ((Action<Spine.TrackEntry>)act)(trackEntry);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<Spine.AnimationState.TrackEntryDelegate>((act) =>
            {
                return new Spine.AnimationState.TrackEntryDelegate((trackEntry) =>
                {
                    ((Action<Spine.TrackEntry>)act)(trackEntry);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<UnityEngine.Events.UnityAction>((act) =>
            {
                return new UnityEngine.Events.UnityAction(() =>
                {
                    ((Action)act)();
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<DG.Tweening.Core.DOGetter<System.Single>>((act) =>
            {
                return new DG.Tweening.Core.DOGetter<System.Single>(() =>
                {
                    return ((Func<System.Single>)act)();
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<DG.Tweening.Core.DOSetter<System.Single>>((act) =>
            {
                return new DG.Tweening.Core.DOSetter<System.Single>((pNewValue) =>
                {
                    ((Action<System.Single>)act)(pNewValue);
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<UnityEngine.Events.UnityAction<System.Boolean>>((act) =>
            {
                return new UnityEngine.Events.UnityAction<System.Boolean>((arg0) =>
                {
                    ((Action<System.Boolean>)act)(arg0);
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<System.Comparison<System.Int32>>((act) =>
            {
                return new System.Comparison<System.Int32>((x, y) =>
                {
                    return ((Func<System.Int32, System.Int32, System.Int32>)act)(x, y);
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<System.Comparison<Google.Protobuf.Adapt_IMessage.Adaptor>>((act) =>
            {
                return new System.Comparison<Google.Protobuf.Adapt_IMessage.Adaptor>((x, y) =>
                {
                    return ((Func<Google.Protobuf.Adapt_IMessage.Adaptor, Google.Protobuf.Adapt_IMessage.Adaptor, System.Int32>)act)(x, y);
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<UnityEngine.Events.UnityAction<System.String>>((act) =>
            {
                return new UnityEngine.Events.UnityAction<System.String>((arg0) =>
                {
                    ((Action<System.String>)act)(arg0);
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<System.Predicate<Excel.PetBaseProperties>>((act) =>
            {
                return new System.Predicate<Excel.PetBaseProperties>((obj) =>
                {
                    return ((Func<Excel.PetBaseProperties, System.Boolean>)act)(obj);
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<System.Predicate<Excel.CrossArenaHonor>>((act) =>
            {

                return new System.Predicate<Excel.CrossArenaHonor>((obj) =>
                {
                    return ((Func<Excel.CrossArenaHonor, System.Boolean>)act)(obj);

                });

            });

            appdomain.DelegateManager.RegisterDelegateConvertor<System.Predicate<Excel.CrossArenaTaskAward>>((act) =>
            {
                return new System.Predicate<Excel.CrossArenaTaskAward>((obj) =>
                {
                    return ((Func<Excel.CrossArenaTaskAward, System.Boolean>)act)(obj);
                });
            });

            appdomain.DelegateManager.RegisterDelegateConvertor<System.Predicate<Excel.StoneRiftScience>>((act) =>
            {
                return new System.Predicate<Excel.StoneRiftScience>((obj) =>
                {
                    return ((Func<Excel.StoneRiftScience, System.Boolean>)act)(obj);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<System.Predicate<Excel.StoneRiftEffect>>((act) =>
            {
                return new System.Predicate<Excel.StoneRiftEffect>((obj) =>
                {
                    return ((Func<Excel.StoneRiftEffect, System.Boolean>)act)(obj);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<System.Predicate<global::CImage>>((act) =>
            {
                return new System.Predicate<global::CImage>((obj) =>
                {
                    return ((Func<global::CImage, System.Boolean>)act)(obj);
                });
            });
            
            appdomain.DelegateManager.RegisterDelegateConvertor<System.Predicate<System.Collections.Generic.List<System.Int32>>>((act) =>
            {
                return new System.Predicate<System.Collections.Generic.List<System.Int32>>((obj) =>
                {
                    return ((Func<System.Collections.Generic.List<System.Int32>, System.Boolean>)act)(obj);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<System.Predicate<System.Int32>>((act) =>
            {
                return new System.Predicate<System.Int32>((obj) =>
                {
                    return ((Func<System.Int32, System.Boolean>)act)(obj);
                });
            });
            appdomain.DelegateManager.RegisterDelegateConvertor<global::UniWebView.ShouldCloseDelegate>((act) =>
            {
                return new global::UniWebView.ShouldCloseDelegate((webView) =>
                {
                    return ((Func<global::UniWebView, System.Boolean>)act)(webView);
                });
            });


            //=============================================战斗Begin====================================================
            appdomain.DelegateManager.RegisterMethodDelegate<FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase, FightLogic_Hotfix.Scripts.Data.LogicObjectEvent, System.Object[]>();
            appdomain.DelegateManager.RegisterMethodDelegate<FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase>();
            appdomain.DelegateManager.RegisterDelegateConvertor<FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase.ObjectEvent>((act) =>
            {
                return new FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase.ObjectEvent((objectBase, evt, param) =>
                {
                    ((Action<FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase, FightLogic_Hotfix.Scripts.Data.LogicObjectEvent, System.Object[]>)act)(objectBase, evt, param);
                });
            });
            appdomain.DelegateManager.RegisterMethodDelegate<FightLogic_Hotfix.Scripts.Data.BattleEvent, System.Object[]>();
            appdomain.DelegateManager.RegisterMethodDelegate<FightLogic_Hotfix.Scripts.LogicObject.LogicLiveObject>();

            appdomain.DelegateManager.RegisterFunctionDelegate<System.Boolean>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Google.Protobuf.Adapt_IMessage.Adaptor, System.Collections.Generic.IEnumerable<Google.Protobuf.Adapt_IMessage.Adaptor>>();
            appdomain.DelegateManager.RegisterFunctionDelegate<Google.Protobuf.Adapt_IMessage.Adaptor, Google.Protobuf.Adapt_IMessage.Adaptor>();
            //=============================================战斗End====================================================


            CLRBindings.Initialize(appdomain);

            // 注册适配器
            Assembly assembly = typeof(Init).Assembly;
            foreach (Type type in assembly.GetTypes())
            {
                object[] attrs = type.GetCustomAttributes(typeof(ILAdapterAttribute), false);
                if (attrs.Length == 0)
                {
                    continue;
                }
                object obj = Activator.CreateInstance(type);
                CrossBindingAdaptor adaptor = obj as CrossBindingAdaptor;
                if (adaptor == null)
                {
                    continue;
                }
                appdomain.RegisterCrossBindingAdaptor(adaptor);
            }

            LitJson.JsonMapper.RegisterILRuntimeCLRRedirection(appdomain);
        }
    }
}