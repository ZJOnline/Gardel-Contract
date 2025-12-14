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
    unsafe class Excel_StoneRiftEffect_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.StoneRiftEffect);

            field = type.GetField("res", flag);
            app.RegisterCLRFieldGetter(field, get_res_0);
            app.RegisterCLRFieldSetter(field, set_res_0);
            field = type.GetField("pos", flag);
            app.RegisterCLRFieldGetter(field, get_pos_1);
            app.RegisterCLRFieldSetter(field, set_pos_1);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_2);
            app.RegisterCLRFieldSetter(field, set_id_2);
            field = type.GetField("level", flag);
            app.RegisterCLRFieldGetter(field, get_level_3);
            app.RegisterCLRFieldSetter(field, set_level_3);


        }



        static object get_res_0(ref object o)
        {
            return ((Excel.StoneRiftEffect)o).res;
        }
        static void set_res_0(ref object o, object v)
        {
            ((Excel.StoneRiftEffect)o).res = (System.String)v;
        }
        static object get_pos_1(ref object o)
        {
            return ((Excel.StoneRiftEffect)o).pos;
        }
        static void set_pos_1(ref object o, object v)
        {
            ((Excel.StoneRiftEffect)o).pos = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_id_2(ref object o)
        {
            return ((Excel.StoneRiftEffect)o).id;
        }
        static void set_id_2(ref object o, object v)
        {
            ((Excel.StoneRiftEffect)o).id = (System.Int32)v;
        }
        static object get_level_3(ref object o)
        {
            return ((Excel.StoneRiftEffect)o).level;
        }
        static void set_level_3(ref object o, object v)
        {
            ((Excel.StoneRiftEffect)o).level = (System.Int32)v;
        }


    }
}
