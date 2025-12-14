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
    unsafe class Excel_RankRewardTargetConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.RankRewardTargetConfig);

            field = type.GetField("targetdes", flag);
            app.RegisterCLRFieldGetter(field, get_targetdes_0);
            app.RegisterCLRFieldSetter(field, set_targetdes_0);
            field = type.GetField("targetvalue", flag);
            app.RegisterCLRFieldGetter(field, get_targetvalue_1);
            app.RegisterCLRFieldSetter(field, set_targetvalue_1);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_2);
            app.RegisterCLRFieldSetter(field, set_reward_2);


        }



        static object get_targetdes_0(ref object o)
        {
            return ((Excel.RankRewardTargetConfig)o).targetdes;
        }
        static void set_targetdes_0(ref object o, object v)
        {
            ((Excel.RankRewardTargetConfig)o).targetdes = (System.Int32)v;
        }
        static object get_targetvalue_1(ref object o)
        {
            return ((Excel.RankRewardTargetConfig)o).targetvalue;
        }
        static void set_targetvalue_1(ref object o, object v)
        {
            ((Excel.RankRewardTargetConfig)o).targetvalue = (System.Int32)v;
        }
        static object get_reward_2(ref object o)
        {
            return ((Excel.RankRewardTargetConfig)o).reward;
        }
        static void set_reward_2(ref object o, object v)
        {
            ((Excel.RankRewardTargetConfig)o).reward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
