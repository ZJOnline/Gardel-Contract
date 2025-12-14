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
    unsafe class Excel_TrainingMapEvent_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TrainingMapEvent);

            field = type.GetField("tips", flag);
            app.RegisterCLRFieldGetter(field, get_tips_0);
            app.RegisterCLRFieldSetter(field, set_tips_0);
            field = type.GetField("events", flag);
            app.RegisterCLRFieldGetter(field, get_events_1);
            app.RegisterCLRFieldSetter(field, set_events_1);
            field = type.GetField("npcheadimg", flag);
            app.RegisterCLRFieldGetter(field, get_npcheadimg_2);
            app.RegisterCLRFieldSetter(field, set_npcheadimg_2);
            field = type.GetField("npcname", flag);
            app.RegisterCLRFieldGetter(field, get_npcname_3);
            app.RegisterCLRFieldSetter(field, set_npcname_3);
            field = type.GetField("btntext", flag);
            app.RegisterCLRFieldGetter(field, get_btntext_4);
            app.RegisterCLRFieldSetter(field, set_btntext_4);


        }



        static object get_tips_0(ref object o)
        {
            return ((Excel.TrainingMapEvent)o).tips;
        }
        static void set_tips_0(ref object o, object v)
        {
            ((Excel.TrainingMapEvent)o).tips = (System.Int32)v;
        }
        static object get_events_1(ref object o)
        {
            return ((Excel.TrainingMapEvent)o).events;
        }
        static void set_events_1(ref object o, object v)
        {
            ((Excel.TrainingMapEvent)o).events = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_npcheadimg_2(ref object o)
        {
            return ((Excel.TrainingMapEvent)o).npcheadimg;
        }
        static void set_npcheadimg_2(ref object o, object v)
        {
            ((Excel.TrainingMapEvent)o).npcheadimg = (System.String)v;
        }
        static object get_npcname_3(ref object o)
        {
            return ((Excel.TrainingMapEvent)o).npcname;
        }
        static void set_npcname_3(ref object o, object v)
        {
            ((Excel.TrainingMapEvent)o).npcname = (System.Int32)v;
        }
        static object get_btntext_4(ref object o)
        {
            return ((Excel.TrainingMapEvent)o).btntext;
        }
        static void set_btntext_4(ref object o, object v)
        {
            ((Excel.TrainingMapEvent)o).btntext = (System.Int32)v;
        }


    }
}
