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
    unsafe class Excel_StoneRiftMap_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.StoneRiftMap);

            field = type.GetField("worldname", flag);
            app.RegisterCLRFieldGetter(field, get_worldname_0);
            app.RegisterCLRFieldSetter(field, set_worldname_0);
            field = type.GetField("worldpos", flag);
            app.RegisterCLRFieldGetter(field, get_worldpos_1);
            app.RegisterCLRFieldSetter(field, set_worldpos_1);
            field = type.GetField("selfpos", flag);
            app.RegisterCLRFieldGetter(field, get_selfpos_2);
            app.RegisterCLRFieldSetter(field, set_selfpos_2);


        }



        static object get_worldname_0(ref object o)
        {
            return ((Excel.StoneRiftMap)o).worldname;
        }
        static void set_worldname_0(ref object o, object v)
        {
            ((Excel.StoneRiftMap)o).worldname = (System.Int32)v;
        }
        static object get_worldpos_1(ref object o)
        {
            return ((Excel.StoneRiftMap)o).worldpos;
        }
        static void set_worldpos_1(ref object o, object v)
        {
            ((Excel.StoneRiftMap)o).worldpos = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_selfpos_2(ref object o)
        {
            return ((Excel.StoneRiftMap)o).selfpos;
        }
        static void set_selfpos_2(ref object o, object v)
        {
            ((Excel.StoneRiftMap)o).selfpos = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
