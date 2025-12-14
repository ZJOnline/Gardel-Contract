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
    unsafe class Excel_TheWarTechConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TheWarTechConfig);

            field = type.GetField("needquality", flag);
            app.RegisterCLRFieldGetter(field, get_needquality_0);
            app.RegisterCLRFieldSetter(field, set_needquality_0);


        }



        static object get_needquality_0(ref object o)
        {
            return ((Excel.TheWarTechConfig)o).needquality;
        }
        static void set_needquality_0(ref object o, object v)
        {
            ((Excel.TheWarTechConfig)o).needquality = (System.Int32)v;
        }


    }
}
