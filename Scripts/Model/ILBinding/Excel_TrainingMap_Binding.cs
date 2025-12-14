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
    unsafe class Excel_TrainingMap_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TrainingMap);

            field = type.GetField("reportchars", flag);
            app.RegisterCLRFieldGetter(field, get_reportchars_0);
            app.RegisterCLRFieldSetter(field, set_reportchars_0);
            field = type.GetField("reportcard", flag);
            app.RegisterCLRFieldGetter(field, get_reportcard_1);
            app.RegisterCLRFieldSetter(field, set_reportcard_1);
            field = type.GetField("rankplayerbeyonddata", flag);
            app.RegisterCLRFieldGetter(field, get_rankplayerbeyonddata_2);
            app.RegisterCLRFieldSetter(field, set_rankplayerbeyonddata_2);
            field = type.GetField("unrankplayerbeyonddata1", flag);
            app.RegisterCLRFieldGetter(field, get_unrankplayerbeyonddata1_3);
            app.RegisterCLRFieldSetter(field, set_unrankplayerbeyonddata1_3);
            field = type.GetField("unrankplayerbeyonddata2", flag);
            app.RegisterCLRFieldGetter(field, get_unrankplayerbeyonddata2_4);
            app.RegisterCLRFieldSetter(field, set_unrankplayerbeyonddata2_4);
            field = type.GetField("unlock", flag);
            app.RegisterCLRFieldGetter(field, get_unlock_5);
            app.RegisterCLRFieldSetter(field, set_unlock_5);
            field = type.GetField("mapid", flag);
            app.RegisterCLRFieldGetter(field, get_mapid_6);
            app.RegisterCLRFieldSetter(field, set_mapid_6);
            field = type.GetField("opentime", flag);
            app.RegisterCLRFieldGetter(field, get_opentime_7);
            app.RegisterCLRFieldSetter(field, set_opentime_7);
            field = type.GetField("rankaward", flag);
            app.RegisterCLRFieldGetter(field, get_rankaward_8);
            app.RegisterCLRFieldSetter(field, set_rankaward_8);
            field = type.GetField("scoretasklist", flag);
            app.RegisterCLRFieldGetter(field, get_scoretasklist_9);
            app.RegisterCLRFieldSetter(field, set_scoretasklist_9);


        }



        static object get_reportchars_0(ref object o)
        {
            return ((Excel.TrainingMap)o).reportchars;
        }
        static void set_reportchars_0(ref object o, object v)
        {
            ((Excel.TrainingMap)o).reportchars = (System.String)v;
        }
        static object get_reportcard_1(ref object o)
        {
            return ((Excel.TrainingMap)o).reportcard;
        }
        static void set_reportcard_1(ref object o, object v)
        {
            ((Excel.TrainingMap)o).reportcard = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_rankplayerbeyonddata_2(ref object o)
        {
            return ((Excel.TrainingMap)o).rankplayerbeyonddata;
        }
        static void set_rankplayerbeyonddata_2(ref object o, object v)
        {
            ((Excel.TrainingMap)o).rankplayerbeyonddata = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_unrankplayerbeyonddata1_3(ref object o)
        {
            return ((Excel.TrainingMap)o).unrankplayerbeyonddata1;
        }
        static void set_unrankplayerbeyonddata1_3(ref object o, object v)
        {
            ((Excel.TrainingMap)o).unrankplayerbeyonddata1 = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_unrankplayerbeyonddata2_4(ref object o)
        {
            return ((Excel.TrainingMap)o).unrankplayerbeyonddata2;
        }
        static void set_unrankplayerbeyonddata2_4(ref object o, object v)
        {
            ((Excel.TrainingMap)o).unrankplayerbeyonddata2 = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_unlock_5(ref object o)
        {
            return ((Excel.TrainingMap)o).unlock;
        }
        static void set_unlock_5(ref object o, object v)
        {
            ((Excel.TrainingMap)o).unlock = (System.Int32)v;
        }
        static object get_mapid_6(ref object o)
        {
            return ((Excel.TrainingMap)o).mapid;
        }
        static void set_mapid_6(ref object o, object v)
        {
            ((Excel.TrainingMap)o).mapid = (System.Int32)v;
        }
        static object get_opentime_7(ref object o)
        {
            return ((Excel.TrainingMap)o).opentime;
        }
        static void set_opentime_7(ref object o, object v)
        {
            ((Excel.TrainingMap)o).opentime = (System.Int32)v;
        }
        static object get_rankaward_8(ref object o)
        {
            return ((Excel.TrainingMap)o).rankaward;
        }
        static void set_rankaward_8(ref object o, object v)
        {
            ((Excel.TrainingMap)o).rankaward = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_scoretasklist_9(ref object o)
        {
            return ((Excel.TrainingMap)o).scoretasklist;
        }
        static void set_scoretasklist_9(ref object o, object v)
        {
            ((Excel.TrainingMap)o).scoretasklist = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
