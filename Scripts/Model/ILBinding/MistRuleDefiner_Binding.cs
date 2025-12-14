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
    unsafe class MistRuleDefiner_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::MistRuleDefiner);

            field = type.GetField("SelectedRuleKind", flag);
            app.RegisterCLRFieldGetter(field, get_SelectedRuleKind_0);
            app.RegisterCLRFieldSetter(field, set_SelectedRuleKind_0);


        }



        static object get_SelectedRuleKind_0(ref object o)
        {
            return ((global::MistRuleDefiner)o).SelectedRuleKind;
        }
        static void set_SelectedRuleKind_0(ref object o, object v)
        {
            ((global::MistRuleDefiner)o).SelectedRuleKind = (System.Collections.Generic.List<ETModel.Proto.EnumMistRuleKind>)v;
        }


    }
}
