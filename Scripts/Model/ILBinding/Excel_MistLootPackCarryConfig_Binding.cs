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
    unsafe class Excel_MistLootPackCarryConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistLootPackCarryConfig);

            field = type.GetField("rewardtype", flag);
            app.RegisterCLRFieldGetter(field, get_rewardtype_0);
            app.RegisterCLRFieldSetter(field, set_rewardtype_0);
            field = type.GetField("rewardid", flag);
            app.RegisterCLRFieldGetter(field, get_rewardid_1);
            app.RegisterCLRFieldSetter(field, set_rewardid_1);
            field = type.GetField("needalchemynum", flag);
            app.RegisterCLRFieldGetter(field, get_needalchemynum_2);
            app.RegisterCLRFieldSetter(field, set_needalchemynum_2);
            field = type.GetField("onlyuseinmist", flag);
            app.RegisterCLRFieldGetter(field, get_onlyuseinmist_3);
            app.RegisterCLRFieldSetter(field, set_onlyuseinmist_3);


        }



        static object get_rewardtype_0(ref object o)
        {
            return ((Excel.MistLootPackCarryConfig)o).rewardtype;
        }
        static void set_rewardtype_0(ref object o, object v)
        {
            ((Excel.MistLootPackCarryConfig)o).rewardtype = (System.Int32)v;
        }
        static object get_rewardid_1(ref object o)
        {
            return ((Excel.MistLootPackCarryConfig)o).rewardid;
        }
        static void set_rewardid_1(ref object o, object v)
        {
            ((Excel.MistLootPackCarryConfig)o).rewardid = (System.Int32)v;
        }
        static object get_needalchemynum_2(ref object o)
        {
            return ((Excel.MistLootPackCarryConfig)o).needalchemynum;
        }
        static void set_needalchemynum_2(ref object o, object v)
        {
            ((Excel.MistLootPackCarryConfig)o).needalchemynum = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_onlyuseinmist_3(ref object o)
        {
            return ((Excel.MistLootPackCarryConfig)o).onlyuseinmist;
        }
        static void set_onlyuseinmist_3(ref object o, object v)
        {
            ((Excel.MistLootPackCarryConfig)o).onlyuseinmist = (System.Boolean)v;
        }


    }
}
