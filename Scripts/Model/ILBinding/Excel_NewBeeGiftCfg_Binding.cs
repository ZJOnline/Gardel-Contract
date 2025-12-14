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
    unsafe class Excel_NewBeeGiftCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.NewBeeGiftCfg);

            field = type.GetField("titleicon", flag);
            app.RegisterCLRFieldGetter(field, get_titleicon_0);
            app.RegisterCLRFieldSetter(field, set_titleicon_0);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_1);
            app.RegisterCLRFieldSetter(field, set_reward_1);
            field = type.GetField("consume", flag);
            app.RegisterCLRFieldGetter(field, get_consume_2);
            app.RegisterCLRFieldSetter(field, set_consume_2);


        }



        static object get_titleicon_0(ref object o)
        {
            return ((Excel.NewBeeGiftCfg)o).titleicon;
        }
        static void set_titleicon_0(ref object o, object v)
        {
            ((Excel.NewBeeGiftCfg)o).titleicon = (System.String)v;
        }
        static object get_reward_1(ref object o)
        {
            return ((Excel.NewBeeGiftCfg)o).reward;
        }
        static void set_reward_1(ref object o, object v)
        {
            ((Excel.NewBeeGiftCfg)o).reward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_consume_2(ref object o)
        {
            return ((Excel.NewBeeGiftCfg)o).consume;
        }
        static void set_consume_2(ref object o, object v)
        {
            ((Excel.NewBeeGiftCfg)o).consume = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
