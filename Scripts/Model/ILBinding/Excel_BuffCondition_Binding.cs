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
    unsafe class Excel_BuffCondition_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.BuffCondition);

            field = type.GetField("pettype", flag);
            app.RegisterCLRFieldGetter(field, get_pettype_0);
            app.RegisterCLRFieldSetter(field, set_pettype_0);
            field = type.GetField("petclass", flag);
            app.RegisterCLRFieldGetter(field, get_petclass_1);
            app.RegisterCLRFieldSetter(field, set_petclass_1);
            field = type.GetField("onbattleindex", flag);
            app.RegisterCLRFieldGetter(field, get_onbattleindex_2);
            app.RegisterCLRFieldSetter(field, set_onbattleindex_2);


        }



        static object get_pettype_0(ref object o)
        {
            return ((Excel.BuffCondition)o).pettype;
        }
        static void set_pettype_0(ref object o, object v)
        {
            ((Excel.BuffCondition)o).pettype = (System.Int32)v;
        }
        static object get_petclass_1(ref object o)
        {
            return ((Excel.BuffCondition)o).petclass;
        }
        static void set_petclass_1(ref object o, object v)
        {
            ((Excel.BuffCondition)o).petclass = (System.Int32)v;
        }
        static object get_onbattleindex_2(ref object o)
        {
            return ((Excel.BuffCondition)o).onbattleindex;
        }
        static void set_onbattleindex_2(ref object o, object v)
        {
            ((Excel.BuffCondition)o).onbattleindex = (System.Int32)v;
        }


    }
}
