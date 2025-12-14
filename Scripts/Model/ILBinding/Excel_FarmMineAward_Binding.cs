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
    unsafe class Excel_FarmMineAward_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.FarmMineAward);

            field = type.GetField("petadd", flag);
            app.RegisterCLRFieldGetter(field, get_petadd_0);
            app.RegisterCLRFieldSetter(field, set_petadd_0);
            field = type.GetField("petid", flag);
            app.RegisterCLRFieldGetter(field, get_petid_1);
            app.RegisterCLRFieldSetter(field, set_petid_1);
            field = type.GetField("quality", flag);
            app.RegisterCLRFieldGetter(field, get_quality_2);
            app.RegisterCLRFieldSetter(field, set_quality_2);
            field = type.GetField("minetype", flag);
            app.RegisterCLRFieldGetter(field, get_minetype_3);
            app.RegisterCLRFieldSetter(field, set_minetype_3);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_4);
            app.RegisterCLRFieldSetter(field, set_reward_4);


        }



        static object get_petadd_0(ref object o)
        {
            return ((Excel.FarmMineAward)o).petadd;
        }
        static void set_petadd_0(ref object o, object v)
        {
            ((Excel.FarmMineAward)o).petadd = (System.Int32)v;
        }
        static object get_petid_1(ref object o)
        {
            return ((Excel.FarmMineAward)o).petid;
        }
        static void set_petid_1(ref object o, object v)
        {
            ((Excel.FarmMineAward)o).petid = (System.Int32)v;
        }
        static object get_quality_2(ref object o)
        {
            return ((Excel.FarmMineAward)o).quality;
        }
        static void set_quality_2(ref object o, object v)
        {
            ((Excel.FarmMineAward)o).quality = (System.Int32)v;
        }
        static object get_minetype_3(ref object o)
        {
            return ((Excel.FarmMineAward)o).minetype;
        }
        static void set_minetype_3(ref object o, object v)
        {
            ((Excel.FarmMineAward)o).minetype = (System.Int32)v;
        }
        static object get_reward_4(ref object o)
        {
            return ((Excel.FarmMineAward)o).reward;
        }
        static void set_reward_4(ref object o, object v)
        {
            ((Excel.FarmMineAward)o).reward = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
