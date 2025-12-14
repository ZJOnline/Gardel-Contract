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
    unsafe class Excel_CrossArenaTaskAward_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrossArenaTaskAward);

            field = type.GetField("award", flag);
            app.RegisterCLRFieldGetter(field, get_award_0);
            app.RegisterCLRFieldSetter(field, set_award_0);
            field = type.GetField("missionid", flag);
            app.RegisterCLRFieldGetter(field, get_missionid_1);
            app.RegisterCLRFieldSetter(field, set_missionid_1);
            field = type.GetField("sceneid", flag);
            app.RegisterCLRFieldGetter(field, get_sceneid_2);
            app.RegisterCLRFieldSetter(field, set_sceneid_2);
            field = type.GetField("plan", flag);
            app.RegisterCLRFieldGetter(field, get_plan_3);
            app.RegisterCLRFieldSetter(field, set_plan_3);


        }



        static object get_award_0(ref object o)
        {
            return ((Excel.CrossArenaTaskAward)o).award;
        }
        static void set_award_0(ref object o, object v)
        {
            ((Excel.CrossArenaTaskAward)o).award = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_missionid_1(ref object o)
        {
            return ((Excel.CrossArenaTaskAward)o).missionid;
        }
        static void set_missionid_1(ref object o, object v)
        {
            ((Excel.CrossArenaTaskAward)o).missionid = (System.Int32)v;
        }
        static object get_sceneid_2(ref object o)
        {
            return ((Excel.CrossArenaTaskAward)o).sceneid;
        }
        static void set_sceneid_2(ref object o, object v)
        {
            ((Excel.CrossArenaTaskAward)o).sceneid = (System.Int32)v;
        }
        static object get_plan_3(ref object o)
        {
            return ((Excel.CrossArenaTaskAward)o).plan;
        }
        static void set_plan_3(ref object o, object v)
        {
            ((Excel.CrossArenaTaskAward)o).plan = (System.Int32)v;
        }


    }
}
