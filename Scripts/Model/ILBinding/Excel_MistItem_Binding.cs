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
    unsafe class Excel_MistItem_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistItem);

            field = type.GetField("itemname", flag);
            app.RegisterCLRFieldGetter(field, get_itemname_0);
            app.RegisterCLRFieldSetter(field, set_itemname_0);
            field = type.GetField("quality", flag);
            app.RegisterCLRFieldGetter(field, get_quality_1);
            app.RegisterCLRFieldSetter(field, set_quality_1);
            field = type.GetField("itemdes", flag);
            app.RegisterCLRFieldGetter(field, get_itemdes_2);
            app.RegisterCLRFieldSetter(field, set_itemdes_2);
            field = type.GetField("iconres", flag);
            app.RegisterCLRFieldGetter(field, get_iconres_3);
            app.RegisterCLRFieldSetter(field, set_iconres_3);
            field = type.GetField("itemprice", flag);
            app.RegisterCLRFieldGetter(field, get_itemprice_4);
            app.RegisterCLRFieldSetter(field, set_itemprice_4);


        }



        static object get_itemname_0(ref object o)
        {
            return ((Excel.MistItem)o).itemname;
        }
        static void set_itemname_0(ref object o, object v)
        {
            ((Excel.MistItem)o).itemname = (System.Int32)v;
        }
        static object get_quality_1(ref object o)
        {
            return ((Excel.MistItem)o).quality;
        }
        static void set_quality_1(ref object o, object v)
        {
            ((Excel.MistItem)o).quality = (System.Int32)v;
        }
        static object get_itemdes_2(ref object o)
        {
            return ((Excel.MistItem)o).itemdes;
        }
        static void set_itemdes_2(ref object o, object v)
        {
            ((Excel.MistItem)o).itemdes = (System.Int32)v;
        }
        static object get_iconres_3(ref object o)
        {
            return ((Excel.MistItem)o).iconres;
        }
        static void set_iconres_3(ref object o, object v)
        {
            ((Excel.MistItem)o).iconres = (System.String)v;
        }
        static object get_itemprice_4(ref object o)
        {
            return ((Excel.MistItem)o).itemprice;
        }
        static void set_itemprice_4(ref object o, object v)
        {
            ((Excel.MistItem)o).itemprice = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
