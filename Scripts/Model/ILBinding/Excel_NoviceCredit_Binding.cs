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
    unsafe class Excel_NoviceCredit_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.NoviceCredit);

            field = type.GetField("points", flag);
            app.RegisterCLRFieldGetter(field, get_points_0);
            app.RegisterCLRFieldSetter(field, set_points_0);
            field = type.GetField("prefabskin", flag);
            app.RegisterCLRFieldGetter(field, get_prefabskin_1);
            app.RegisterCLRFieldSetter(field, set_prefabskin_1);
            field = type.GetField("award", flag);
            app.RegisterCLRFieldGetter(field, get_award_2);
            app.RegisterCLRFieldSetter(field, set_award_2);


        }



        static object get_points_0(ref object o)
        {
            return ((Excel.NoviceCredit)o).points;
        }
        static void set_points_0(ref object o, object v)
        {
            ((Excel.NoviceCredit)o).points = (System.Int32)v;
        }
        static object get_prefabskin_1(ref object o)
        {
            return ((Excel.NoviceCredit)o).prefabskin;
        }
        static void set_prefabskin_1(ref object o, object v)
        {
            ((Excel.NoviceCredit)o).prefabskin = (System.String)v;
        }
        static object get_award_2(ref object o)
        {
            return ((Excel.NoviceCredit)o).award;
        }
        static void set_award_2(ref object o, object v)
        {
            ((Excel.NoviceCredit)o).award = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
