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
    unsafe class WishWellScene_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::WishWellScene);
            args = new Type[]{};
            method = type.GetMethod("HidePet", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, HidePet_0);
            args = new Type[]{};
            method = type.GetMethod("Dispose", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Dispose_1);
            args = new Type[]{typeof(System.Boolean)};
            method = type.GetMethod("DragEnd", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, DragEnd_2);
            args = new Type[]{};
            method = type.GetMethod("OnDrag", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, OnDrag_3);
            args = new Type[]{};
            method = type.GetMethod("get_FrontPetModel", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_FrontPetModel_4);
            args = new Type[]{typeof(global::UnitUIModel)};
            method = type.GetMethod("set_FrontPetModel", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_FrontPetModel_5);
            args = new Type[]{typeof(global::UnitUIModel[])};
            method = type.GetMethod("SetPet", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetPet_6);
            args = new Type[]{};
            method = type.GetMethod("PlayFrontPetEffect", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, PlayFrontPetEffect_7);

            field = type.GetField("OnClickPetModel", flag);
            app.RegisterCLRFieldGetter(field, get_OnClickPetModel_0);
            app.RegisterCLRFieldSetter(field, set_OnClickPetModel_0);
            field = type.GetField("m_PetModels", flag);
            app.RegisterCLRFieldGetter(field, get_m_PetModels_1);
            app.RegisterCLRFieldSetter(field, set_m_PetModels_1);
            field = type.GetField("Camera", flag);
            app.RegisterCLRFieldGetter(field, get_Camera_2);
            app.RegisterCLRFieldSetter(field, set_Camera_2);


        }


        static StackObject* HidePet_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::WishWellScene instance_of_this_method = (global::WishWellScene)typeof(global::WishWellScene).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.HidePet();

            return __ret;
        }

        static StackObject* Dispose_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::WishWellScene instance_of_this_method = (global::WishWellScene)typeof(global::WishWellScene).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Dispose();

            return __ret;
        }

        static StackObject* DragEnd_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @immediately = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::WishWellScene instance_of_this_method = (global::WishWellScene)typeof(global::WishWellScene).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.DragEnd(@immediately);

            return __ret;
        }

        static StackObject* OnDrag_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::WishWellScene instance_of_this_method = (global::WishWellScene)typeof(global::WishWellScene).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.OnDrag();

            return __ret;
        }

        static StackObject* get_FrontPetModel_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::WishWellScene instance_of_this_method = (global::WishWellScene)typeof(global::WishWellScene).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.FrontPetModel;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* set_FrontPetModel_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::UnitUIModel @value = (global::UnitUIModel)typeof(global::UnitUIModel).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::WishWellScene instance_of_this_method = (global::WishWellScene)typeof(global::WishWellScene).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.FrontPetModel = value;

            return __ret;
        }

        static StackObject* SetPet_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::UnitUIModel[] @petModels = (global::UnitUIModel[])typeof(global::UnitUIModel[]).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::WishWellScene instance_of_this_method = (global::WishWellScene)typeof(global::WishWellScene).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetPet(@petModels);

            return __ret;
        }

        static StackObject* PlayFrontPetEffect_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::WishWellScene instance_of_this_method = (global::WishWellScene)typeof(global::WishWellScene).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.PlayFrontPetEffect();

            return __ret;
        }


        static object get_OnClickPetModel_0(ref object o)
        {
            return ((global::WishWellScene)o).OnClickPetModel;
        }
        static void set_OnClickPetModel_0(ref object o, object v)
        {
            ((global::WishWellScene)o).OnClickPetModel = (System.Action<global::UnitUIModel>)v;
        }
        static object get_m_PetModels_1(ref object o)
        {
            return ((global::WishWellScene)o).m_PetModels;
        }
        static void set_m_PetModels_1(ref object o, object v)
        {
            ((global::WishWellScene)o).m_PetModels = (global::UnitUIModel[])v;
        }
        static object get_Camera_2(ref object o)
        {
            return ((global::WishWellScene)o).Camera;
        }
        static void set_Camera_2(ref object o, object v)
        {
            ((global::WishWellScene)o).Camera = (UnityEngine.Camera)v;
        }


    }
}
