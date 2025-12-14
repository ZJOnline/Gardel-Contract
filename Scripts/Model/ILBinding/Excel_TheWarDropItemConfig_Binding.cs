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
    unsafe class Excel_TheWarDropItemConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TheWarDropItemConfig);

            field = type.GetField("dropdescrib", flag);
            app.RegisterCLRFieldGetter(field, get_dropdescrib_0);
            app.RegisterCLRFieldSetter(field, set_dropdescrib_0);


        }



        static object get_dropdescrib_0(ref object o)
        {
            return ((Excel.TheWarDropItemConfig)o).dropdescrib;
        }
        static void set_dropdescrib_0(ref object o, object v)
        {
            ((Excel.TheWarDropItemConfig)o).dropdescrib = (System.Int32)v;
        }


    }
}
