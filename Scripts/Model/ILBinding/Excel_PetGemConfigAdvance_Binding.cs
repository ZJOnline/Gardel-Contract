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
    unsafe class Excel_PetGemConfigAdvance_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetGemConfigAdvance);

            field = type.GetField("advancegemconsume", flag);
            app.RegisterCLRFieldGetter(field, get_advancegemconsume_0);
            app.RegisterCLRFieldSetter(field, set_advancegemconsume_0);
            field = type.GetField("advancesourceconsume", flag);
            app.RegisterCLRFieldGetter(field, get_advancesourceconsume_1);
            app.RegisterCLRFieldSetter(field, set_advancesourceconsume_1);
            field = type.GetField("advanceproperties", flag);
            app.RegisterCLRFieldGetter(field, get_advanceproperties_2);
            app.RegisterCLRFieldSetter(field, set_advanceproperties_2);
            field = type.GetField("gemsale", flag);
            app.RegisterCLRFieldGetter(field, get_gemsale_3);
            app.RegisterCLRFieldSetter(field, set_gemsale_3);
            field = type.GetField("gemsaleconsume", flag);
            app.RegisterCLRFieldGetter(field, get_gemsaleconsume_4);
            app.RegisterCLRFieldSetter(field, set_gemsaleconsume_4);


        }



        static object get_advancegemconsume_0(ref object o)
        {
            return ((Excel.PetGemConfigAdvance)o).advancegemconsume;
        }
        static void set_advancegemconsume_0(ref object o, object v)
        {
            ((Excel.PetGemConfigAdvance)o).advancegemconsume = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_advancesourceconsume_1(ref object o)
        {
            return ((Excel.PetGemConfigAdvance)o).advancesourceconsume;
        }
        static void set_advancesourceconsume_1(ref object o, object v)
        {
            ((Excel.PetGemConfigAdvance)o).advancesourceconsume = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_advanceproperties_2(ref object o)
        {
            return ((Excel.PetGemConfigAdvance)o).advanceproperties;
        }
        static void set_advanceproperties_2(ref object o, object v)
        {
            ((Excel.PetGemConfigAdvance)o).advanceproperties = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_gemsale_3(ref object o)
        {
            return ((Excel.PetGemConfigAdvance)o).gemsale;
        }
        static void set_gemsale_3(ref object o, object v)
        {
            ((Excel.PetGemConfigAdvance)o).gemsale = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_gemsaleconsume_4(ref object o)
        {
            return ((Excel.PetGemConfigAdvance)o).gemsaleconsume;
        }
        static void set_gemsaleconsume_4(ref object o, object v)
        {
            ((Excel.PetGemConfigAdvance)o).gemsaleconsume = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
