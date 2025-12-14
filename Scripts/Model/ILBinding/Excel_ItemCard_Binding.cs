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
    unsafe class Excel_ItemCard_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ItemCard);

            field = type.GetField("buyreward", flag);
            app.RegisterCLRFieldGetter(field, get_buyreward_0);
            app.RegisterCLRFieldSetter(field, set_buyreward_0);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_1);
            app.RegisterCLRFieldSetter(field, set_reward_1);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_2);
            app.RegisterCLRFieldSetter(field, set_id_2);
            field = type.GetField("rechargeproductid", flag);
            app.RegisterCLRFieldGetter(field, get_rechargeproductid_3);
            app.RegisterCLRFieldSetter(field, set_rechargeproductid_3);


        }



        static object get_buyreward_0(ref object o)
        {
            return ((Excel.ItemCard)o).buyreward;
        }
        static void set_buyreward_0(ref object o, object v)
        {
            ((Excel.ItemCard)o).buyreward = (System.Int32)v;
        }
        static object get_reward_1(ref object o)
        {
            return ((Excel.ItemCard)o).reward;
        }
        static void set_reward_1(ref object o, object v)
        {
            ((Excel.ItemCard)o).reward = (System.Int32)v;
        }
        static object get_id_2(ref object o)
        {
            return ((Excel.ItemCard)o).id;
        }
        static void set_id_2(ref object o, object v)
        {
            ((Excel.ItemCard)o).id = (System.Int32)v;
        }
        static object get_rechargeproductid_3(ref object o)
        {
            return ((Excel.ItemCard)o).rechargeproductid;
        }
        static void set_rechargeproductid_3(ref object o, object v)
        {
            ((Excel.ItemCard)o).rechargeproductid = (System.Int32)v;
        }


    }
}
