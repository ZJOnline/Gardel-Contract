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
    unsafe class Excel_TheWarItemConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TheWarItemConfig);

            field = type.GetField("quality", flag);
            app.RegisterCLRFieldGetter(field, get_quality_0);
            app.RegisterCLRFieldSetter(field, set_quality_0);
            field = type.GetField("price", flag);
            app.RegisterCLRFieldGetter(field, get_price_1);
            app.RegisterCLRFieldSetter(field, set_price_1);
            field = type.GetField("composite", flag);
            app.RegisterCLRFieldGetter(field, get_composite_2);
            app.RegisterCLRFieldSetter(field, set_composite_2);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_3);
            app.RegisterCLRFieldSetter(field, set_icon_3);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_4);
            app.RegisterCLRFieldSetter(field, set_name_4);


        }



        static object get_quality_0(ref object o)
        {
            return ((Excel.TheWarItemConfig)o).quality;
        }
        static void set_quality_0(ref object o, object v)
        {
            ((Excel.TheWarItemConfig)o).quality = (System.Int32)v;
        }
        static object get_price_1(ref object o)
        {
            return ((Excel.TheWarItemConfig)o).price;
        }
        static void set_price_1(ref object o, object v)
        {
            ((Excel.TheWarItemConfig)o).price = (System.Int32)v;
        }
        static object get_composite_2(ref object o)
        {
            return ((Excel.TheWarItemConfig)o).composite;
        }
        static void set_composite_2(ref object o, object v)
        {
            ((Excel.TheWarItemConfig)o).composite = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_icon_3(ref object o)
        {
            return ((Excel.TheWarItemConfig)o).icon;
        }
        static void set_icon_3(ref object o, object v)
        {
            ((Excel.TheWarItemConfig)o).icon = (System.String)v;
        }
        static object get_name_4(ref object o)
        {
            return ((Excel.TheWarItemConfig)o).name;
        }
        static void set_name_4(ref object o, object v)
        {
            ((Excel.TheWarItemConfig)o).name = (System.Int32)v;
        }


    }
}
