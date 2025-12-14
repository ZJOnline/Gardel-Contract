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
    unsafe class Excel_ArenaRankingReward_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ArenaRankingReward);

            field = type.GetField("dailyrewards", flag);
            app.RegisterCLRFieldGetter(field, get_dailyrewards_0);
            app.RegisterCLRFieldSetter(field, set_dailyrewards_0);
            field = type.GetField("weeklyrewards", flag);
            app.RegisterCLRFieldGetter(field, get_weeklyrewards_1);
            app.RegisterCLRFieldSetter(field, set_weeklyrewards_1);
            field = type.GetField("startranking", flag);
            app.RegisterCLRFieldGetter(field, get_startranking_2);
            app.RegisterCLRFieldSetter(field, set_startranking_2);
            field = type.GetField("endranking", flag);
            app.RegisterCLRFieldGetter(field, get_endranking_3);
            app.RegisterCLRFieldSetter(field, set_endranking_3);
            field = type.GetField("danid", flag);
            app.RegisterCLRFieldGetter(field, get_danid_4);
            app.RegisterCLRFieldSetter(field, set_danid_4);


        }



        static object get_dailyrewards_0(ref object o)
        {
            return ((Excel.ArenaRankingReward)o).dailyrewards;
        }
        static void set_dailyrewards_0(ref object o, object v)
        {
            ((Excel.ArenaRankingReward)o).dailyrewards = (System.Int32)v;
        }
        static object get_weeklyrewards_1(ref object o)
        {
            return ((Excel.ArenaRankingReward)o).weeklyrewards;
        }
        static void set_weeklyrewards_1(ref object o, object v)
        {
            ((Excel.ArenaRankingReward)o).weeklyrewards = (System.Int32)v;
        }
        static object get_startranking_2(ref object o)
        {
            return ((Excel.ArenaRankingReward)o).startranking;
        }
        static void set_startranking_2(ref object o, object v)
        {
            ((Excel.ArenaRankingReward)o).startranking = (System.Int32)v;
        }
        static object get_endranking_3(ref object o)
        {
            return ((Excel.ArenaRankingReward)o).endranking;
        }
        static void set_endranking_3(ref object o, object v)
        {
            ((Excel.ArenaRankingReward)o).endranking = (System.Int32)v;
        }
        static object get_danid_4(ref object o)
        {
            return ((Excel.ArenaRankingReward)o).danid;
        }
        static void set_danid_4(ref object o, object v)
        {
            ((Excel.ArenaRankingReward)o).danid = (System.Int32)v;
        }


    }
}
