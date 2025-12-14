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
    unsafe class Excel_Achievement_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.Achievement);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("type", flag);
            app.RegisterCLRFieldGetter(field, get_type_1);
            app.RegisterCLRFieldSetter(field, set_type_1);
            field = type.GetField("addtiomcondition", flag);
            app.RegisterCLRFieldGetter(field, get_addtiomcondition_2);
            app.RegisterCLRFieldSetter(field, set_addtiomcondition_2);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_3);
            app.RegisterCLRFieldSetter(field, set_desc_3);
            field = type.GetField("targetcount", flag);
            app.RegisterCLRFieldGetter(field, get_targetcount_4);
            app.RegisterCLRFieldSetter(field, set_targetcount_4);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.Achievement)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.Achievement)o).id = (System.Int32)v;
        }
        static object get_type_1(ref object o)
        {
            return ((Excel.Achievement)o).type;
        }
        static void set_type_1(ref object o, object v)
        {
            ((Excel.Achievement)o).type = (System.Int32)v;
        }
        static object get_addtiomcondition_2(ref object o)
        {
            return ((Excel.Achievement)o).addtiomcondition;
        }
        static void set_addtiomcondition_2(ref object o, object v)
        {
            ((Excel.Achievement)o).addtiomcondition = (System.Int32)v;
        }
        static object get_desc_3(ref object o)
        {
            return ((Excel.Achievement)o).desc;
        }
        static void set_desc_3(ref object o, object v)
        {
            ((Excel.Achievement)o).desc = (System.Int32)v;
        }
        static object get_targetcount_4(ref object o)
        {
            return ((Excel.Achievement)o).targetcount;
        }
        static void set_targetcount_4(ref object o, object v)
        {
            ((Excel.Achievement)o).targetcount = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
