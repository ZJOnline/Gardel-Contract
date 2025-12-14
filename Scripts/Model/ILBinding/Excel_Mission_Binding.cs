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
    unsafe class Excel_Mission_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.Mission);

            field = type.GetField("missiondesc", flag);
            app.RegisterCLRFieldGetter(field, get_missiondesc_0);
            app.RegisterCLRFieldSetter(field, set_missiondesc_0);
            field = type.GetField("targetcount", flag);
            app.RegisterCLRFieldGetter(field, get_targetcount_1);
            app.RegisterCLRFieldSetter(field, set_targetcount_1);
            field = type.GetField("finishreward", flag);
            app.RegisterCLRFieldGetter(field, get_finishreward_2);
            app.RegisterCLRFieldSetter(field, set_finishreward_2);
            field = type.GetField("missionname", flag);
            app.RegisterCLRFieldGetter(field, get_missionname_3);
            app.RegisterCLRFieldSetter(field, set_missionname_3);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_4);
            app.RegisterCLRFieldSetter(field, set_id_4);
            field = type.GetField("missiontype", flag);
            app.RegisterCLRFieldGetter(field, get_missiontype_5);
            app.RegisterCLRFieldSetter(field, set_missiontype_5);
            field = type.GetField("addtion", flag);
            app.RegisterCLRFieldGetter(field, get_addtion_6);
            app.RegisterCLRFieldSetter(field, set_addtion_6);
            field = type.GetField("missionicon", flag);
            app.RegisterCLRFieldGetter(field, get_missionicon_7);
            app.RegisterCLRFieldSetter(field, set_missionicon_7);


        }



        static object get_missiondesc_0(ref object o)
        {
            return ((Excel.Mission)o).missiondesc;
        }
        static void set_missiondesc_0(ref object o, object v)
        {
            ((Excel.Mission)o).missiondesc = (System.Int32)v;
        }
        static object get_targetcount_1(ref object o)
        {
            return ((Excel.Mission)o).targetcount;
        }
        static void set_targetcount_1(ref object o, object v)
        {
            ((Excel.Mission)o).targetcount = (System.Int32)v;
        }
        static object get_finishreward_2(ref object o)
        {
            return ((Excel.Mission)o).finishreward;
        }
        static void set_finishreward_2(ref object o, object v)
        {
            ((Excel.Mission)o).finishreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_missionname_3(ref object o)
        {
            return ((Excel.Mission)o).missionname;
        }
        static void set_missionname_3(ref object o, object v)
        {
            ((Excel.Mission)o).missionname = (System.Int32)v;
        }
        static object get_id_4(ref object o)
        {
            return ((Excel.Mission)o).id;
        }
        static void set_id_4(ref object o, object v)
        {
            ((Excel.Mission)o).id = (System.Int32)v;
        }
        static object get_missiontype_5(ref object o)
        {
            return ((Excel.Mission)o).missiontype;
        }
        static void set_missiontype_5(ref object o, object v)
        {
            ((Excel.Mission)o).missiontype = (System.Int32)v;
        }
        static object get_addtion_6(ref object o)
        {
            return ((Excel.Mission)o).addtion;
        }
        static void set_addtion_6(ref object o, object v)
        {
            ((Excel.Mission)o).addtion = (System.Int32)v;
        }
        static object get_missionicon_7(ref object o)
        {
            return ((Excel.Mission)o).missionicon;
        }
        static void set_missionicon_7(ref object o, object v)
        {
            ((Excel.Mission)o).missionicon = (System.String)v;
        }


    }
}
