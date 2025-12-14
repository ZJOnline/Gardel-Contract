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
    unsafe class Excel_PointCopyOpenTime_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PointCopyOpenTime);

            field = type.GetField("describ", flag);
            app.RegisterCLRFieldGetter(field, get_describ_0);
            app.RegisterCLRFieldSetter(field, set_describ_0);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_1);
            app.RegisterCLRFieldSetter(field, set_name_1);
            field = type.GetField("extratext", flag);
            app.RegisterCLRFieldGetter(field, get_extratext_2);
            app.RegisterCLRFieldSetter(field, set_extratext_2);
            field = type.GetField("dropticket", flag);
            app.RegisterCLRFieldGetter(field, get_dropticket_3);
            app.RegisterCLRFieldSetter(field, set_dropticket_3);
            field = type.GetField("pointlist", flag);
            app.RegisterCLRFieldGetter(field, get_pointlist_4);
            app.RegisterCLRFieldSetter(field, set_pointlist_4);
            field = type.GetField("fightlist", flag);
            app.RegisterCLRFieldGetter(field, get_fightlist_5);
            app.RegisterCLRFieldSetter(field, set_fightlist_5);
            field = type.GetField("showpetid", flag);
            app.RegisterCLRFieldGetter(field, get_showpetid_6);
            app.RegisterCLRFieldSetter(field, set_showpetid_6);
            field = type.GetField("showreward", flag);
            app.RegisterCLRFieldGetter(field, get_showreward_7);
            app.RegisterCLRFieldSetter(field, set_showreward_7);
            field = type.GetField("starttime", flag);
            app.RegisterCLRFieldGetter(field, get_starttime_8);
            app.RegisterCLRFieldSetter(field, set_starttime_8);
            field = type.GetField("endtime", flag);
            app.RegisterCLRFieldGetter(field, get_endtime_9);
            app.RegisterCLRFieldSetter(field, set_endtime_9);


        }



        static object get_describ_0(ref object o)
        {
            return ((Excel.PointCopyOpenTime)o).describ;
        }
        static void set_describ_0(ref object o, object v)
        {
            ((Excel.PointCopyOpenTime)o).describ = (System.Int32)v;
        }
        static object get_name_1(ref object o)
        {
            return ((Excel.PointCopyOpenTime)o).name;
        }
        static void set_name_1(ref object o, object v)
        {
            ((Excel.PointCopyOpenTime)o).name = (System.Int32)v;
        }
        static object get_extratext_2(ref object o)
        {
            return ((Excel.PointCopyOpenTime)o).extratext;
        }
        static void set_extratext_2(ref object o, object v)
        {
            ((Excel.PointCopyOpenTime)o).extratext = (System.Int32)v;
        }
        static object get_dropticket_3(ref object o)
        {
            return ((Excel.PointCopyOpenTime)o).dropticket;
        }
        static void set_dropticket_3(ref object o, object v)
        {
            ((Excel.PointCopyOpenTime)o).dropticket = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_pointlist_4(ref object o)
        {
            return ((Excel.PointCopyOpenTime)o).pointlist;
        }
        static void set_pointlist_4(ref object o, object v)
        {
            ((Excel.PointCopyOpenTime)o).pointlist = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_fightlist_5(ref object o)
        {
            return ((Excel.PointCopyOpenTime)o).fightlist;
        }
        static void set_fightlist_5(ref object o, object v)
        {
            ((Excel.PointCopyOpenTime)o).fightlist = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_showpetid_6(ref object o)
        {
            return ((Excel.PointCopyOpenTime)o).showpetid;
        }
        static void set_showpetid_6(ref object o, object v)
        {
            ((Excel.PointCopyOpenTime)o).showpetid = (System.Int32)v;
        }
        static object get_showreward_7(ref object o)
        {
            return ((Excel.PointCopyOpenTime)o).showreward;
        }
        static void set_showreward_7(ref object o, object v)
        {
            ((Excel.PointCopyOpenTime)o).showreward = (System.Int32)v;
        }
        static object get_starttime_8(ref object o)
        {
            return ((Excel.PointCopyOpenTime)o).starttime;
        }
        static void set_starttime_8(ref object o, object v)
        {
            ((Excel.PointCopyOpenTime)o).starttime = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_endtime_9(ref object o)
        {
            return ((Excel.PointCopyOpenTime)o).endtime;
        }
        static void set_endtime_9(ref object o, object v)
        {
            ((Excel.PointCopyOpenTime)o).endtime = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
