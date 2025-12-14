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
    unsafe class Excel_TrainingShop_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TrainingShop);

            field = type.GetField("itemid", flag);
            app.RegisterCLRFieldGetter(field, get_itemid_0);
            app.RegisterCLRFieldSetter(field, set_itemid_0);


        }



        static object get_itemid_0(ref object o)
        {
            return ((Excel.TrainingShop)o).itemid;
        }
        static void set_itemid_0(ref object o, object v)
        {
            ((Excel.TrainingShop)o).itemid = (System.Int32)v;
        }


    }
}
