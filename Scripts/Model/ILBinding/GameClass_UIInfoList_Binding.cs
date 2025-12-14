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
    unsafe class GameClass_UIInfoList_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.UIInfoList);
            args = new Type[]{typeof(System.String)};
            method = type.GetMethod("GetUIViewModelInfoByTypeName", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetUIViewModelInfoByTypeName_0);
            args = new Type[]{typeof(System.String)};
            method = type.GetMethod("GetUIControllerInfoByTypeName", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetUIControllerInfoByTypeName_1);
            args = new Type[]{typeof(System.String)};
            method = type.GetMethod("GetUIControllerInfoByAssetNameKey", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetUIControllerInfoByAssetNameKey_2);

            field = type.GetField("UIList", flag);
            app.RegisterCLRFieldGetter(field, get_UIList_0);
            app.RegisterCLRFieldSetter(field, set_UIList_0);


        }


        static StackObject* GetUIViewModelInfoByTypeName_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @typeName = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.UIInfoList instance_of_this_method = (GameClass.UIInfoList)typeof(GameClass.UIInfoList).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetUIViewModelInfoByTypeName(@typeName);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetUIControllerInfoByTypeName_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @typeName = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.UIInfoList instance_of_this_method = (GameClass.UIInfoList)typeof(GameClass.UIInfoList).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetUIControllerInfoByTypeName(@typeName);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetUIControllerInfoByAssetNameKey_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @assetName = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.UIInfoList instance_of_this_method = (GameClass.UIInfoList)typeof(GameClass.UIInfoList).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetUIControllerInfoByAssetNameKey(@assetName);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_UIList_0(ref object o)
        {
            return ((GameClass.UIInfoList)o).UIList;
        }
        static void set_UIList_0(ref object o, object v)
        {
            ((GameClass.UIInfoList)o).UIList = (System.Collections.Generic.List<GameClass.UIViewModelInfo>)v;
        }


    }
}
