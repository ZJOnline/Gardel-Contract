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
    unsafe class Excel_CrossArenaScene_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrossArenaScene);

            field = type.GetField("readytime", flag);
            app.RegisterCLRFieldGetter(field, get_readytime_0);
            app.RegisterCLRFieldSetter(field, set_readytime_0);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_1);
            app.RegisterCLRFieldSetter(field, set_name_1);
            field = type.GetField("graderate", flag);
            app.RegisterCLRFieldGetter(field, get_graderate_2);
            app.RegisterCLRFieldSetter(field, set_graderate_2);
            field = type.GetField("honorlv", flag);
            app.RegisterCLRFieldGetter(field, get_honorlv_3);
            app.RegisterCLRFieldSetter(field, set_honorlv_3);
            field = type.GetField("uptablexh", flag);
            app.RegisterCLRFieldGetter(field, get_uptablexh_4);
            app.RegisterCLRFieldSetter(field, set_uptablexh_4);
            field = type.GetField("queuenum", flag);
            app.RegisterCLRFieldGetter(field, get_queuenum_5);
            app.RegisterCLRFieldSetter(field, set_queuenum_5);
            field = type.GetField("settletime", flag);
            app.RegisterCLRFieldGetter(field, get_settletime_6);
            app.RegisterCLRFieldSetter(field, set_settletime_6);
            field = type.GetField("boss", flag);
            app.RegisterCLRFieldGetter(field, get_boss_7);
            app.RegisterCLRFieldSetter(field, set_boss_7);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_8);
            app.RegisterCLRFieldSetter(field, set_id_8);
            field = type.GetField("resimg", flag);
            app.RegisterCLRFieldGetter(field, get_resimg_9);
            app.RegisterCLRFieldSetter(field, set_resimg_9);
            field = type.GetField("bgres", flag);
            app.RegisterCLRFieldGetter(field, get_bgres_10);
            app.RegisterCLRFieldSetter(field, set_bgres_10);
            field = type.GetField("awardgrade", flag);
            app.RegisterCLRFieldGetter(field, get_awardgrade_11);
            app.RegisterCLRFieldSetter(field, set_awardgrade_11);
            field = type.GetField("taskgraderate", flag);
            app.RegisterCLRFieldGetter(field, get_taskgraderate_12);
            app.RegisterCLRFieldSetter(field, set_taskgraderate_12);
            field = type.GetField("vstime", flag);
            app.RegisterCLRFieldGetter(field, get_vstime_13);
            app.RegisterCLRFieldSetter(field, set_vstime_13);


        }



        static object get_readytime_0(ref object o)
        {
            return ((Excel.CrossArenaScene)o).readytime;
        }
        static void set_readytime_0(ref object o, object v)
        {
            ((Excel.CrossArenaScene)o).readytime = (System.Int32)v;
        }
        static object get_name_1(ref object o)
        {
            return ((Excel.CrossArenaScene)o).name;
        }
        static void set_name_1(ref object o, object v)
        {
            ((Excel.CrossArenaScene)o).name = (System.Int32)v;
        }
        static object get_graderate_2(ref object o)
        {
            return ((Excel.CrossArenaScene)o).graderate;
        }
        static void set_graderate_2(ref object o, object v)
        {
            ((Excel.CrossArenaScene)o).graderate = (System.Int32)v;
        }
        static object get_honorlv_3(ref object o)
        {
            return ((Excel.CrossArenaScene)o).honorlv;
        }
        static void set_honorlv_3(ref object o, object v)
        {
            ((Excel.CrossArenaScene)o).honorlv = (System.Int32)v;
        }
        static object get_uptablexh_4(ref object o)
        {
            return ((Excel.CrossArenaScene)o).uptablexh;
        }
        static void set_uptablexh_4(ref object o, object v)
        {
            ((Excel.CrossArenaScene)o).uptablexh = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_queuenum_5(ref object o)
        {
            return ((Excel.CrossArenaScene)o).queuenum;
        }
        static void set_queuenum_5(ref object o, object v)
        {
            ((Excel.CrossArenaScene)o).queuenum = (System.Int32)v;
        }
        static object get_settletime_6(ref object o)
        {
            return ((Excel.CrossArenaScene)o).settletime;
        }
        static void set_settletime_6(ref object o, object v)
        {
            ((Excel.CrossArenaScene)o).settletime = (System.Int32)v;
        }
        static object get_boss_7(ref object o)
        {
            return ((Excel.CrossArenaScene)o).boss;
        }
        static void set_boss_7(ref object o, object v)
        {
            ((Excel.CrossArenaScene)o).boss = (System.Int32)v;
        }
        static object get_id_8(ref object o)
        {
            return ((Excel.CrossArenaScene)o).id;
        }
        static void set_id_8(ref object o, object v)
        {
            ((Excel.CrossArenaScene)o).id = (System.Int32)v;
        }
        static object get_resimg_9(ref object o)
        {
            return ((Excel.CrossArenaScene)o).resimg;
        }
        static void set_resimg_9(ref object o, object v)
        {
            ((Excel.CrossArenaScene)o).resimg = (System.String)v;
        }
        static object get_bgres_10(ref object o)
        {
            return ((Excel.CrossArenaScene)o).bgres;
        }
        static void set_bgres_10(ref object o, object v)
        {
            ((Excel.CrossArenaScene)o).bgres = (System.String)v;
        }
        static object get_awardgrade_11(ref object o)
        {
            return ((Excel.CrossArenaScene)o).awardgrade;
        }
        static void set_awardgrade_11(ref object o, object v)
        {
            ((Excel.CrossArenaScene)o).awardgrade = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_taskgraderate_12(ref object o)
        {
            return ((Excel.CrossArenaScene)o).taskgraderate;
        }
        static void set_taskgraderate_12(ref object o, object v)
        {
            ((Excel.CrossArenaScene)o).taskgraderate = (System.Int32)v;
        }
        static object get_vstime_13(ref object o)
        {
            return ((Excel.CrossArenaScene)o).vstime;
        }
        static void set_vstime_13(ref object o, object v)
        {
            ((Excel.CrossArenaScene)o).vstime = (System.Int32)v;
        }


    }
}
