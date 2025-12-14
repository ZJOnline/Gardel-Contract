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
    unsafe class Excel_MainLineEpisodeConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MainLineEpisodeConfig);

            field = type.GetField("nodebgres", flag);
            app.RegisterCLRFieldGetter(field, get_nodebgres_0);
            app.RegisterCLRFieldSetter(field, set_nodebgres_0);
            field = type.GetField("episondenodeid", flag);
            app.RegisterCLRFieldGetter(field, get_episondenodeid_1);
            app.RegisterCLRFieldSetter(field, set_episondenodeid_1);
            field = type.GetField("res", flag);
            app.RegisterCLRFieldGetter(field, get_res_2);
            app.RegisterCLRFieldSetter(field, set_res_2);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_3);
            app.RegisterCLRFieldSetter(field, set_name_3);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_4);
            app.RegisterCLRFieldSetter(field, set_desc_4);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_5);
            app.RegisterCLRFieldSetter(field, set_id_5);


        }



        static object get_nodebgres_0(ref object o)
        {
            return ((Excel.MainLineEpisodeConfig)o).nodebgres;
        }
        static void set_nodebgres_0(ref object o, object v)
        {
            ((Excel.MainLineEpisodeConfig)o).nodebgres = (System.String)v;
        }
        static object get_episondenodeid_1(ref object o)
        {
            return ((Excel.MainLineEpisodeConfig)o).episondenodeid;
        }
        static void set_episondenodeid_1(ref object o, object v)
        {
            ((Excel.MainLineEpisodeConfig)o).episondenodeid = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_res_2(ref object o)
        {
            return ((Excel.MainLineEpisodeConfig)o).res;
        }
        static void set_res_2(ref object o, object v)
        {
            ((Excel.MainLineEpisodeConfig)o).res = (System.String)v;
        }
        static object get_name_3(ref object o)
        {
            return ((Excel.MainLineEpisodeConfig)o).name;
        }
        static void set_name_3(ref object o, object v)
        {
            ((Excel.MainLineEpisodeConfig)o).name = (System.Int32)v;
        }
        static object get_desc_4(ref object o)
        {
            return ((Excel.MainLineEpisodeConfig)o).desc;
        }
        static void set_desc_4(ref object o, object v)
        {
            ((Excel.MainLineEpisodeConfig)o).desc = (System.Int32)v;
        }
        static object get_id_5(ref object o)
        {
            return ((Excel.MainLineEpisodeConfig)o).id;
        }
        static void set_id_5(ref object o, object v)
        {
            ((Excel.MainLineEpisodeConfig)o).id = (System.Int32)v;
        }


    }
}
