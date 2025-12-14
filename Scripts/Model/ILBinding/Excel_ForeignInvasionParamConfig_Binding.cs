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
    unsafe class Excel_ForeignInvasionParamConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ForeignInvasionParamConfig);

            field = type.GetField("transitionrandompoolimage", flag);
            app.RegisterCLRFieldGetter(field, get_transitionrandompoolimage_0);
            app.RegisterCLRFieldSetter(field, set_transitionrandompoolimage_0);
            field = type.GetField("transitionrewardmaxnum", flag);
            app.RegisterCLRFieldGetter(field, get_transitionrewardmaxnum_1);
            app.RegisterCLRFieldSetter(field, set_transitionrewardmaxnum_1);
            field = type.GetField("transitionrandompool", flag);
            app.RegisterCLRFieldGetter(field, get_transitionrandompool_2);
            app.RegisterCLRFieldSetter(field, set_transitionrandompool_2);
            field = type.GetField("transitionrepeattime", flag);
            app.RegisterCLRFieldGetter(field, get_transitionrepeattime_3);
            app.RegisterCLRFieldSetter(field, set_transitionrepeattime_3);
            field = type.GetField("firststagerefeashtime", flag);
            app.RegisterCLRFieldGetter(field, get_firststagerefeashtime_4);
            app.RegisterCLRFieldSetter(field, set_firststagerefeashtime_4);
            field = type.GetField("statusswitch", flag);
            app.RegisterCLRFieldGetter(field, get_statusswitch_5);
            app.RegisterCLRFieldSetter(field, set_statusswitch_5);
            field = type.GetField("delaytime", flag);
            app.RegisterCLRFieldGetter(field, get_delaytime_6);
            app.RegisterCLRFieldSetter(field, set_delaytime_6);


        }



        static object get_transitionrandompoolimage_0(ref object o)
        {
            return ((Excel.ForeignInvasionParamConfig)o).transitionrandompoolimage;
        }
        static void set_transitionrandompoolimage_0(ref object o, object v)
        {
            ((Excel.ForeignInvasionParamConfig)o).transitionrandompoolimage = (System.String)v;
        }
        static object get_transitionrewardmaxnum_1(ref object o)
        {
            return ((Excel.ForeignInvasionParamConfig)o).transitionrewardmaxnum;
        }
        static void set_transitionrewardmaxnum_1(ref object o, object v)
        {
            ((Excel.ForeignInvasionParamConfig)o).transitionrewardmaxnum = (System.Int32)v;
        }
        static object get_transitionrandompool_2(ref object o)
        {
            return ((Excel.ForeignInvasionParamConfig)o).transitionrandompool;
        }
        static void set_transitionrandompool_2(ref object o, object v)
        {
            ((Excel.ForeignInvasionParamConfig)o).transitionrandompool = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_transitionrepeattime_3(ref object o)
        {
            return ((Excel.ForeignInvasionParamConfig)o).transitionrepeattime;
        }
        static void set_transitionrepeattime_3(ref object o, object v)
        {
            ((Excel.ForeignInvasionParamConfig)o).transitionrepeattime = (System.Int32)v;
        }
        static object get_firststagerefeashtime_4(ref object o)
        {
            return ((Excel.ForeignInvasionParamConfig)o).firststagerefeashtime;
        }
        static void set_firststagerefeashtime_4(ref object o, object v)
        {
            ((Excel.ForeignInvasionParamConfig)o).firststagerefeashtime = (System.Int32)v;
        }
        static object get_statusswitch_5(ref object o)
        {
            return ((Excel.ForeignInvasionParamConfig)o).statusswitch;
        }
        static void set_statusswitch_5(ref object o, object v)
        {
            ((Excel.ForeignInvasionParamConfig)o).statusswitch = (System.Single)v;
        }
        static object get_delaytime_6(ref object o)
        {
            return ((Excel.ForeignInvasionParamConfig)o).delaytime;
        }
        static void set_delaytime_6(ref object o, object v)
        {
            ((Excel.ForeignInvasionParamConfig)o).delaytime = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
