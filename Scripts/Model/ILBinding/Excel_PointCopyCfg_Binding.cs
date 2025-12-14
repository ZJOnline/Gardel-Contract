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
    unsafe class Excel_PointCopyCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PointCopyCfg);

            field = type.GetField("pointtarget", flag);
            app.RegisterCLRFieldGetter(field, get_pointtarget_0);
            app.RegisterCLRFieldSetter(field, set_pointtarget_0);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_1);
            app.RegisterCLRFieldSetter(field, set_reward_1);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_2);
            app.RegisterCLRFieldSetter(field, set_id_2);
            field = type.GetField("fightmakeid", flag);
            app.RegisterCLRFieldGetter(field, get_fightmakeid_3);
            app.RegisterCLRFieldSetter(field, set_fightmakeid_3);
            field = type.GetField("fitdifficult", flag);
            app.RegisterCLRFieldGetter(field, get_fitdifficult_4);
            app.RegisterCLRFieldSetter(field, set_fitdifficult_4);
            field = type.GetField("consume", flag);
            app.RegisterCLRFieldGetter(field, get_consume_5);
            app.RegisterCLRFieldSetter(field, set_consume_5);


        }



        static object get_pointtarget_0(ref object o)
        {
            return ((Excel.PointCopyCfg)o).pointtarget;
        }
        static void set_pointtarget_0(ref object o, object v)
        {
            ((Excel.PointCopyCfg)o).pointtarget = (System.Int32)v;
        }
        static object get_reward_1(ref object o)
        {
            return ((Excel.PointCopyCfg)o).reward;
        }
        static void set_reward_1(ref object o, object v)
        {
            ((Excel.PointCopyCfg)o).reward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_id_2(ref object o)
        {
            return ((Excel.PointCopyCfg)o).id;
        }
        static void set_id_2(ref object o, object v)
        {
            ((Excel.PointCopyCfg)o).id = (System.Int32)v;
        }
        static object get_fightmakeid_3(ref object o)
        {
            return ((Excel.PointCopyCfg)o).fightmakeid;
        }
        static void set_fightmakeid_3(ref object o, object v)
        {
            ((Excel.PointCopyCfg)o).fightmakeid = (System.Int32)v;
        }
        static object get_fitdifficult_4(ref object o)
        {
            return ((Excel.PointCopyCfg)o).fitdifficult;
        }
        static void set_fitdifficult_4(ref object o, object v)
        {
            ((Excel.PointCopyCfg)o).fitdifficult = (System.Int32)v;
        }
        static object get_consume_5(ref object o)
        {
            return ((Excel.PointCopyCfg)o).consume;
        }
        static void set_consume_5(ref object o, object v)
        {
            ((Excel.PointCopyCfg)o).consume = (System.Int32)v;
        }


    }
}
