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
    unsafe class Excel_FeatsRewardConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.FeatsRewardConfig);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("featsneed", flag);
            app.RegisterCLRFieldGetter(field, get_featsneed_1);
            app.RegisterCLRFieldSetter(field, set_featsneed_1);
            field = type.GetField("advancedreward", flag);
            app.RegisterCLRFieldGetter(field, get_advancedreward_2);
            app.RegisterCLRFieldSetter(field, set_advancedreward_2);
            field = type.GetField("basicreward", flag);
            app.RegisterCLRFieldGetter(field, get_basicreward_3);
            app.RegisterCLRFieldSetter(field, set_basicreward_3);
            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_4);
            app.RegisterCLRFieldSetter(field, set_type_4);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.FeatsRewardConfig)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.FeatsRewardConfig)o).id = (System.Int32)v;
        }
        static object get_featsneed_1(ref object o)
        {
            return ((Excel.FeatsRewardConfig)o).featsneed;
        }
        static void set_featsneed_1(ref object o, object v)
        {
            ((Excel.FeatsRewardConfig)o).featsneed = (System.Int32)v;
        }
        static object get_advancedreward_2(ref object o)
        {
            return ((Excel.FeatsRewardConfig)o).advancedreward;
        }
        static void set_advancedreward_2(ref object o, object v)
        {
            ((Excel.FeatsRewardConfig)o).advancedreward = (System.Int32)v;
        }
        static object get_basicreward_3(ref object o)
        {
            return ((Excel.FeatsRewardConfig)o).basicreward;
        }
        static void set_basicreward_3(ref object o, object v)
        {
            ((Excel.FeatsRewardConfig)o).basicreward = (System.Int32)v;
        }
        static object get_type_4(ref object o)
        {
            return ((Excel.FeatsRewardConfig)o).type;
        }
        static void set_type_4(ref object o, object v)
        {
            ((Excel.FeatsRewardConfig)o).type = (System.Int32)v;
        }


    }
}
