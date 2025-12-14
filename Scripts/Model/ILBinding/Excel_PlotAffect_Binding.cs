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
    unsafe class Excel_PlotAffect_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PlotAffect);

            field = type.GetField("plotid", flag);
            app.RegisterCLRFieldGetter(field, get_plotid_0);
            app.RegisterCLRFieldSetter(field, set_plotid_0);
            field = type.GetField("newnodeid", flag);
            app.RegisterCLRFieldGetter(field, get_newnodeid_1);
            app.RegisterCLRFieldSetter(field, set_newnodeid_1);


        }



        static object get_plotid_0(ref object o)
        {
            return ((Excel.PlotAffect)o).plotid;
        }
        static void set_plotid_0(ref object o, object v)
        {
            ((Excel.PlotAffect)o).plotid = (System.Int32)v;
        }
        static object get_newnodeid_1(ref object o)
        {
            return ((Excel.PlotAffect)o).newnodeid;
        }
        static void set_newnodeid_1(ref object o, object v)
        {
            ((Excel.PlotAffect)o).newnodeid = (System.Int32)v;
        }


    }
}
