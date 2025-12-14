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
    unsafe class FightLogic_Hotfix_Scripts_Data_C_PlayerBaseInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo);

            field = type.GetField("playerId", flag);
            app.RegisterCLRFieldGetter(field, get_playerId_0);
            app.RegisterCLRFieldSetter(field, set_playerId_0);
            field = type.GetField("playerName", flag);
            app.RegisterCLRFieldGetter(field, get_playerName_1);
            app.RegisterCLRFieldSetter(field, set_playerName_1);
            field = type.GetField("level", flag);
            app.RegisterCLRFieldGetter(field, get_level_2);
            app.RegisterCLRFieldSetter(field, set_level_2);
            field = type.GetField("avatar", flag);
            app.RegisterCLRFieldGetter(field, get_avatar_3);
            app.RegisterCLRFieldSetter(field, set_avatar_3);
            field = type.GetField("avatarBorder", flag);
            app.RegisterCLRFieldGetter(field, get_avatarBorder_4);
            app.RegisterCLRFieldSetter(field, set_avatarBorder_4);
            field = type.GetField("avatarBorderRank", flag);
            app.RegisterCLRFieldGetter(field, get_avatarBorderRank_5);
            app.RegisterCLRFieldSetter(field, set_avatarBorderRank_5);
            field = type.GetField("titleId", flag);
            app.RegisterCLRFieldGetter(field, get_titleId_6);
            app.RegisterCLRFieldSetter(field, set_titleId_6);
            field = type.GetField("playerNameId", flag);
            app.RegisterCLRFieldGetter(field, get_playerNameId_7);
            app.RegisterCLRFieldSetter(field, set_playerNameId_7);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }



        static object get_playerId_0(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).playerId;
        }
        static void set_playerId_0(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).playerId = (System.String)v;
        }
        static object get_playerName_1(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).playerName;
        }
        static void set_playerName_1(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).playerName = (System.String)v;
        }
        static object get_level_2(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).level;
        }
        static void set_level_2(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).level = (System.Int32)v;
        }
        static object get_avatar_3(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).avatar;
        }
        static void set_avatar_3(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).avatar = (System.Int32)v;
        }
        static object get_avatarBorder_4(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).avatarBorder;
        }
        static void set_avatarBorder_4(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).avatarBorder = (System.Int32)v;
        }
        static object get_avatarBorderRank_5(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).avatarBorderRank;
        }
        static void set_avatarBorderRank_5(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).avatarBorderRank = (System.Int32)v;
        }
        static object get_titleId_6(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).titleId;
        }
        static void set_titleId_6(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).titleId = (System.Int32)v;
        }
        static object get_playerNameId_7(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).playerNameId;
        }
        static void set_playerNameId_7(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)o).playerNameId = (System.Int32)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
