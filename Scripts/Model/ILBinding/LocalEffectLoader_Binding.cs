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
    unsafe class LocalEffectLoader_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::LocalEffectLoader);
            args = new Type[]{typeof(GameClass.EnumGameLanguage)};
            method = type.GetMethod("GetConfigByLanguage", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetConfigByLanguage_0);

            field = type.GetField("LocalizieEffect", flag);
            app.RegisterCLRFieldGetter(field, get_LocalizieEffect_0);
            app.RegisterCLRFieldSetter(field, set_LocalizieEffect_0);
            field = type.GetField("ReleaseEffect", flag);
            app.RegisterCLRFieldGetter(field, get_ReleaseEffect_1);
            app.RegisterCLRFieldSetter(field, set_ReleaseEffect_1);


        }


        static StackObject* GetConfigByLanguage_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.EnumGameLanguage @lang = (GameClass.EnumGameLanguage)typeof(GameClass.EnumGameLanguage).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::LocalEffectLoader instance_of_this_method = (global::LocalEffectLoader)typeof(global::LocalEffectLoader).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetConfigByLanguage(@lang);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_LocalizieEffect_0(ref object o)
        {
            return global::LocalEffectLoader.LocalizieEffect;
        }
        static void set_LocalizieEffect_0(ref object o, object v)
        {
            global::LocalEffectLoader.LocalizieEffect = (System.Func<global::LocalEffectLoader, UnityEngine.GameObject>)v;
        }
        static object get_ReleaseEffect_1(ref object o)
        {
            return global::LocalEffectLoader.ReleaseEffect;
        }
        static void set_ReleaseEffect_1(ref object o, object v)
        {
            global::LocalEffectLoader.ReleaseEffect = (System.Action<UnityEngine.GameObject>)v;
        }


    }
}
