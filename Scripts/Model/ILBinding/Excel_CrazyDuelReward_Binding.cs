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
    unsafe class Excel_CrazyDuelReward_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrazyDuelReward);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("lowerlimit", flag);
            app.RegisterCLRFieldGetter(field, get_lowerlimit_1);
            app.RegisterCLRFieldSetter(field, set_lowerlimit_1);
            field = type.GetField("upperlimit", flag);
            app.RegisterCLRFieldGetter(field, get_upperlimit_2);
            app.RegisterCLRFieldSetter(field, set_upperlimit_2);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_3);
            app.RegisterCLRFieldSetter(field, set_reward_3);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.CrazyDuelReward)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.CrazyDuelReward)o).id = (System.Int32)v;
        }
        static object get_lowerlimit_1(ref object o)
        {
            return ((Excel.CrazyDuelReward)o).lowerlimit;
        }
        static void set_lowerlimit_1(ref object o, object v)
        {
            ((Excel.CrazyDuelReward)o).lowerlimit = (System.Int32)v;
        }
        static object get_upperlimit_2(ref object o)
        {
            return ((Excel.CrazyDuelReward)o).upperlimit;
        }
        static void set_upperlimit_2(ref object o, object v)
        {
            ((Excel.CrazyDuelReward)o).upperlimit = (System.Int32)v;
        }
        static object get_reward_3(ref object o)
        {
            return ((Excel.CrazyDuelReward)o).reward;
        }
        static void set_reward_3(ref object o, object v)
        {
            ((Excel.CrazyDuelReward)o).reward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
