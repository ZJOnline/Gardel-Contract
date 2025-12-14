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
    unsafe class Excel_TrainingLuckCard_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TrainingLuckCard);

            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_0);
            app.RegisterCLRFieldSetter(field, set_desc_0);
            field = type.GetField("cost1", flag);
            app.RegisterCLRFieldGetter(field, get_cost1_1);
            app.RegisterCLRFieldSetter(field, set_cost1_1);
            field = type.GetField("cost3", flag);
            app.RegisterCLRFieldGetter(field, get_cost3_2);
            app.RegisterCLRFieldSetter(field, set_cost3_2);


        }



        static object get_desc_0(ref object o)
        {
            return ((Excel.TrainingLuckCard)o).desc;
        }
        static void set_desc_0(ref object o, object v)
        {
            ((Excel.TrainingLuckCard)o).desc = (System.Int32)v;
        }
        static object get_cost1_1(ref object o)
        {
            return ((Excel.TrainingLuckCard)o).cost1;
        }
        static void set_cost1_1(ref object o, object v)
        {
            ((Excel.TrainingLuckCard)o).cost1 = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_cost3_2(ref object o)
        {
            return ((Excel.TrainingLuckCard)o).cost3;
        }
        static void set_cost3_2(ref object o, object v)
        {
            ((Excel.TrainingLuckCard)o).cost3 = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
