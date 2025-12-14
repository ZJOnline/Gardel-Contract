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
    unsafe class FightLogic_Hotfix_Scripts_Data_LogicData_LogicDataBase_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.Data.LogicData.LogicDataBase);

            field = type.GetField("camp", flag);
            app.RegisterCLRFieldGetter(field, get_camp_0);
            app.RegisterCLRFieldSetter(field, set_camp_0);


        }



        static object get_camp_0(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicDataBase)o).camp;
        }
        static void set_camp_0(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.LogicData.LogicDataBase)o).camp = (FightLogic_Hotfix.Scripts.Data.CampEnum)v;
        }


    }
}
