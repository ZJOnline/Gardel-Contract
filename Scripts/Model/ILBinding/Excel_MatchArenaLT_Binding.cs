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
    unsafe class Excel_MatchArenaLT_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MatchArenaLT);

            field = type.GetField("winbuff", flag);
            app.RegisterCLRFieldGetter(field, get_winbuff_0);
            app.RegisterCLRFieldSetter(field, set_winbuff_0);
            field = type.GetField("missionlist", flag);
            app.RegisterCLRFieldGetter(field, get_missionlist_1);
            app.RegisterCLRFieldSetter(field, set_missionlist_1);


        }



        static object get_winbuff_0(ref object o)
        {
            return ((Excel.MatchArenaLT)o).winbuff;
        }
        static void set_winbuff_0(ref object o, object v)
        {
            ((Excel.MatchArenaLT)o).winbuff = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_missionlist_1(ref object o)
        {
            return ((Excel.MatchArenaLT)o).missionlist;
        }
        static void set_missionlist_1(ref object o, object v)
        {
            ((Excel.MatchArenaLT)o).missionlist = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
