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
    unsafe class Excel_PetGemConfigLeve_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetGemConfigLeve);

            field = type.GetField("uplvconsume", flag);
            app.RegisterCLRFieldGetter(field, get_uplvconsume_0);
            app.RegisterCLRFieldSetter(field, set_uplvconsume_0);
            field = type.GetField("gemsale", flag);
            app.RegisterCLRFieldGetter(field, get_gemsale_1);
            app.RegisterCLRFieldSetter(field, set_gemsale_1);


        }



        static object get_uplvconsume_0(ref object o)
        {
            return ((Excel.PetGemConfigLeve)o).uplvconsume;
        }
        static void set_uplvconsume_0(ref object o, object v)
        {
            ((Excel.PetGemConfigLeve)o).uplvconsume = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_gemsale_1(ref object o)
        {
            return ((Excel.PetGemConfigLeve)o).gemsale;
        }
        static void set_gemsale_1(ref object o, object v)
        {
            ((Excel.PetGemConfigLeve)o).gemsale = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
