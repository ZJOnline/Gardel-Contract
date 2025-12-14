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
    unsafe class Excel_MistSeasonReward_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistSeasonReward);

            field = type.GetField("allserverrewardid", flag);
            app.RegisterCLRFieldGetter(field, get_allserverrewardid_0);
            app.RegisterCLRFieldSetter(field, set_allserverrewardid_0);
            field = type.GetField("rewardrank", flag);
            app.RegisterCLRFieldGetter(field, get_rewardrank_1);
            app.RegisterCLRFieldSetter(field, set_rewardrank_1);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_2);
            app.RegisterCLRFieldSetter(field, set_id_2);


        }



        static object get_allserverrewardid_0(ref object o)
        {
            return ((Excel.MistSeasonReward)o).allserverrewardid;
        }
        static void set_allserverrewardid_0(ref object o, object v)
        {
            ((Excel.MistSeasonReward)o).allserverrewardid = (System.Int32)v;
        }
        static object get_rewardrank_1(ref object o)
        {
            return ((Excel.MistSeasonReward)o).rewardrank;
        }
        static void set_rewardrank_1(ref object o, object v)
        {
            ((Excel.MistSeasonReward)o).rewardrank = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_id_2(ref object o)
        {
            return ((Excel.MistSeasonReward)o).id;
        }
        static void set_id_2(ref object o, object v)
        {
            ((Excel.MistSeasonReward)o).id = (System.Int32)v;
        }


    }
}
