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
    unsafe class Excel_DailyFirstRecharge_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.DailyFirstRecharge);

            field = type.GetField("extratimesday", flag);
            app.RegisterCLRFieldGetter(field, get_extratimesday_0);
            app.RegisterCLRFieldSetter(field, set_extratimesday_0);
            field = type.GetField("towerreward", flag);
            app.RegisterCLRFieldGetter(field, get_towerreward_1);
            app.RegisterCLRFieldSetter(field, set_towerreward_1);


        }



        static object get_extratimesday_0(ref object o)
        {
            return ((Excel.DailyFirstRecharge)o).extratimesday;
        }
        static void set_extratimesday_0(ref object o, object v)
        {
            ((Excel.DailyFirstRecharge)o).extratimesday = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_towerreward_1(ref object o)
        {
            return ((Excel.DailyFirstRecharge)o).towerreward;
        }
        static void set_towerreward_1(ref object o, object v)
        {
            ((Excel.DailyFirstRecharge)o).towerreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
