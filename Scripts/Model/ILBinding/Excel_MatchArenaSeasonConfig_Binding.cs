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
    unsafe class Excel_MatchArenaSeasonConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MatchArenaSeasonConfig);

            field = type.GetField("endtime", flag);
            app.RegisterCLRFieldGetter(field, get_endtime_0);
            app.RegisterCLRFieldSetter(field, set_endtime_0);
            field = type.GetField("crossrankingrewards", flag);
            app.RegisterCLRFieldGetter(field, get_crossrankingrewards_1);
            app.RegisterCLRFieldSetter(field, set_crossrankingrewards_1);
            field = type.GetField("limitrewardeffect", flag);
            app.RegisterCLRFieldGetter(field, get_limitrewardeffect_2);
            app.RegisterCLRFieldSetter(field, set_limitrewardeffect_2);
            field = type.GetField("limitrewardname", flag);
            app.RegisterCLRFieldGetter(field, get_limitrewardname_3);
            app.RegisterCLRFieldSetter(field, set_limitrewardname_3);


        }



        static object get_endtime_0(ref object o)
        {
            return ((Excel.MatchArenaSeasonConfig)o).endtime;
        }
        static void set_endtime_0(ref object o, object v)
        {
            ((Excel.MatchArenaSeasonConfig)o).endtime = (System.String)v;
        }
        static object get_crossrankingrewards_1(ref object o)
        {
            return ((Excel.MatchArenaSeasonConfig)o).crossrankingrewards;
        }
        static void set_crossrankingrewards_1(ref object o, object v)
        {
            ((Excel.MatchArenaSeasonConfig)o).crossrankingrewards = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_limitrewardeffect_2(ref object o)
        {
            return ((Excel.MatchArenaSeasonConfig)o).limitrewardeffect;
        }
        static void set_limitrewardeffect_2(ref object o, object v)
        {
            ((Excel.MatchArenaSeasonConfig)o).limitrewardeffect = (System.String)v;
        }
        static object get_limitrewardname_3(ref object o)
        {
            return ((Excel.MatchArenaSeasonConfig)o).limitrewardname;
        }
        static void set_limitrewardname_3(ref object o, object v)
        {
            ((Excel.MatchArenaSeasonConfig)o).limitrewardname = (System.String)v;
        }


    }
}
