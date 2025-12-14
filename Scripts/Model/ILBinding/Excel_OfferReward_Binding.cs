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
    unsafe class Excel_OfferReward_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.OfferReward);

            field = type.GetField("acceptconsume", flag);
            app.RegisterCLRFieldGetter(field, get_acceptconsume_0);
            app.RegisterCLRFieldSetter(field, set_acceptconsume_0);
            field = type.GetField("consume", flag);
            app.RegisterCLRFieldGetter(field, get_consume_1);
            app.RegisterCLRFieldSetter(field, set_consume_1);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_2);
            app.RegisterCLRFieldSetter(field, set_reward_2);


        }



        static object get_acceptconsume_0(ref object o)
        {
            return ((Excel.OfferReward)o).acceptconsume;
        }
        static void set_acceptconsume_0(ref object o, object v)
        {
            ((Excel.OfferReward)o).acceptconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_consume_1(ref object o)
        {
            return ((Excel.OfferReward)o).consume;
        }
        static void set_consume_1(ref object o, object v)
        {
            ((Excel.OfferReward)o).consume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_reward_2(ref object o)
        {
            return ((Excel.OfferReward)o).reward;
        }
        static void set_reward_2(ref object o, object v)
        {
            ((Excel.OfferReward)o).reward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
