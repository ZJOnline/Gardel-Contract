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
    unsafe class Excel_ArenaConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ArenaConfig);

            field = type.GetField("challengeconsume", flag);
            app.RegisterCLRFieldGetter(field, get_challengeconsume_0);
            app.RegisterCLRFieldSetter(field, set_challengeconsume_0);
            field = type.GetField("rankrefrshtime", flag);
            app.RegisterCLRFieldGetter(field, get_rankrefrshtime_1);
            app.RegisterCLRFieldSetter(field, set_rankrefrshtime_1);
            field = type.GetField("dailyfreetimes", flag);
            app.RegisterCLRFieldGetter(field, get_dailyfreetimes_2);
            app.RegisterCLRFieldSetter(field, set_dailyfreetimes_2);
            field = type.GetField("challengemission", flag);
            app.RegisterCLRFieldGetter(field, get_challengemission_3);
            app.RegisterCLRFieldSetter(field, set_challengemission_3);
            field = type.GetField("dailymission", flag);
            app.RegisterCLRFieldGetter(field, get_dailymission_4);
            app.RegisterCLRFieldSetter(field, set_dailymission_4);
            field = type.GetField("ticketprice", flag);
            app.RegisterCLRFieldGetter(field, get_ticketprice_5);
            app.RegisterCLRFieldSetter(field, set_ticketprice_5);


        }



        static object get_challengeconsume_0(ref object o)
        {
            return ((Excel.ArenaConfig)o).challengeconsume;
        }
        static void set_challengeconsume_0(ref object o, object v)
        {
            ((Excel.ArenaConfig)o).challengeconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_rankrefrshtime_1(ref object o)
        {
            return ((Excel.ArenaConfig)o).rankrefrshtime;
        }
        static void set_rankrefrshtime_1(ref object o, object v)
        {
            ((Excel.ArenaConfig)o).rankrefrshtime = (System.Int32)v;
        }
        static object get_dailyfreetimes_2(ref object o)
        {
            return ((Excel.ArenaConfig)o).dailyfreetimes;
        }
        static void set_dailyfreetimes_2(ref object o, object v)
        {
            ((Excel.ArenaConfig)o).dailyfreetimes = (System.Int32)v;
        }
        static object get_challengemission_3(ref object o)
        {
            return ((Excel.ArenaConfig)o).challengemission;
        }
        static void set_challengemission_3(ref object o, object v)
        {
            ((Excel.ArenaConfig)o).challengemission = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_dailymission_4(ref object o)
        {
            return ((Excel.ArenaConfig)o).dailymission;
        }
        static void set_dailymission_4(ref object o, object v)
        {
            ((Excel.ArenaConfig)o).dailymission = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_ticketprice_5(ref object o)
        {
            return ((Excel.ArenaConfig)o).ticketprice;
        }
        static void set_ticketprice_5(ref object o, object v)
        {
            ((Excel.ArenaConfig)o).ticketprice = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
