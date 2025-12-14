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
    unsafe class Assets_Scripts_Hotfix_GameDocument_Fight_FightLogic_Hotfix_Data_LogicData_LogicLiveData_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData.LogicLiveData);

            field = type.GetField("skillList", flag);
            app.RegisterCLRFieldGetter(field, get_skillList_0);
            app.RegisterCLRFieldSetter(field, set_skillList_0);
            field = type.GetField("spineCfgId", flag);
            app.RegisterCLRFieldGetter(field, get_spineCfgId_1);
            app.RegisterCLRFieldSetter(field, set_spineCfgId_1);
            field = type.GetField("property", flag);
            app.RegisterCLRFieldGetter(field, get_property_2);
            app.RegisterCLRFieldSetter(field, set_property_2);
            field = type.GetField("pos", flag);
            app.RegisterCLRFieldGetter(field, get_pos_3);
            app.RegisterCLRFieldSetter(field, set_pos_3);
            field = type.GetField("curHp", flag);
            app.RegisterCLRFieldGetter(field, get_curHp_4);
            app.RegisterCLRFieldSetter(field, set_curHp_4);


        }



        static object get_skillList_0(ref object o)
        {
            return ((Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData.LogicLiveData)o).skillList;
        }
        static void set_skillList_0(ref object o, object v)
        {
            ((Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData.LogicLiveData)o).skillList = (System.Collections.Generic.List<FightLogic_Hotfix.Scripts.Skill.PetSkillData>)v;
        }
        static object get_spineCfgId_1(ref object o)
        {
            return ((Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData.LogicLiveData)o).spineCfgId;
        }
        static void set_spineCfgId_1(ref object o, object v)
        {
            ((Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData.LogicLiveData)o).spineCfgId = (System.Int32)v;
        }
        static object get_property_2(ref object o)
        {
            return ((Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData.LogicLiveData)o).property;
        }
        static void set_property_2(ref object o, object v)
        {
            ((Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData.LogicLiveData)o).property = (System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)v;
        }
        static object get_pos_3(ref object o)
        {
            return ((Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData.LogicLiveData)o).pos;
        }
        static void set_pos_3(ref object o, object v)
        {
            ((Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData.LogicLiveData)o).pos = (FightLogic_Model.Scripts.Core.Math.FixedPoint.FixVector3)v;
        }
        static object get_curHp_4(ref object o)
        {
            return ((Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData.LogicLiveData)o).curHp;
        }
        static void set_curHp_4(ref object o, object v)
        {
            ((Assets.Scripts.Hotfix.GameDocument.Fight.FightLogic_Hotfix.Data.LogicData.LogicLiveData)o).curHp = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)v;
        }


    }
}
