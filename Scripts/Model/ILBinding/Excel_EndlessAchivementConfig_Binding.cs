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
    unsafe class Excel_EndlessAchivementConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.EndlessAchivementConfig);

            field = type.GetField("stepid", flag);
            app.RegisterCLRFieldGetter(field, get_stepid_0);
            app.RegisterCLRFieldSetter(field, set_stepid_0);
            field = type.GetField("rewardlist", flag);
            app.RegisterCLRFieldGetter(field, get_rewardlist_1);
            app.RegisterCLRFieldSetter(field, set_rewardlist_1);
            field = type.GetField("startlayer", flag);
            app.RegisterCLRFieldGetter(field, get_startlayer_2);
            app.RegisterCLRFieldSetter(field, set_startlayer_2);
            field = type.GetField("layergap", flag);
            app.RegisterCLRFieldGetter(field, get_layergap_3);
            app.RegisterCLRFieldSetter(field, set_layergap_3);
            field = type.GetField("artifactid", flag);
            app.RegisterCLRFieldGetter(field, get_artifactid_4);
            app.RegisterCLRFieldSetter(field, set_artifactid_4);


        }



        static object get_stepid_0(ref object o)
        {
            return ((Excel.EndlessAchivementConfig)o).stepid;
        }
        static void set_stepid_0(ref object o, object v)
        {
            ((Excel.EndlessAchivementConfig)o).stepid = (System.Int32)v;
        }
        static object get_rewardlist_1(ref object o)
        {
            return ((Excel.EndlessAchivementConfig)o).rewardlist;
        }
        static void set_rewardlist_1(ref object o, object v)
        {
            ((Excel.EndlessAchivementConfig)o).rewardlist = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_startlayer_2(ref object o)
        {
            return ((Excel.EndlessAchivementConfig)o).startlayer;
        }
        static void set_startlayer_2(ref object o, object v)
        {
            ((Excel.EndlessAchivementConfig)o).startlayer = (System.Int32)v;
        }
        static object get_layergap_3(ref object o)
        {
            return ((Excel.EndlessAchivementConfig)o).layergap;
        }
        static void set_layergap_3(ref object o, object v)
        {
            ((Excel.EndlessAchivementConfig)o).layergap = (System.Int32)v;
        }
        static object get_artifactid_4(ref object o)
        {
            return ((Excel.EndlessAchivementConfig)o).artifactid;
        }
        static void set_artifactid_4(ref object o, object v)
        {
            ((Excel.EndlessAchivementConfig)o).artifactid = (System.Int32)v;
        }


    }
}
