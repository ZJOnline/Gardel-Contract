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
    unsafe class Excel_MistWordMapElementsConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistWordMapElementsConfig);

            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_0);
            app.RegisterCLRFieldSetter(field, set_icon_0);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_1);
            app.RegisterCLRFieldSetter(field, set_name_1);
            field = type.GetField("desc_tips", flag);
            app.RegisterCLRFieldGetter(field, get_desc_tips_2);
            app.RegisterCLRFieldSetter(field, set_desc_tips_2);


        }



        static object get_icon_0(ref object o)
        {
            return ((Excel.MistWordMapElementsConfig)o).icon;
        }
        static void set_icon_0(ref object o, object v)
        {
            ((Excel.MistWordMapElementsConfig)o).icon = (System.String)v;
        }
        static object get_name_1(ref object o)
        {
            return ((Excel.MistWordMapElementsConfig)o).name;
        }
        static void set_name_1(ref object o, object v)
        {
            ((Excel.MistWordMapElementsConfig)o).name = (System.Int32)v;
        }
        static object get_desc_tips_2(ref object o)
        {
            return ((Excel.MistWordMapElementsConfig)o).desc_tips;
        }
        static void set_desc_tips_2(ref object o, object v)
        {
            ((Excel.MistWordMapElementsConfig)o).desc_tips = (System.Int32)v;
        }


    }
}
