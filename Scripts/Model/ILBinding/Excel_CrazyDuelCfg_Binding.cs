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
    unsafe class Excel_CrazyDuelCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrazyDuelCfg);

            field = type.GetField("refreshunlockgradelv", flag);
            app.RegisterCLRFieldGetter(field, get_refreshunlockgradelv_0);
            app.RegisterCLRFieldSetter(field, set_refreshunlockgradelv_0);
            field = type.GetField("buffpool", flag);
            app.RegisterCLRFieldGetter(field, get_buffpool_1);
            app.RegisterCLRFieldSetter(field, set_buffpool_1);
            field = type.GetField("floorbuffsize", flag);
            app.RegisterCLRFieldGetter(field, get_floorbuffsize_2);
            app.RegisterCLRFieldSetter(field, set_floorbuffsize_2);


        }



        static object get_refreshunlockgradelv_0(ref object o)
        {
            return ((Excel.CrazyDuelCfg)o).refreshunlockgradelv;
        }
        static void set_refreshunlockgradelv_0(ref object o, object v)
        {
            ((Excel.CrazyDuelCfg)o).refreshunlockgradelv = (System.Int32)v;
        }
        static object get_buffpool_1(ref object o)
        {
            return ((Excel.CrazyDuelCfg)o).buffpool;
        }
        static void set_buffpool_1(ref object o, object v)
        {
            ((Excel.CrazyDuelCfg)o).buffpool = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_floorbuffsize_2(ref object o)
        {
            return ((Excel.CrazyDuelCfg)o).floorbuffsize;
        }
        static void set_floorbuffsize_2(ref object o, object v)
        {
            ((Excel.CrazyDuelCfg)o).floorbuffsize = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
