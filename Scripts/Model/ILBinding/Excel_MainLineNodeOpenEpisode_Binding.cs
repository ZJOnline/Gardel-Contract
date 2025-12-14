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
    unsafe class Excel_MainLineNodeOpenEpisode_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MainLineNodeOpenEpisode);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("episodeid", flag);
            app.RegisterCLRFieldGetter(field, get_episodeid_1);
            app.RegisterCLRFieldSetter(field, set_episodeid_1);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.MainLineNodeOpenEpisode)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.MainLineNodeOpenEpisode)o).id = (System.Int32)v;
        }
        static object get_episodeid_1(ref object o)
        {
            return ((Excel.MainLineNodeOpenEpisode)o).episodeid;
        }
        static void set_episodeid_1(ref object o, object v)
        {
            ((Excel.MainLineNodeOpenEpisode)o).episodeid = (System.Int32)v;
        }


    }
}
