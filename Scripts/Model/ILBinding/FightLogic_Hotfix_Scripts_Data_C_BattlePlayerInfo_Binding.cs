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
    unsafe class FightLogic_Hotfix_Scripts_Data_C_BattlePlayerInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo);

            field = type.GetField("playerExtDataDict", flag);
            app.RegisterCLRFieldGetter(field, get_playerExtDataDict_0);
            app.RegisterCLRFieldSetter(field, set_playerExtDataDict_0);
            field = type.GetField("playerBaseInfo", flag);
            app.RegisterCLRFieldGetter(field, get_playerBaseInfo_1);
            app.RegisterCLRFieldSetter(field, set_playerBaseInfo_1);
            field = type.GetField("camp", flag);
            app.RegisterCLRFieldGetter(field, get_camp_2);
            app.RegisterCLRFieldSetter(field, set_camp_2);
            field = type.GetField("playerSkillList", flag);
            app.RegisterCLRFieldGetter(field, get_playerSkillList_3);
            app.RegisterCLRFieldSetter(field, set_playerSkillList_3);
            field = type.GetField("petList", flag);
            app.RegisterCLRFieldGetter(field, get_petList_4);
            app.RegisterCLRFieldSetter(field, set_petList_4);
            field = type.GetField("friendHelpPets", flag);
            app.RegisterCLRFieldGetter(field, get_friendHelpPets_5);
            app.RegisterCLRFieldSetter(field, set_friendHelpPets_5);
            field = type.GetField("isInternalAuto", flag);
            app.RegisterCLRFieldGetter(field, get_isInternalAuto_6);
            app.RegisterCLRFieldSetter(field, set_isInternalAuto_6);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }



        static object get_playerExtDataDict_0(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo)o).playerExtDataDict;
        }
        static void set_playerExtDataDict_0(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo)o).playerExtDataDict = (System.Collections.Generic.Dictionary<System.Int32, System.Int64>)v;
        }
        static object get_playerBaseInfo_1(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo)o).playerBaseInfo;
        }
        static void set_playerBaseInfo_1(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo)o).playerBaseInfo = (FightLogic_Hotfix.Scripts.Data.C_PlayerBaseInfo)v;
        }
        static object get_camp_2(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo)o).camp;
        }
        static void set_camp_2(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo)o).camp = (FightLogic_Hotfix.Scripts.Data.CampEnum)v;
        }
        static object get_playerSkillList_3(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo)o).playerSkillList;
        }
        static void set_playerSkillList_3(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo)o).playerSkillList = (System.Collections.Generic.List<FightLogic_Hotfix.Scripts.Skill.PetSkillData>)v;
        }
        static object get_petList_4(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo)o).petList;
        }
        static void set_petList_4(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo)o).petList = (System.Collections.Generic.List<FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData>)v;
        }
        static object get_friendHelpPets_5(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo)o).friendHelpPets;
        }
        static void set_friendHelpPets_5(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo)o).friendHelpPets = (System.Collections.Generic.List<FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData>)v;
        }
        static object get_isInternalAuto_6(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo)o).isInternalAuto;
        }
        static void set_isInternalAuto_6(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo)o).isInternalAuto = (System.Boolean)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new FightLogic_Hotfix.Scripts.Data.C_BattlePlayerInfo();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
