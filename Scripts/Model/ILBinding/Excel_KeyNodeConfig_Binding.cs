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
    unsafe class Excel_KeyNodeConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.KeyNodeConfig);

            field = type.GetField("mainlinemissionid", flag);
            app.RegisterCLRFieldGetter(field, get_mainlinemissionid_0);
            app.RegisterCLRFieldSetter(field, set_mainlinemissionid_0);
            field = type.GetField("plotreview", flag);
            app.RegisterCLRFieldGetter(field, get_plotreview_1);
            app.RegisterCLRFieldSetter(field, set_plotreview_1);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_2);
            app.RegisterCLRFieldSetter(field, set_id_2);
            field = type.GetField("mainlinenodeid", flag);
            app.RegisterCLRFieldGetter(field, get_mainlinenodeid_3);
            app.RegisterCLRFieldSetter(field, set_mainlinenodeid_3);
            field = type.GetField("reward", flag);
            app.RegisterCLRFieldGetter(field, get_reward_4);
            app.RegisterCLRFieldSetter(field, set_reward_4);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_5);
            app.RegisterCLRFieldSetter(field, set_desc_5);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_6);
            app.RegisterCLRFieldSetter(field, set_icon_6);
            field = type.GetField("tip", flag);
            app.RegisterCLRFieldGetter(field, get_tip_7);
            app.RegisterCLRFieldSetter(field, set_tip_7);
            field = type.GetField("rewardicon", flag);
            app.RegisterCLRFieldGetter(field, get_rewardicon_8);
            app.RegisterCLRFieldSetter(field, set_rewardicon_8);
            field = type.GetField("title", flag);
            app.RegisterCLRFieldGetter(field, get_title_9);
            app.RegisterCLRFieldSetter(field, set_title_9);
            field = type.GetField("missionids", flag);
            app.RegisterCLRFieldGetter(field, get_missionids_10);
            app.RegisterCLRFieldSetter(field, set_missionids_10);


        }



        static object get_mainlinemissionid_0(ref object o)
        {
            return ((Excel.KeyNodeConfig)o).mainlinemissionid;
        }
        static void set_mainlinemissionid_0(ref object o, object v)
        {
            ((Excel.KeyNodeConfig)o).mainlinemissionid = (System.Int32)v;
        }
        static object get_plotreview_1(ref object o)
        {
            return ((Excel.KeyNodeConfig)o).plotreview;
        }
        static void set_plotreview_1(ref object o, object v)
        {
            ((Excel.KeyNodeConfig)o).plotreview = (System.Int32)v;
        }
        static object get_id_2(ref object o)
        {
            return ((Excel.KeyNodeConfig)o).id;
        }
        static void set_id_2(ref object o, object v)
        {
            ((Excel.KeyNodeConfig)o).id = (System.Int32)v;
        }
        static object get_mainlinenodeid_3(ref object o)
        {
            return ((Excel.KeyNodeConfig)o).mainlinenodeid;
        }
        static void set_mainlinenodeid_3(ref object o, object v)
        {
            ((Excel.KeyNodeConfig)o).mainlinenodeid = (System.Int32)v;
        }
        static object get_reward_4(ref object o)
        {
            return ((Excel.KeyNodeConfig)o).reward;
        }
        static void set_reward_4(ref object o, object v)
        {
            ((Excel.KeyNodeConfig)o).reward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_desc_5(ref object o)
        {
            return ((Excel.KeyNodeConfig)o).desc;
        }
        static void set_desc_5(ref object o, object v)
        {
            ((Excel.KeyNodeConfig)o).desc = (System.Int32)v;
        }
        static object get_icon_6(ref object o)
        {
            return ((Excel.KeyNodeConfig)o).icon;
        }
        static void set_icon_6(ref object o, object v)
        {
            ((Excel.KeyNodeConfig)o).icon = (System.String)v;
        }
        static object get_tip_7(ref object o)
        {
            return ((Excel.KeyNodeConfig)o).tip;
        }
        static void set_tip_7(ref object o, object v)
        {
            ((Excel.KeyNodeConfig)o).tip = (System.Int32)v;
        }
        static object get_rewardicon_8(ref object o)
        {
            return ((Excel.KeyNodeConfig)o).rewardicon;
        }
        static void set_rewardicon_8(ref object o, object v)
        {
            ((Excel.KeyNodeConfig)o).rewardicon = (System.Int32)v;
        }
        static object get_title_9(ref object o)
        {
            return ((Excel.KeyNodeConfig)o).title;
        }
        static void set_title_9(ref object o, object v)
        {
            ((Excel.KeyNodeConfig)o).title = (System.Int32)v;
        }
        static object get_missionids_10(ref object o)
        {
            return ((Excel.KeyNodeConfig)o).missionids;
        }
        static void set_missionids_10(ref object o, object v)
        {
            ((Excel.KeyNodeConfig)o).missionids = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
