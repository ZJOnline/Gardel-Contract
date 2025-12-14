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
    unsafe class Excel_CpTeamLvCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CpTeamLvCfg);

            field = type.GetField("levell", flag);
            app.RegisterCLRFieldGetter(field, get_levell_0);
            app.RegisterCLRFieldSetter(field, set_levell_0);
            field = type.GetField("levelh", flag);
            app.RegisterCLRFieldGetter(field, get_levelh_1);
            app.RegisterCLRFieldSetter(field, set_levelh_1);


        }



        static object get_levell_0(ref object o)
        {
            return ((Excel.CpTeamLvCfg)o).levell;
        }
        static void set_levell_0(ref object o, object v)
        {
            ((Excel.CpTeamLvCfg)o).levell = (System.Int32)v;
        }
        static object get_levelh_1(ref object o)
        {
            return ((Excel.CpTeamLvCfg)o).levelh;
        }
        static void set_levelh_1(ref object o, object v)
        {
            ((Excel.CpTeamLvCfg)o).levelh = (System.Int32)v;
        }


    }
}
