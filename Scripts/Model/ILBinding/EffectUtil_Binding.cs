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
    unsafe class EffectUtil_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(global::EffectUtil);
            args = new Type[]{typeof(System.Int64), typeof(System.Int32)};
            method = type.GetMethod("CreateIgnorPlayTimeSpaceEffect", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CreateIgnorPlayTimeSpaceEffect_0);
            args = new Type[]{typeof(System.Int64), typeof(System.Int32), typeof(System.Single), typeof(System.Boolean)};
            method = type.GetMethod("CreateBodyEffect", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CreateBodyEffect_1);


        }


        static StackObject* CreateIgnorPlayTimeSpaceEffect_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @effectId = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int64 @hostGid = *(long*)&ptr_of_this_method->Value;


            var result_of_this_method = global::EffectUtil.CreateIgnorPlayTimeSpaceEffect(@hostGid, @effectId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CreateBodyEffect_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 4);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isFollowVisible = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Single @timeScale = *(float*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Int32 @effectId = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            System.Int64 @casterGid = *(long*)&ptr_of_this_method->Value;


            var result_of_this_method = global::EffectUtil.CreateBodyEffect(@casterGid, @effectId, @timeScale, @isFollowVisible);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }



    }
}
