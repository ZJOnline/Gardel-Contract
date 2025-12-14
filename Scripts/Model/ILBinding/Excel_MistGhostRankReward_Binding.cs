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
    unsafe class Excel_MistGhostRankReward_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistGhostRankReward);

            field = type.GetField("rewardid", flag);
            app.RegisterCLRFieldGetter(field, get_rewardid_0);
            app.RegisterCLRFieldSetter(field, set_rewardid_0);
            field = type.GetField("rank", flag);
            app.RegisterCLRFieldGetter(field, get_rank_1);
            app.RegisterCLRFieldSetter(field, set_rank_1);


        }



        static object get_rewardid_0(ref object o)
        {
            return ((Excel.MistGhostRankReward)o).rewardid;
        }
        static void set_rewardid_0(ref object o, object v)
        {
            ((Excel.MistGhostRankReward)o).rewardid = (System.Int32)v;
        }
        static object get_rank_1(ref object o)
        {
            return ((Excel.MistGhostRankReward)o).rank;
        }
        static void set_rank_1(ref object o, object v)
        {
            ((Excel.MistGhostRankReward)o).rank = (System.Int32)v;
        }


    }
}
