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
    unsafe class Excel_GrowthFundConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.GrowthFundConfig);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("describ", flag);
            app.RegisterCLRFieldGetter(field, get_describ_1);
            app.RegisterCLRFieldSetter(field, set_describ_1);
            field = type.GetField("targetplayerlv", flag);
            app.RegisterCLRFieldGetter(field, get_targetplayerlv_2);
            app.RegisterCLRFieldSetter(field, set_targetplayerlv_2);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_3);
            app.RegisterCLRFieldSetter(field, set_reward_3);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.GrowthFundConfig)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.GrowthFundConfig)o).id = (System.Int32)v;
        }
        static object get_describ_1(ref object o)
        {
            return ((Excel.GrowthFundConfig)o).describ;
        }
        static void set_describ_1(ref object o, object v)
        {
            ((Excel.GrowthFundConfig)o).describ = (System.Int32)v;
        }
        static object get_targetplayerlv_2(ref object o)
        {
            return ((Excel.GrowthFundConfig)o).targetplayerlv;
        }
        static void set_targetplayerlv_2(ref object o, object v)
        {
            ((Excel.GrowthFundConfig)o).targetplayerlv = (System.Int32)v;
        }
        static object get_reward_3(ref object o)
        {
            return ((Excel.GrowthFundConfig)o).reward;
        }
        static void set_reward_3(ref object o, object v)
        {
            ((Excel.GrowthFundConfig)o).reward = (System.Int32)v;
        }


    }
}
