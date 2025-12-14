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
    unsafe class Excel_NoviceTask_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.NoviceTask);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("missionname", flag);
            app.RegisterCLRFieldGetter(field, get_missionname_1);
            app.RegisterCLRFieldSetter(field, set_missionname_1);
            field = type.GetField("missiontype", flag);
            app.RegisterCLRFieldGetter(field, get_missiontype_2);
            app.RegisterCLRFieldSetter(field, set_missiontype_2);
            field = type.GetField("targetcount", flag);
            app.RegisterCLRFieldGetter(field, get_targetcount_3);
            app.RegisterCLRFieldSetter(field, set_targetcount_3);
            field = type.GetField("missiondesc", flag);
            app.RegisterCLRFieldGetter(field, get_missiondesc_4);
            app.RegisterCLRFieldSetter(field, set_missiondesc_4);
            field = type.GetField("openday", flag);
            app.RegisterCLRFieldGetter(field, get_openday_5);
            app.RegisterCLRFieldSetter(field, set_openday_5);
            field = type.GetField("finishreward", flag);
            app.RegisterCLRFieldGetter(field, get_finishreward_6);
            app.RegisterCLRFieldSetter(field, set_finishreward_6);
            field = type.GetField("closeday", flag);
            app.RegisterCLRFieldGetter(field, get_closeday_7);
            app.RegisterCLRFieldSetter(field, set_closeday_7);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.NoviceTask)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.NoviceTask)o).id = (System.Int32)v;
        }
        static object get_missionname_1(ref object o)
        {
            return ((Excel.NoviceTask)o).missionname;
        }
        static void set_missionname_1(ref object o, object v)
        {
            ((Excel.NoviceTask)o).missionname = (System.Int32)v;
        }
        static object get_missiontype_2(ref object o)
        {
            return ((Excel.NoviceTask)o).missiontype;
        }
        static void set_missiontype_2(ref object o, object v)
        {
            ((Excel.NoviceTask)o).missiontype = (System.Int32)v;
        }
        static object get_targetcount_3(ref object o)
        {
            return ((Excel.NoviceTask)o).targetcount;
        }
        static void set_targetcount_3(ref object o, object v)
        {
            ((Excel.NoviceTask)o).targetcount = (System.Int32)v;
        }
        static object get_missiondesc_4(ref object o)
        {
            return ((Excel.NoviceTask)o).missiondesc;
        }
        static void set_missiondesc_4(ref object o, object v)
        {
            ((Excel.NoviceTask)o).missiondesc = (System.Int32)v;
        }
        static object get_openday_5(ref object o)
        {
            return ((Excel.NoviceTask)o).openday;
        }
        static void set_openday_5(ref object o, object v)
        {
            ((Excel.NoviceTask)o).openday = (System.Int32)v;
        }
        static object get_finishreward_6(ref object o)
        {
            return ((Excel.NoviceTask)o).finishreward;
        }
        static void set_finishreward_6(ref object o, object v)
        {
            ((Excel.NoviceTask)o).finishreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_closeday_7(ref object o)
        {
            return ((Excel.NoviceTask)o).closeday;
        }
        static void set_closeday_7(ref object o, object v)
        {
            ((Excel.NoviceTask)o).closeday = (System.Int32)v;
        }


    }
}
