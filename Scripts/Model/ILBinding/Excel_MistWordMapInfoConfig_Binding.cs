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
    unsafe class Excel_MistWordMapInfoConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistWordMapInfoConfig);

            field = type.GetField("mapid", flag);
            app.RegisterCLRFieldGetter(field, get_mapid_0);
            app.RegisterCLRFieldSetter(field, set_mapid_0);
            field = type.GetField("res", flag);
            app.RegisterCLRFieldGetter(field, get_res_1);
            app.RegisterCLRFieldSetter(field, set_res_1);
            field = type.GetField("showreward", flag);
            app.RegisterCLRFieldGetter(field, get_showreward_2);
            app.RegisterCLRFieldSetter(field, set_showreward_2);
            field = type.GetField("sweepconsume", flag);
            app.RegisterCLRFieldGetter(field, get_sweepconsume_3);
            app.RegisterCLRFieldSetter(field, set_sweepconsume_3);
            field = type.GetField("unlockcondition", flag);
            app.RegisterCLRFieldGetter(field, get_unlockcondition_4);
            app.RegisterCLRFieldSetter(field, set_unlockcondition_4);
            field = type.GetField("targetmission", flag);
            app.RegisterCLRFieldGetter(field, get_targetmission_5);
            app.RegisterCLRFieldSetter(field, set_targetmission_5);


        }



        static object get_mapid_0(ref object o)
        {
            return ((Excel.MistWordMapInfoConfig)o).mapid;
        }
        static void set_mapid_0(ref object o, object v)
        {
            ((Excel.MistWordMapInfoConfig)o).mapid = (System.Int32)v;
        }
        static object get_res_1(ref object o)
        {
            return ((Excel.MistWordMapInfoConfig)o).res;
        }
        static void set_res_1(ref object o, object v)
        {
            ((Excel.MistWordMapInfoConfig)o).res = (System.String)v;
        }
        static object get_showreward_2(ref object o)
        {
            return ((Excel.MistWordMapInfoConfig)o).showreward;
        }
        static void set_showreward_2(ref object o, object v)
        {
            ((Excel.MistWordMapInfoConfig)o).showreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_sweepconsume_3(ref object o)
        {
            return ((Excel.MistWordMapInfoConfig)o).sweepconsume;
        }
        static void set_sweepconsume_3(ref object o, object v)
        {
            ((Excel.MistWordMapInfoConfig)o).sweepconsume = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_unlockcondition_4(ref object o)
        {
            return ((Excel.MistWordMapInfoConfig)o).unlockcondition;
        }
        static void set_unlockcondition_4(ref object o, object v)
        {
            ((Excel.MistWordMapInfoConfig)o).unlockcondition = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_targetmission_5(ref object o)
        {
            return ((Excel.MistWordMapInfoConfig)o).targetmission;
        }
        static void set_targetmission_5(ref object o, object v)
        {
            ((Excel.MistWordMapInfoConfig)o).targetmission = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
