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
    unsafe class Excel_DailyMission_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.DailyMission);

            field = type.GetField("targetcount", flag);
            app.RegisterCLRFieldGetter(field, get_targetcount_0);
            app.RegisterCLRFieldSetter(field, set_targetcount_0);
            field = type.GetField("missiondesc", flag);
            app.RegisterCLRFieldGetter(field, get_missiondesc_1);
            app.RegisterCLRFieldSetter(field, set_missiondesc_1);
            field = type.GetField("desc2", flag);
            app.RegisterCLRFieldGetter(field, get_desc2_2);
            app.RegisterCLRFieldSetter(field, set_desc2_2);
            field = type.GetField("finishreward", flag);
            app.RegisterCLRFieldGetter(field, get_finishreward_3);
            app.RegisterCLRFieldSetter(field, set_finishreward_3);
            field = type.GetField("missiontype", flag);
            app.RegisterCLRFieldGetter(field, get_missiontype_4);
            app.RegisterCLRFieldSetter(field, set_missiontype_4);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_5);
            app.RegisterCLRFieldSetter(field, set_id_5);


        }



        static object get_targetcount_0(ref object o)
        {
            return ((Excel.DailyMission)o).targetcount;
        }
        static void set_targetcount_0(ref object o, object v)
        {
            ((Excel.DailyMission)o).targetcount = (System.Int32)v;
        }
        static object get_missiondesc_1(ref object o)
        {
            return ((Excel.DailyMission)o).missiondesc;
        }
        static void set_missiondesc_1(ref object o, object v)
        {
            ((Excel.DailyMission)o).missiondesc = (System.Int32)v;
        }
        static object get_desc2_2(ref object o)
        {
            return ((Excel.DailyMission)o).desc2;
        }
        static void set_desc2_2(ref object o, object v)
        {
            ((Excel.DailyMission)o).desc2 = (System.Int32)v;
        }
        static object get_finishreward_3(ref object o)
        {
            return ((Excel.DailyMission)o).finishreward;
        }
        static void set_finishreward_3(ref object o, object v)
        {
            ((Excel.DailyMission)o).finishreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_missiontype_4(ref object o)
        {
            return ((Excel.DailyMission)o).missiontype;
        }
        static void set_missiontype_4(ref object o, object v)
        {
            ((Excel.DailyMission)o).missiontype = (System.Int32)v;
        }
        static object get_id_5(ref object o)
        {
            return ((Excel.DailyMission)o).id;
        }
        static void set_id_5(ref object o, object v)
        {
            ((Excel.DailyMission)o).id = (System.Int32)v;
        }


    }
}
