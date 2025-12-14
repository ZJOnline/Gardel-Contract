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
    unsafe class Excel_TheWarGridStationConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TheWarGridStationConfig);

            field = type.GetField("buffplusparam", flag);
            app.RegisterCLRFieldGetter(field, get_buffplusparam_0);
            app.RegisterCLRFieldSetter(field, set_buffplusparam_0);
            field = type.GetField("buffdescrib", flag);
            app.RegisterCLRFieldGetter(field, get_buffdescrib_1);
            app.RegisterCLRFieldSetter(field, set_buffdescrib_1);
            field = type.GetField("racebuffplusparam", flag);
            app.RegisterCLRFieldGetter(field, get_racebuffplusparam_2);
            app.RegisterCLRFieldSetter(field, set_racebuffplusparam_2);


        }



        static object get_buffplusparam_0(ref object o)
        {
            return ((Excel.TheWarGridStationConfig)o).buffplusparam;
        }
        static void set_buffplusparam_0(ref object o, object v)
        {
            ((Excel.TheWarGridStationConfig)o).buffplusparam = (System.Int32)v;
        }
        static object get_buffdescrib_1(ref object o)
        {
            return ((Excel.TheWarGridStationConfig)o).buffdescrib;
        }
        static void set_buffdescrib_1(ref object o, object v)
        {
            ((Excel.TheWarGridStationConfig)o).buffdescrib = (System.Int32)v;
        }
        static object get_racebuffplusparam_2(ref object o)
        {
            return ((Excel.TheWarGridStationConfig)o).racebuffplusparam;
        }
        static void set_racebuffplusparam_2(ref object o, object v)
        {
            ((Excel.TheWarGridStationConfig)o).racebuffplusparam = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
