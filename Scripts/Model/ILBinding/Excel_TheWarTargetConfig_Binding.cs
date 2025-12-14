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
    unsafe class Excel_TheWarTargetConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TheWarTargetConfig);

            field = type.GetField("finishnormalreward", flag);
            app.RegisterCLRFieldGetter(field, get_finishnormalreward_0);
            app.RegisterCLRFieldSetter(field, set_finishnormalreward_0);
            field = type.GetField("finishwarreward", flag);
            app.RegisterCLRFieldGetter(field, get_finishwarreward_1);
            app.RegisterCLRFieldSetter(field, set_finishwarreward_1);
            field = type.GetField("targetcount", flag);
            app.RegisterCLRFieldGetter(field, get_targetcount_2);
            app.RegisterCLRFieldSetter(field, set_targetcount_2);
            field = type.GetField("missiondesc", flag);
            app.RegisterCLRFieldGetter(field, get_missiondesc_3);
            app.RegisterCLRFieldSetter(field, set_missiondesc_3);


        }



        static object get_finishnormalreward_0(ref object o)
        {
            return ((Excel.TheWarTargetConfig)o).finishnormalreward;
        }
        static void set_finishnormalreward_0(ref object o, object v)
        {
            ((Excel.TheWarTargetConfig)o).finishnormalreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_finishwarreward_1(ref object o)
        {
            return ((Excel.TheWarTargetConfig)o).finishwarreward;
        }
        static void set_finishwarreward_1(ref object o, object v)
        {
            ((Excel.TheWarTargetConfig)o).finishwarreward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_targetcount_2(ref object o)
        {
            return ((Excel.TheWarTargetConfig)o).targetcount;
        }
        static void set_targetcount_2(ref object o, object v)
        {
            ((Excel.TheWarTargetConfig)o).targetcount = (System.Int32)v;
        }
        static object get_missiondesc_3(ref object o)
        {
            return ((Excel.TheWarTargetConfig)o).missiondesc;
        }
        static void set_missiondesc_3(ref object o, object v)
        {
            ((Excel.TheWarTargetConfig)o).missiondesc = (System.Int32)v;
        }


    }
}
