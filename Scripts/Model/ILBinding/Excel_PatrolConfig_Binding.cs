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
    unsafe class Excel_PatrolConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PatrolConfig);

            field = type.GetField("challengeagain", flag);
            app.RegisterCLRFieldGetter(field, get_challengeagain_0);
            app.RegisterCLRFieldSetter(field, set_challengeagain_0);
            field = type.GetField("timeroll", flag);
            app.RegisterCLRFieldGetter(field, get_timeroll_1);
            app.RegisterCLRFieldSetter(field, set_timeroll_1);
            field = type.GetField("irritategreed", flag);
            app.RegisterCLRFieldGetter(field, get_irritategreed_2);
            app.RegisterCLRFieldSetter(field, set_irritategreed_2);
            field = type.GetField("reborntime", flag);
            app.RegisterCLRFieldGetter(field, get_reborntime_3);
            app.RegisterCLRFieldSetter(field, set_reborntime_3);
            field = type.GetField("patrolconsume", flag);
            app.RegisterCLRFieldGetter(field, get_patrolconsume_4);
            app.RegisterCLRFieldSetter(field, set_patrolconsume_4);
            field = type.GetField("explore1greed", flag);
            app.RegisterCLRFieldGetter(field, get_explore1greed_5);
            app.RegisterCLRFieldSetter(field, set_explore1greed_5);
            field = type.GetField("explore2greed", flag);
            app.RegisterCLRFieldGetter(field, get_explore2greed_6);
            app.RegisterCLRFieldSetter(field, set_explore2greed_6);
            field = type.GetField("explore3greed", flag);
            app.RegisterCLRFieldGetter(field, get_explore3greed_7);
            app.RegisterCLRFieldSetter(field, set_explore3greed_7);
            field = type.GetField("titles", flag);
            app.RegisterCLRFieldGetter(field, get_titles_8);
            app.RegisterCLRFieldSetter(field, set_titles_8);


        }



        static object get_challengeagain_0(ref object o)
        {
            return ((Excel.PatrolConfig)o).challengeagain;
        }
        static void set_challengeagain_0(ref object o, object v)
        {
            ((Excel.PatrolConfig)o).challengeagain = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_timeroll_1(ref object o)
        {
            return ((Excel.PatrolConfig)o).timeroll;
        }
        static void set_timeroll_1(ref object o, object v)
        {
            ((Excel.PatrolConfig)o).timeroll = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_irritategreed_2(ref object o)
        {
            return ((Excel.PatrolConfig)o).irritategreed;
        }
        static void set_irritategreed_2(ref object o, object v)
        {
            ((Excel.PatrolConfig)o).irritategreed = (System.Int32)v;
        }
        static object get_reborntime_3(ref object o)
        {
            return ((Excel.PatrolConfig)o).reborntime;
        }
        static void set_reborntime_3(ref object o, object v)
        {
            ((Excel.PatrolConfig)o).reborntime = (System.Int32)v;
        }
        static object get_patrolconsume_4(ref object o)
        {
            return ((Excel.PatrolConfig)o).patrolconsume;
        }
        static void set_patrolconsume_4(ref object o, object v)
        {
            ((Excel.PatrolConfig)o).patrolconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_explore1greed_5(ref object o)
        {
            return ((Excel.PatrolConfig)o).explore1greed;
        }
        static void set_explore1greed_5(ref object o, object v)
        {
            ((Excel.PatrolConfig)o).explore1greed = (System.Int32)v;
        }
        static object get_explore2greed_6(ref object o)
        {
            return ((Excel.PatrolConfig)o).explore2greed;
        }
        static void set_explore2greed_6(ref object o, object v)
        {
            ((Excel.PatrolConfig)o).explore2greed = (System.Int32)v;
        }
        static object get_explore3greed_7(ref object o)
        {
            return ((Excel.PatrolConfig)o).explore3greed;
        }
        static void set_explore3greed_7(ref object o, object v)
        {
            ((Excel.PatrolConfig)o).explore3greed = (System.Int32)v;
        }
        static object get_titles_8(ref object o)
        {
            return ((Excel.PatrolConfig)o).titles;
        }
        static void set_titles_8(ref object o, object v)
        {
            ((Excel.PatrolConfig)o).titles = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
