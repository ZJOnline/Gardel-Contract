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
    unsafe class Excel_PetGemNameIconConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetGemNameIconConfig);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_1);
            app.RegisterCLRFieldSetter(field, set_icon_1);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_2);
            app.RegisterCLRFieldSetter(field, set_desc_2);
            field = type.GetField("universalicon", flag);
            app.RegisterCLRFieldGetter(field, get_universalicon_3);
            app.RegisterCLRFieldSetter(field, set_universalicon_3);
            field = type.GetField("universalname", flag);
            app.RegisterCLRFieldGetter(field, get_universalname_4);
            app.RegisterCLRFieldSetter(field, set_universalname_4);
            field = type.GetField("universaldesc", flag);
            app.RegisterCLRFieldGetter(field, get_universaldesc_5);
            app.RegisterCLRFieldSetter(field, set_universaldesc_5);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.PetGemNameIconConfig)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.PetGemNameIconConfig)o).name = (System.Int32)v;
        }
        static object get_icon_1(ref object o)
        {
            return ((Excel.PetGemNameIconConfig)o).icon;
        }
        static void set_icon_1(ref object o, object v)
        {
            ((Excel.PetGemNameIconConfig)o).icon = (System.String)v;
        }
        static object get_desc_2(ref object o)
        {
            return ((Excel.PetGemNameIconConfig)o).desc;
        }
        static void set_desc_2(ref object o, object v)
        {
            ((Excel.PetGemNameIconConfig)o).desc = (System.Int32)v;
        }
        static object get_universalicon_3(ref object o)
        {
            return ((Excel.PetGemNameIconConfig)o).universalicon;
        }
        static void set_universalicon_3(ref object o, object v)
        {
            ((Excel.PetGemNameIconConfig)o).universalicon = (System.String)v;
        }
        static object get_universalname_4(ref object o)
        {
            return ((Excel.PetGemNameIconConfig)o).universalname;
        }
        static void set_universalname_4(ref object o, object v)
        {
            ((Excel.PetGemNameIconConfig)o).universalname = (System.Int32)v;
        }
        static object get_universaldesc_5(ref object o)
        {
            return ((Excel.PetGemNameIconConfig)o).universaldesc;
        }
        static void set_universaldesc_5(ref object o, object v)
        {
            ((Excel.PetGemNameIconConfig)o).universaldesc = (System.Int32)v;
        }


    }
}
