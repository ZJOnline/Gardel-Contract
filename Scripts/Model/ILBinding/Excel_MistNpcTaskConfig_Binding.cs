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
    unsafe class Excel_MistNpcTaskConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MistNpcTaskConfig);

            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_0);
            app.RegisterCLRFieldSetter(field, set_desc_0);
            field = type.GetField("targetdesc", flag);
            app.RegisterCLRFieldGetter(field, get_targetdesc_1);
            app.RegisterCLRFieldSetter(field, set_targetdesc_1);
            field = type.GetField("targetcount", flag);
            app.RegisterCLRFieldGetter(field, get_targetcount_2);
            app.RegisterCLRFieldSetter(field, set_targetcount_2);
            field = type.GetField("finishrewrad", flag);
            app.RegisterCLRFieldGetter(field, get_finishrewrad_3);
            app.RegisterCLRFieldSetter(field, set_finishrewrad_3);


        }



        static object get_desc_0(ref object o)
        {
            return ((Excel.MistNpcTaskConfig)o).desc;
        }
        static void set_desc_0(ref object o, object v)
        {
            ((Excel.MistNpcTaskConfig)o).desc = (System.Int32)v;
        }
        static object get_targetdesc_1(ref object o)
        {
            return ((Excel.MistNpcTaskConfig)o).targetdesc;
        }
        static void set_targetdesc_1(ref object o, object v)
        {
            ((Excel.MistNpcTaskConfig)o).targetdesc = (System.Int32)v;
        }
        static object get_targetcount_2(ref object o)
        {
            return ((Excel.MistNpcTaskConfig)o).targetcount;
        }
        static void set_targetcount_2(ref object o, object v)
        {
            ((Excel.MistNpcTaskConfig)o).targetcount = (System.Int32)v;
        }
        static object get_finishrewrad_3(ref object o)
        {
            return ((Excel.MistNpcTaskConfig)o).finishrewrad;
        }
        static void set_finishrewrad_3(ref object o, object v)
        {
            ((Excel.MistNpcTaskConfig)o).finishrewrad = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
