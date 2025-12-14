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
    unsafe class Excel_PetCoreConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetCoreConfig);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("drawcardratetip", flag);
            app.RegisterCLRFieldGetter(field, get_drawcardratetip_1);
            app.RegisterCLRFieldSetter(field, set_drawcardratetip_1);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_2);
            app.RegisterCLRFieldSetter(field, set_id_2);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.PetCoreConfig)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.PetCoreConfig)o).name = (System.Int32)v;
        }
        static object get_drawcardratetip_1(ref object o)
        {
            return ((Excel.PetCoreConfig)o).drawcardratetip;
        }
        static void set_drawcardratetip_1(ref object o, object v)
        {
            ((Excel.PetCoreConfig)o).drawcardratetip = (System.Int32)v;
        }
        static object get_id_2(ref object o)
        {
            return ((Excel.PetCoreConfig)o).id;
        }
        static void set_id_2(ref object o, object v)
        {
            ((Excel.PetCoreConfig)o).id = (System.Int32)v;
        }


    }
}
