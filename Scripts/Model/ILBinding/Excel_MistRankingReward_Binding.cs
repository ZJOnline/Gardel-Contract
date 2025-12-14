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
    unsafe class Excel_MistRankingReward_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistRankingReward);

            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_0);
            app.RegisterCLRFieldSetter(field, set_type_0);
            field = type.GetField("rewardid", flag);
            app.RegisterCLRFieldGetter(field, get_rewardid_1);
            app.RegisterCLRFieldSetter(field, set_rewardid_1);
            field = type.GetField("rewardrank", flag);
            app.RegisterCLRFieldGetter(field, get_rewardrank_2);
            app.RegisterCLRFieldSetter(field, set_rewardrank_2);


        }



        static object get_type_0(ref object o)
        {
            return ((Excel.MistRankingReward)o).type;
        }
        static void set_type_0(ref object o, object v)
        {
            ((Excel.MistRankingReward)o).type = (System.Int32)v;
        }
        static object get_rewardid_1(ref object o)
        {
            return ((Excel.MistRankingReward)o).rewardid;
        }
        static void set_rewardid_1(ref object o, object v)
        {
            ((Excel.MistRankingReward)o).rewardid = (System.Int32)v;
        }
        static object get_rewardrank_2(ref object o)
        {
            return ((Excel.MistRankingReward)o).rewardrank;
        }
        static void set_rewardrank_2(ref object o, object v)
        {
            ((Excel.MistRankingReward)o).rewardrank = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
