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
    unsafe class ETModel_TheWarItem_Binding_BuffDescribtor_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(ETModel.TheWarItem.BuffDescribtor);
            args = new Type[]{typeof(System.Collections.Generic.IEnumerable<ETModel.TheWarItem.BuffDescribtor>[])};
            method = type.GetMethod("MergeBuff", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, MergeBuff_0);

            field = type.GetField("BuffId", flag);
            app.RegisterCLRFieldGetter(field, get_BuffId_0);
            app.RegisterCLRFieldSetter(field, set_BuffId_0);
            field = type.GetField("Att", flag);
            app.RegisterCLRFieldGetter(field, get_Att_1);
            app.RegisterCLRFieldSetter(field, set_Att_1);
            field = type.GetField("IsPerValue", flag);
            app.RegisterCLRFieldGetter(field, get_IsPerValue_2);
            app.RegisterCLRFieldSetter(field, set_IsPerValue_2);
            field = type.GetField("Value", flag);
            app.RegisterCLRFieldGetter(field, get_Value_3);
            app.RegisterCLRFieldSetter(field, set_Value_3);


        }


        static StackObject* MergeBuff_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Collections.Generic.IEnumerable<ETModel.TheWarItem.BuffDescribtor>[] @subList = (System.Collections.Generic.IEnumerable<ETModel.TheWarItem.BuffDescribtor>[])typeof(System.Collections.Generic.IEnumerable<ETModel.TheWarItem.BuffDescribtor>[]).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = ETModel.TheWarItem.BuffDescribtor.MergeBuff(@subList);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_BuffId_0(ref object o)
        {
            return ((ETModel.TheWarItem.BuffDescribtor)o).BuffId;
        }
        static void set_BuffId_0(ref object o, object v)
        {
            ((ETModel.TheWarItem.BuffDescribtor)o).BuffId = (System.Int32)v;
        }
        static object get_Att_1(ref object o)
        {
            return ((ETModel.TheWarItem.BuffDescribtor)o).Att;
        }
        static void set_Att_1(ref object o, object v)
        {
            ((ETModel.TheWarItem.BuffDescribtor)o).Att = (System.Int32)v;
        }
        static object get_IsPerValue_2(ref object o)
        {
            return ((ETModel.TheWarItem.BuffDescribtor)o).IsPerValue;
        }
        static void set_IsPerValue_2(ref object o, object v)
        {
            ((ETModel.TheWarItem.BuffDescribtor)o).IsPerValue = (System.Boolean)v;
        }
        static object get_Value_3(ref object o)
        {
            return ((ETModel.TheWarItem.BuffDescribtor)o).Value;
        }
        static void set_Value_3(ref object o, object v)
        {
            ((ETModel.TheWarItem.BuffDescribtor)o).Value = (System.Single)v;
        }


    }
}
