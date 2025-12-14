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
    unsafe class Excel_PetBondConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetBondConfig);

            field = type.GetField("desc3", flag);
            app.RegisterCLRFieldGetter(field, get_desc3_0);
            app.RegisterCLRFieldSetter(field, set_desc3_0);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_1);
            app.RegisterCLRFieldSetter(field, set_id_1);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_2);
            app.RegisterCLRFieldSetter(field, set_desc_2);
            field = type.GetField("desc2", flag);
            app.RegisterCLRFieldGetter(field, get_desc2_3);
            app.RegisterCLRFieldSetter(field, set_desc2_3);


        }



        static object get_desc3_0(ref object o)
        {
            return ((Excel.PetBondConfig)o).desc3;
        }
        static void set_desc3_0(ref object o, object v)
        {
            ((Excel.PetBondConfig)o).desc3 = (System.Int32)v;
        }
        static object get_id_1(ref object o)
        {
            return ((Excel.PetBondConfig)o).id;
        }
        static void set_id_1(ref object o, object v)
        {
            ((Excel.PetBondConfig)o).id = (System.String)v;
        }
        static object get_desc_2(ref object o)
        {
            return ((Excel.PetBondConfig)o).desc;
        }
        static void set_desc_2(ref object o, object v)
        {
            ((Excel.PetBondConfig)o).desc = (System.Int32)v;
        }
        static object get_desc2_3(ref object o)
        {
            return ((Excel.PetBondConfig)o).desc2;
        }
        static void set_desc2_3(ref object o, object v)
        {
            ((Excel.PetBondConfig)o).desc2 = (System.Int32)v;
        }


    }
}
