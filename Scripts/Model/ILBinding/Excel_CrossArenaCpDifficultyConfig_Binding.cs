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
    unsafe class Excel_CrossArenaCpDifficultyConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrossArenaCpDifficultyConfig);

            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_0);
            app.RegisterCLRFieldSetter(field, set_icon_0);


        }



        static object get_icon_0(ref object o)
        {
            return ((Excel.CrossArenaCpDifficultyConfig)o).icon;
        }
        static void set_icon_0(ref object o, object v)
        {
            ((Excel.CrossArenaCpDifficultyConfig)o).icon = (System.String)v;
        }


    }
}
