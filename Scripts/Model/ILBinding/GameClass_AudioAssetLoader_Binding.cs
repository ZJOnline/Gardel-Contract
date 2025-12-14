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
    unsafe class GameClass_AudioAssetLoader_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.AudioAssetLoader);
            args = new Type[]{};
            method = type.GetMethod("DisposeVoiceBundles", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, DisposeVoiceBundles_0);
            args = new Type[]{};
            method = type.GetMethod("DisposeGroupSFXBundles", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, DisposeGroupSFXBundles_1);
            args = new Type[]{};
            method = type.GetMethod("Init", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Init_2);

            field = type.GetField("GetAssetType", flag);
            app.RegisterCLRFieldGetter(field, get_GetAssetType_0);
            app.RegisterCLRFieldSetter(field, set_GetAssetType_0);
            field = type.GetField("GetGroupSFXBundleName", flag);
            app.RegisterCLRFieldGetter(field, get_GetGroupSFXBundleName_1);
            app.RegisterCLRFieldSetter(field, set_GetGroupSFXBundleName_1);

            args = new Type[]{typeof(ETModel.ResourcesComponent)};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* DisposeVoiceBundles_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.AudioAssetLoader instance_of_this_method = (GameClass.AudioAssetLoader)typeof(GameClass.AudioAssetLoader).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.DisposeVoiceBundles();

            return __ret;
        }

        static StackObject* DisposeGroupSFXBundles_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.AudioAssetLoader instance_of_this_method = (GameClass.AudioAssetLoader)typeof(GameClass.AudioAssetLoader).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.DisposeGroupSFXBundles();

            return __ret;
        }

        static StackObject* Init_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.AudioAssetLoader instance_of_this_method = (GameClass.AudioAssetLoader)typeof(GameClass.AudioAssetLoader).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.Init();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_GetAssetType_0(ref object o)
        {
            return GameClass.AudioAssetLoader.GetAssetType;
        }
        static void set_GetAssetType_0(ref object o, object v)
        {
            GameClass.AudioAssetLoader.GetAssetType = (System.Func<System.String, GameClass.AudioAssetLoader.AudioAssetType>)v;
        }
        static object get_GetGroupSFXBundleName_1(ref object o)
        {
            return GameClass.AudioAssetLoader.GetGroupSFXBundleName;
        }
        static void set_GetGroupSFXBundleName_1(ref object o, object v)
        {
            GameClass.AudioAssetLoader.GetGroupSFXBundleName = (System.Func<System.String, System.String>)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);
            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.ResourcesComponent @resCom = (ETModel.ResourcesComponent)typeof(ETModel.ResourcesComponent).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = new GameClass.AudioAssetLoader(@resCom);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
