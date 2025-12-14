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
    unsafe class Excel_ActivityBossConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ActivityBossConfig);

            field = type.GetField("buyprice", flag);
            app.RegisterCLRFieldGetter(field, get_buyprice_0);
            app.RegisterCLRFieldSetter(field, set_buyprice_0);
            field = type.GetField("fightmakeid", flag);
            app.RegisterCLRFieldGetter(field, get_fightmakeid_1);
            app.RegisterCLRFieldSetter(field, set_fightmakeid_1);
            field = type.GetField("times", flag);
            app.RegisterCLRFieldGetter(field, get_times_2);
            app.RegisterCLRFieldSetter(field, set_times_2);
            field = type.GetField("unlocklevel", flag);
            app.RegisterCLRFieldGetter(field, get_unlocklevel_3);
            app.RegisterCLRFieldSetter(field, set_unlocklevel_3);


        }



        static object get_buyprice_0(ref object o)
        {
            return ((Excel.ActivityBossConfig)o).buyprice;
        }
        static void set_buyprice_0(ref object o, object v)
        {
            ((Excel.ActivityBossConfig)o).buyprice = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_fightmakeid_1(ref object o)
        {
            return ((Excel.ActivityBossConfig)o).fightmakeid;
        }
        static void set_fightmakeid_1(ref object o, object v)
        {
            ((Excel.ActivityBossConfig)o).fightmakeid = (System.Int32)v;
        }
        static object get_times_2(ref object o)
        {
            return ((Excel.ActivityBossConfig)o).times;
        }
        static void set_times_2(ref object o, object v)
        {
            ((Excel.ActivityBossConfig)o).times = (System.Int32)v;
        }
        static object get_unlocklevel_3(ref object o)
        {
            return ((Excel.ActivityBossConfig)o).unlocklevel;
        }
        static void set_unlocklevel_3(ref object o, object v)
        {
            ((Excel.ActivityBossConfig)o).unlocklevel = (System.Int32)v;
        }


    }
}
