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
    unsafe class Excel_PopupMission_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PopupMission);

            field = type.GetField("limitbuy", flag);
            app.RegisterCLRFieldGetter(field, get_limitbuy_0);
            app.RegisterCLRFieldSetter(field, set_limitbuy_0);
            field = type.GetField("productid", flag);
            app.RegisterCLRFieldGetter(field, get_productid_1);
            app.RegisterCLRFieldSetter(field, set_productid_1);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_2);
            app.RegisterCLRFieldSetter(field, set_desc_2);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_3);
            app.RegisterCLRFieldSetter(field, set_reward_3);
            field = type.GetField("rabate", flag);
            app.RegisterCLRFieldGetter(field, get_rabate_4);
            app.RegisterCLRFieldSetter(field, set_rabate_4);
            field = type.GetField("missiontype", flag);
            app.RegisterCLRFieldGetter(field, get_missiontype_5);
            app.RegisterCLRFieldSetter(field, set_missiontype_5);


        }



        static object get_limitbuy_0(ref object o)
        {
            return ((Excel.PopupMission)o).limitbuy;
        }
        static void set_limitbuy_0(ref object o, object v)
        {
            ((Excel.PopupMission)o).limitbuy = (System.Int32)v;
        }
        static object get_productid_1(ref object o)
        {
            return ((Excel.PopupMission)o).productid;
        }
        static void set_productid_1(ref object o, object v)
        {
            ((Excel.PopupMission)o).productid = (System.Int32)v;
        }
        static object get_desc_2(ref object o)
        {
            return ((Excel.PopupMission)o).desc;
        }
        static void set_desc_2(ref object o, object v)
        {
            ((Excel.PopupMission)o).desc = (System.Int32)v;
        }
        static object get_reward_3(ref object o)
        {
            return ((Excel.PopupMission)o).reward;
        }
        static void set_reward_3(ref object o, object v)
        {
            ((Excel.PopupMission)o).reward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_rabate_4(ref object o)
        {
            return ((Excel.PopupMission)o).rabate;
        }
        static void set_rabate_4(ref object o, object v)
        {
            ((Excel.PopupMission)o).rabate = (System.Int32)v;
        }
        static object get_missiontype_5(ref object o)
        {
            return ((Excel.PopupMission)o).missiontype;
        }
        static void set_missiontype_5(ref object o, object v)
        {
            ((Excel.PopupMission)o).missiontype = (System.Int32)v;
        }


    }
}
