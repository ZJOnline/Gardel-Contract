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
    unsafe class FightLogic_Hotfix_Scripts_Data_LogicData_LogicPetData_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData);
            args = new Type[]{};
            method = type.GetMethod("HasBornSkill", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, HasBornSkill_0);

            field = type.GetField("petIndex", flag);
            app.RegisterCLRFieldGetter(field, get_petIndex_0);
            app.RegisterCLRFieldSetter(field, set_petIndex_0);
            field = type.GetField("petCfgId", flag);
            app.RegisterCLRFieldGetter(field, get_petCfgId_1);
            app.RegisterCLRFieldSetter(field, set_petCfgId_1);
            field = type.GetField("petLevel", flag);
            app.RegisterCLRFieldGetter(field, get_petLevel_2);
            app.RegisterCLRFieldSetter(field, set_petLevel_2);
            field = type.GetField("petRarity", flag);
            app.RegisterCLRFieldGetter(field, get_petRarity_3);
            app.RegisterCLRFieldSetter(field, set_petRarity_3);
            field = type.GetField("petEvolutionLvl", flag);
            app.RegisterCLRFieldGetter(field, get_petEvolutionLvl_4);
            app.RegisterCLRFieldSetter(field, set_petEvolutionLvl_4);
            field = type.GetField("petUpLvl", flag);
            app.RegisterCLRFieldGetter(field, get_petUpLvl_5);
            app.RegisterCLRFieldSetter(field, set_petUpLvl_5);
            field = type.GetField("ability", flag);
            app.RegisterCLRFieldGetter(field, get_ability_6);
            app.RegisterCLRFieldSetter(field, set_ability_6);
            field = type.GetField("initBuffList", flag);
            app.RegisterCLRFieldGetter(field, get_initBuffList_7);
            app.RegisterCLRFieldSetter(field, set_initBuffList_7);
            field = type.GetField("initCurHpRate", flag);
            app.RegisterCLRFieldGetter(field, get_initCurHpRate_8);
            app.RegisterCLRFieldSetter(field, set_initCurHpRate_8);
            field = type.GetField("petType", flag);
            app.RegisterCLRFieldGetter(field, get_petType_9);
            app.RegisterCLRFieldSetter(field, set_petType_9);
            field = type.GetField("initProValueDic", flag);
            app.RegisterCLRFieldGetter(field, get_initProValueDic_10);
            app.RegisterCLRFieldSetter(field, set_initProValueDic_10);
            field = type.GetField("initProPersentDic", flag);
            app.RegisterCLRFieldGetter(field, get_initProPersentDic_11);
            app.RegisterCLRFieldSetter(field, set_initProPersentDic_11);
            field = type.GetField("isBoss", flag);
            app.RegisterCLRFieldGetter(field, get_isBoss_12);
            app.RegisterCLRFieldSetter(field, set_isBoss_12);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_13);
            app.RegisterCLRFieldSetter(field, set_name_13);
            field = type.GetField("GemId", flag);
            app.RegisterCLRFieldGetter(field, get_GemId_14);
            app.RegisterCLRFieldSetter(field, set_GemId_14);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* HasBornSkill_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData instance_of_this_method = (FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)typeof(FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.HasBornSkill();

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }


        static object get_petIndex_0(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).petIndex;
        }
        static void set_petIndex_0(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).petIndex = (System.String)v;
        }
        static object get_petCfgId_1(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).petCfgId;
        }
        static void set_petCfgId_1(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).petCfgId = (System.Int32)v;
        }
        static object get_petLevel_2(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).petLevel;
        }
        static void set_petLevel_2(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).petLevel = (System.Int32)v;
        }
        static object get_petRarity_3(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).petRarity;
        }
        static void set_petRarity_3(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).petRarity = (System.Int32)v;
        }
        static object get_petEvolutionLvl_4(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).petEvolutionLvl;
        }
        static void set_petEvolutionLvl_4(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).petEvolutionLvl = (System.Int32)v;
        }
        static object get_petUpLvl_5(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).petUpLvl;
        }
        static void set_petUpLvl_5(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).petUpLvl = (System.Int32)v;
        }
        static object get_ability_6(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).ability;
        }
        static void set_ability_6(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).ability = (System.Int64)v;
        }
        static object get_initBuffList_7(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).initBuffList;
        }
        static void set_initBuffList_7(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).initBuffList = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_initCurHpRate_8(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).initCurHpRate;
        }
        static void set_initCurHpRate_8(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).initCurHpRate = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)v;
        }
        static object get_petType_9(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).petType;
        }
        static void set_petType_9(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).petType = (System.Int32)v;
        }
        static object get_initProValueDic_10(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).initProValueDic;
        }
        static void set_initProValueDic_10(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).initProValueDic = (System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)v;
        }
        static object get_initProPersentDic_11(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).initProPersentDic;
        }
        static void set_initProPersentDic_11(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).initProPersentDic = (System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)v;
        }
        static object get_isBoss_12(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).isBoss;
        }
        static void set_isBoss_12(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).isBoss = (System.Boolean)v;
        }
        static object get_name_13(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).name;
        }
        static void set_name_13(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).name = (System.Int32)v;
        }
        static object get_GemId_14(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).GemId;
        }
        static void set_GemId_14(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData)o).GemId = (System.String)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new FightLogic_Hotfix.Scripts.Data.LogicData.LogicPetData();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
