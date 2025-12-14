using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

using ILRuntime.CLR.TypeSystem;
using ILRuntime.CLR.Method;
using ILRuntime.Runtime.Enviorment;
using ILRuntime.Runtime.Intepreter;
using ILRuntime.Runtime.Stack;
using ILRuntime.Reflection;
using ILRuntime.CLR.Utils;

namespace ILRuntime.Runtime.Generated
{
    unsafe class ConsoleSetup_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::ConsoleSetup);

            field = type.GetField("OnTestReconnect", flag);
            app.RegisterCLRFieldGetter(field, get_OnTestReconnect_0);
            app.RegisterCLRFieldSetter(field, set_OnTestReconnect_0);
            field = type.GetField("OnAbortSession", flag);
            app.RegisterCLRFieldGetter(field, get_OnAbortSession_1);
            app.RegisterCLRFieldSetter(field, set_OnAbortSession_1);
            field = type.GetField("OnResumeSession", flag);
            app.RegisterCLRFieldGetter(field, get_OnResumeSession_2);
            app.RegisterCLRFieldSetter(field, set_OnResumeSession_2);
            field = type.GetField("OnShowUICommandExecute", flag);
            app.RegisterCLRFieldGetter(field, get_OnShowUICommandExecute_3);
            app.RegisterCLRFieldSetter(field, set_OnShowUICommandExecute_3);
            field = type.GetField("OnDisposeAllUI", flag);
            app.RegisterCLRFieldGetter(field, get_OnDisposeAllUI_4);
            app.RegisterCLRFieldSetter(field, set_OnDisposeAllUI_4);
            field = type.GetField("OnTestEnterFight", flag);
            app.RegisterCLRFieldGetter(field, get_OnTestEnterFight_5);
            app.RegisterCLRFieldSetter(field, set_OnTestEnterFight_5);
            field = type.GetField("OnTestEnterEditVirtualFight", flag);
            app.RegisterCLRFieldGetter(field, get_OnTestEnterEditVirtualFight_6);
            app.RegisterCLRFieldSetter(field, set_OnTestEnterEditVirtualFight_6);
            field = type.GetField("OnTestEnterVirtualFight", flag);
            app.RegisterCLRFieldGetter(field, get_OnTestEnterVirtualFight_7);
            app.RegisterCLRFieldSetter(field, set_OnTestEnterVirtualFight_7);
            field = type.GetField("OnOpenImmediatelyFightCheck", flag);
            app.RegisterCLRFieldGetter(field, get_OnOpenImmediatelyFightCheck_8);
            app.RegisterCLRFieldSetter(field, set_OnOpenImmediatelyFightCheck_8);
            field = type.GetField("NewbeeConsoleInvoke", flag);
            app.RegisterCLRFieldGetter(field, get_NewbeeConsoleInvoke_9);
            app.RegisterCLRFieldSetter(field, set_NewbeeConsoleInvoke_9);
            field = type.GetField("OnTestOfflineMist", flag);
            app.RegisterCLRFieldGetter(field, get_OnTestOfflineMist_10);
            app.RegisterCLRFieldSetter(field, set_OnTestOfflineMist_10);
            field = type.GetField("GetServerTime", flag);
            app.RegisterCLRFieldGetter(field, get_GetServerTime_11);
            app.RegisterCLRFieldSetter(field, set_GetServerTime_11);
            field = type.GetField("PrepareAccountAction", flag);
            app.RegisterCLRFieldGetter(field, get_PrepareAccountAction_12);
            app.RegisterCLRFieldSetter(field, set_PrepareAccountAction_12);
            field = type.GetField("ShowComicsAction", flag);
            app.RegisterCLRFieldGetter(field, get_ShowComicsAction_13);
            app.RegisterCLRFieldSetter(field, set_ShowComicsAction_13);
            field = type.GetField("OnShowForeignInvasionEffect", flag);
            app.RegisterCLRFieldGetter(field, get_OnShowForeignInvasionEffect_14);
            app.RegisterCLRFieldSetter(field, set_OnShowForeignInvasionEffect_14);
            field = type.GetField("OnFightNumberLogAction", flag);
            app.RegisterCLRFieldGetter(field, get_OnFightNumberLogAction_15);
            app.RegisterCLRFieldSetter(field, set_OnFightNumberLogAction_15);
            field = type.GetField("GetPageQueue", flag);
            app.RegisterCLRFieldGetter(field, get_GetPageQueue_16);
            app.RegisterCLRFieldSetter(field, set_GetPageQueue_16);
            field = type.GetField("OnRechargeClose", flag);
            app.RegisterCLRFieldGetter(field, get_OnRechargeClose_17);
            app.RegisterCLRFieldSetter(field, set_OnRechargeClose_17);
            field = type.GetField("OnHighService", flag);
            app.RegisterCLRFieldGetter(field, get_OnHighService_18);
            app.RegisterCLRFieldSetter(field, set_OnHighService_18);
            field = type.GetField("OnClaimWishReward", flag);
            app.RegisterCLRFieldGetter(field, get_OnClaimWishReward_19);
            app.RegisterCLRFieldSetter(field, set_OnClaimWishReward_19);
            field = type.GetField("OnClaimZeroReward", flag);
            app.RegisterCLRFieldGetter(field, get_OnClaimZeroReward_20);
            app.RegisterCLRFieldSetter(field, set_OnClaimZeroReward_20);
            field = type.GetField("UpdateRedPoint", flag);
            app.RegisterCLRFieldGetter(field, get_UpdateRedPoint_21);
            app.RegisterCLRFieldSetter(field, set_UpdateRedPoint_21);
            field = type.GetField("LookCurrecyBarReference", flag);
            app.RegisterCLRFieldGetter(field, get_LookCurrecyBarReference_22);
            app.RegisterCLRFieldSetter(field, set_LookCurrecyBarReference_22);


        }



        static object get_OnTestReconnect_0(ref object o)
        {
            return global::ConsoleSetup.OnTestReconnect;
        }
        static void set_OnTestReconnect_0(ref object o, object v)
        {
            global::ConsoleSetup.OnTestReconnect = (System.Action<System.Int32>)v;
        }
        static object get_OnAbortSession_1(ref object o)
        {
            return global::ConsoleSetup.OnAbortSession;
        }
        static void set_OnAbortSession_1(ref object o, object v)
        {
            global::ConsoleSetup.OnAbortSession = (System.Action<System.Int32>)v;
        }
        static object get_OnResumeSession_2(ref object o)
        {
            return global::ConsoleSetup.OnResumeSession;
        }
        static void set_OnResumeSession_2(ref object o, object v)
        {
            global::ConsoleSetup.OnResumeSession = (System.Action<System.Int32>)v;
        }
        static object get_OnShowUICommandExecute_3(ref object o)
        {
            return global::ConsoleSetup.OnShowUICommandExecute;
        }
        static void set_OnShowUICommandExecute_3(ref object o, object v)
        {
            global::ConsoleSetup.OnShowUICommandExecute = (System.Action<System.String>)v;
        }
        static object get_OnDisposeAllUI_4(ref object o)
        {
            return global::ConsoleSetup.OnDisposeAllUI;
        }
        static void set_OnDisposeAllUI_4(ref object o, object v)
        {
            global::ConsoleSetup.OnDisposeAllUI = (System.Action)v;
        }
        static object get_OnTestEnterFight_5(ref object o)
        {
            return global::ConsoleSetup.OnTestEnterFight;
        }
        static void set_OnTestEnterFight_5(ref object o, object v)
        {
            global::ConsoleSetup.OnTestEnterFight = (System.Action<System.Int32>)v;
        }
        static object get_OnTestEnterEditVirtualFight_6(ref object o)
        {
            return global::ConsoleSetup.OnTestEnterEditVirtualFight;
        }
        static void set_OnTestEnterEditVirtualFight_6(ref object o, object v)
        {
            global::ConsoleSetup.OnTestEnterEditVirtualFight = (System.Action)v;
        }
        static object get_OnTestEnterVirtualFight_7(ref object o)
        {
            return global::ConsoleSetup.OnTestEnterVirtualFight;
        }
        static void set_OnTestEnterVirtualFight_7(ref object o, object v)
        {
            global::ConsoleSetup.OnTestEnterVirtualFight = (System.Action)v;
        }
        static object get_OnOpenImmediatelyFightCheck_8(ref object o)
        {
            return global::ConsoleSetup.OnOpenImmediatelyFightCheck;
        }
        static void set_OnOpenImmediatelyFightCheck_8(ref object o, object v)
        {
            global::ConsoleSetup.OnOpenImmediatelyFightCheck = (System.Action<System.Boolean>)v;
        }
        static object get_NewbeeConsoleInvoke_9(ref object o)
        {
            return global::ConsoleSetup.NewbeeConsoleInvoke;
        }
        static void set_NewbeeConsoleInvoke_9(ref object o, object v)
        {
            global::ConsoleSetup.NewbeeConsoleInvoke = (System.Action)v;
        }
        static object get_OnTestOfflineMist_10(ref object o)
        {
            return global::ConsoleSetup.OnTestOfflineMist;
        }
        static void set_OnTestOfflineMist_10(ref object o, object v)
        {
            global::ConsoleSetup.OnTestOfflineMist = (System.Action<System.Int32>)v;
        }
        static object get_GetServerTime_11(ref object o)
        {
            return global::ConsoleSetup.GetServerTime;
        }
        static void set_GetServerTime_11(ref object o, object v)
        {
            global::ConsoleSetup.GetServerTime = (System.Func<System.DateTime>)v;
        }
        static object get_PrepareAccountAction_12(ref object o)
        {
            return global::ConsoleSetup.PrepareAccountAction;
        }
        static void set_PrepareAccountAction_12(ref object o, object v)
        {
            global::ConsoleSetup.PrepareAccountAction = (System.Action)v;
        }
        static object get_ShowComicsAction_13(ref object o)
        {
            return global::ConsoleSetup.ShowComicsAction;
        }
        static void set_ShowComicsAction_13(ref object o, object v)
        {
            global::ConsoleSetup.ShowComicsAction = (System.Action<System.Int32>)v;
        }
        static object get_OnShowForeignInvasionEffect_14(ref object o)
        {
            return global::ConsoleSetup.OnShowForeignInvasionEffect;
        }
        static void set_OnShowForeignInvasionEffect_14(ref object o, object v)
        {
            global::ConsoleSetup.OnShowForeignInvasionEffect = (System.Action)v;
        }
        static object get_OnFightNumberLogAction_15(ref object o)
        {
            return global::ConsoleSetup.OnFightNumberLogAction;
        }
        static void set_OnFightNumberLogAction_15(ref object o, object v)
        {
            global::ConsoleSetup.OnFightNumberLogAction = (System.Action)v;
        }
        static object get_GetPageQueue_16(ref object o)
        {
            return global::ConsoleSetup.GetPageQueue;
        }
        static void set_GetPageQueue_16(ref object o, object v)
        {
            global::ConsoleSetup.GetPageQueue = (System.Func<System.Collections.Generic.List<System.String>>)v;
        }
        static object get_OnRechargeClose_17(ref object o)
        {
            return global::ConsoleSetup.OnRechargeClose;
        }
        static void set_OnRechargeClose_17(ref object o, object v)
        {
            global::ConsoleSetup.OnRechargeClose = (System.Action)v;
        }
        static object get_OnHighService_18(ref object o)
        {
            return global::ConsoleSetup.OnHighService;
        }
        static void set_OnHighService_18(ref object o, object v)
        {
            global::ConsoleSetup.OnHighService = (System.Action)v;
        }
        static object get_OnClaimWishReward_19(ref object o)
        {
            return global::ConsoleSetup.OnClaimWishReward;
        }
        static void set_OnClaimWishReward_19(ref object o, object v)
        {
            global::ConsoleSetup.OnClaimWishReward = (System.Action<System.String>)v;
        }
        static object get_OnClaimZeroReward_20(ref object o)
        {
            return global::ConsoleSetup.OnClaimZeroReward;
        }
        static void set_OnClaimZeroReward_20(ref object o, object v)
        {
            global::ConsoleSetup.OnClaimZeroReward = (System.Action<System.String>)v;
        }
        static object get_UpdateRedPoint_21(ref object o)
        {
            return global::ConsoleSetup.UpdateRedPoint;
        }
        static void set_UpdateRedPoint_21(ref object o, object v)
        {
            global::ConsoleSetup.UpdateRedPoint = (System.Action<System.Int32, System.Boolean>)v;
        }
        static object get_LookCurrecyBarReference_22(ref object o)
        {
            return global::ConsoleSetup.LookCurrecyBarReference;
        }
        static void set_LookCurrecyBarReference_22(ref object o, object v)
        {
            global::ConsoleSetup.LookCurrecyBarReference = (System.Action)v;
        }


    }
}
