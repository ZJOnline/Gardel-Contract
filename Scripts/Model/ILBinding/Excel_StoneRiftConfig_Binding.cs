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
    unsafe class Excel_StoneRiftConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.StoneRiftConfig);

            field = type.GetField("pettypedesc", flag);
            app.RegisterCLRFieldGetter(field, get_pettypedesc_0);
            app.RegisterCLRFieldSetter(field, set_pettypedesc_0);
            field = type.GetField("defendpetneedriftlv", flag);
            app.RegisterCLRFieldGetter(field, get_defendpetneedriftlv_1);
            app.RegisterCLRFieldSetter(field, set_defendpetneedriftlv_1);
            field = type.GetField("eventdesc", flag);
            app.RegisterCLRFieldGetter(field, get_eventdesc_2);
            app.RegisterCLRFieldSetter(field, set_eventdesc_2);
            field = type.GetField("messgeid", flag);
            app.RegisterCLRFieldGetter(field, get_messgeid_3);
            app.RegisterCLRFieldSetter(field, set_messgeid_3);
            field = type.GetField("canstealtime", flag);
            app.RegisterCLRFieldGetter(field, get_canstealtime_4);
            app.RegisterCLRFieldSetter(field, set_canstealtime_4);
            field = type.GetField("worldmaprefreshtime", flag);
            app.RegisterCLRFieldGetter(field, get_worldmaprefreshtime_5);
            app.RegisterCLRFieldSetter(field, set_worldmaprefreshtime_5);


        }



        static object get_pettypedesc_0(ref object o)
        {
            return ((Excel.StoneRiftConfig)o).pettypedesc;
        }
        static void set_pettypedesc_0(ref object o, object v)
        {
            ((Excel.StoneRiftConfig)o).pettypedesc = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_defendpetneedriftlv_1(ref object o)
        {
            return ((Excel.StoneRiftConfig)o).defendpetneedriftlv;
        }
        static void set_defendpetneedriftlv_1(ref object o, object v)
        {
            ((Excel.StoneRiftConfig)o).defendpetneedriftlv = (System.Int32)v;
        }
        static object get_eventdesc_2(ref object o)
        {
            return ((Excel.StoneRiftConfig)o).eventdesc;
        }
        static void set_eventdesc_2(ref object o, object v)
        {
            ((Excel.StoneRiftConfig)o).eventdesc = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_messgeid_3(ref object o)
        {
            return ((Excel.StoneRiftConfig)o).messgeid;
        }
        static void set_messgeid_3(ref object o, object v)
        {
            ((Excel.StoneRiftConfig)o).messgeid = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_canstealtime_4(ref object o)
        {
            return ((Excel.StoneRiftConfig)o).canstealtime;
        }
        static void set_canstealtime_4(ref object o, object v)
        {
            ((Excel.StoneRiftConfig)o).canstealtime = (System.Int32)v;
        }
        static object get_worldmaprefreshtime_5(ref object o)
        {
            return ((Excel.StoneRiftConfig)o).worldmaprefreshtime;
        }
        static void set_worldmaprefreshtime_5(ref object o, object v)
        {
            ((Excel.StoneRiftConfig)o).worldmaprefreshtime = (System.Int32)v;
        }


    }
}
