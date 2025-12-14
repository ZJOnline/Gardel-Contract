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
    unsafe class Excel_MineRewardConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MineRewardConfig);

            field = type.GetField("rewartype", flag);
            app.RegisterCLRFieldGetter(field, get_rewartype_0);
            app.RegisterCLRFieldSetter(field, set_rewartype_0);
            field = type.GetField("rewardid", flag);
            app.RegisterCLRFieldGetter(field, get_rewardid_1);
            app.RegisterCLRFieldSetter(field, set_rewardid_1);
            field = type.GetField("minerewardtype", flag);
            app.RegisterCLRFieldGetter(field, get_minerewardtype_2);
            app.RegisterCLRFieldSetter(field, set_minerewardtype_2);
            field = type.GetField("dailyrrewarlimit", flag);
            app.RegisterCLRFieldGetter(field, get_dailyrrewarlimit_3);
            app.RegisterCLRFieldSetter(field, set_dailyrrewarlimit_3);


        }



        static object get_rewartype_0(ref object o)
        {
            return ((Excel.MineRewardConfig)o).rewartype;
        }
        static void set_rewartype_0(ref object o, object v)
        {
            ((Excel.MineRewardConfig)o).rewartype = (System.Int32)v;
        }
        static object get_rewardid_1(ref object o)
        {
            return ((Excel.MineRewardConfig)o).rewardid;
        }
        static void set_rewardid_1(ref object o, object v)
        {
            ((Excel.MineRewardConfig)o).rewardid = (System.Int32)v;
        }
        static object get_minerewardtype_2(ref object o)
        {
            return ((Excel.MineRewardConfig)o).minerewardtype;
        }
        static void set_minerewardtype_2(ref object o, object v)
        {
            ((Excel.MineRewardConfig)o).minerewardtype = (System.Int32)v;
        }
        static object get_dailyrrewarlimit_3(ref object o)
        {
            return ((Excel.MineRewardConfig)o).dailyrrewarlimit;
        }
        static void set_dailyrrewarlimit_3(ref object o, object v)
        {
            ((Excel.MineRewardConfig)o).dailyrrewarlimit = (System.Int32)v;
        }


    }
}
