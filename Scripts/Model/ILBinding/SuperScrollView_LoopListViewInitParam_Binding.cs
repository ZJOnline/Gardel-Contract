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
    unsafe class SuperScrollView_LoopListViewInitParam_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(SuperScrollView.LoopListViewInitParam);
            args = new Type[]{};
            method = type.GetMethod("CopyDefaultInitParam", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CopyDefaultInitParam_0);

            field = type.GetField("mSnapVecThreshold", flag);
            app.RegisterCLRFieldGetter(field, get_mSnapVecThreshold_0);
            app.RegisterCLRFieldSetter(field, set_mSnapVecThreshold_0);
            field = type.GetField("mItemDefaultWithPaddingSize", flag);
            app.RegisterCLRFieldGetter(field, get_mItemDefaultWithPaddingSize_1);
            app.RegisterCLRFieldSetter(field, set_mItemDefaultWithPaddingSize_1);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* CopyDefaultInitParam_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = SuperScrollView.LoopListViewInitParam.CopyDefaultInitParam();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_mSnapVecThreshold_0(ref object o)
        {
            return ((SuperScrollView.LoopListViewInitParam)o).mSnapVecThreshold;
        }
        static void set_mSnapVecThreshold_0(ref object o, object v)
        {
            ((SuperScrollView.LoopListViewInitParam)o).mSnapVecThreshold = (System.Single)v;
        }
        static object get_mItemDefaultWithPaddingSize_1(ref object o)
        {
            return ((SuperScrollView.LoopListViewInitParam)o).mItemDefaultWithPaddingSize;
        }
        static void set_mItemDefaultWithPaddingSize_1(ref object o, object v)
        {
            ((SuperScrollView.LoopListViewInitParam)o).mItemDefaultWithPaddingSize = (System.Single)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new SuperScrollView.LoopListViewInitParam();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
