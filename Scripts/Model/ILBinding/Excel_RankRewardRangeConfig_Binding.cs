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
    unsafe class Excel_RankRewardRangeConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.RankRewardRangeConfig);

            field = type.GetField("rangemax", flag);
            app.RegisterCLRFieldGetter(field, get_rangemax_0);
            app.RegisterCLRFieldSetter(field, set_rangemax_0);
            field = type.GetField("rangemin", flag);
            app.RegisterCLRFieldGetter(field, get_rangemin_1);
            app.RegisterCLRFieldSetter(field, set_rangemin_1);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_2);
            app.RegisterCLRFieldSetter(field, set_reward_2);


        }



        static object get_rangemax_0(ref object o)
        {
            return ((Excel.RankRewardRangeConfig)o).rangemax;
        }
        static void set_rangemax_0(ref object o, object v)
        {
            ((Excel.RankRewardRangeConfig)o).rangemax = (System.Int32)v;
        }
        static object get_rangemin_1(ref object o)
        {
            return ((Excel.RankRewardRangeConfig)o).rangemin;
        }
        static void set_rangemin_1(ref object o, object v)
        {
            ((Excel.RankRewardRangeConfig)o).rangemin = (System.Int32)v;
        }
        static object get_reward_2(ref object o)
        {
            return ((Excel.RankRewardRangeConfig)o).reward;
        }
        static void set_reward_2(ref object o, object v)
        {
            ((Excel.RankRewardRangeConfig)o).reward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
