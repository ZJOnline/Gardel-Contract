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
    unsafe class Excel_NewForeignInvasionRankingReward_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.NewForeignInvasionRankingReward);

            field = type.GetField("startranking", flag);
            app.RegisterCLRFieldGetter(field, get_startranking_0);
            app.RegisterCLRFieldSetter(field, set_startranking_0);
            field = type.GetField("endranking", flag);
            app.RegisterCLRFieldGetter(field, get_endranking_1);
            app.RegisterCLRFieldSetter(field, set_endranking_1);
            field = type.GetField("rewards", flag);
            app.RegisterCLRFieldGetter(field, get_rewards_2);
            app.RegisterCLRFieldSetter(field, set_rewards_2);


        }



        static object get_startranking_0(ref object o)
        {
            return ((Excel.NewForeignInvasionRankingReward)o).startranking;
        }
        static void set_startranking_0(ref object o, object v)
        {
            ((Excel.NewForeignInvasionRankingReward)o).startranking = (System.Int32)v;
        }
        static object get_endranking_1(ref object o)
        {
            return ((Excel.NewForeignInvasionRankingReward)o).endranking;
        }
        static void set_endranking_1(ref object o, object v)
        {
            ((Excel.NewForeignInvasionRankingReward)o).endranking = (System.Int32)v;
        }
        static object get_rewards_2(ref object o)
        {
            return ((Excel.NewForeignInvasionRankingReward)o).rewards;
        }
        static void set_rewards_2(ref object o, object v)
        {
            ((Excel.NewForeignInvasionRankingReward)o).rewards = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
