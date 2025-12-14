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
    unsafe class ETModel_TheWarItemPool_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(ETModel.TheWarItemPool);
            args = new Type[]{};
            method = type.GetMethod("GetAllItems", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetAllItems_0);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetItemCountByCfgId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetItemCountByCfgId_1);
            args = new Type[]{typeof(System.String)};
            method = type.GetMethod("RemoveItem", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, RemoveItem_2);
            args = new Type[]{};
            method = type.GetMethod("UpdateRedNoticeState_CanMerge", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UpdateRedNoticeState_CanMerge_3);
            args = new Type[]{typeof(FightLogic_Hotfix.Scripts.Skill.PetClass)};
            method = type.GetMethod("GetTechDataByProType", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetTechDataByProType_4);
            args = new Type[]{};
            method = type.GetMethod("UpdateRedNoticeState_CanLevelUp", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UpdateRedNoticeState_CanLevelUp_5);

            field = type.GetField("classEnumName", flag);
            app.RegisterCLRFieldGetter(field, get_classEnumName_0);


        }


        static StackObject* GetAllItems_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarItemPool instance_of_this_method = (ETModel.TheWarItemPool)typeof(ETModel.TheWarItemPool).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetAllItems();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetItemCountByCfgId_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @cfgId = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarItemPool instance_of_this_method = (ETModel.TheWarItemPool)typeof(ETModel.TheWarItemPool).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetItemCountByCfgId(@cfgId);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* RemoveItem_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @itemIdx = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarItemPool instance_of_this_method = (ETModel.TheWarItemPool)typeof(ETModel.TheWarItemPool).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.RemoveItem(@itemIdx);

            return __ret;
        }

        static StackObject* UpdateRedNoticeState_CanMerge_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarItemPool instance_of_this_method = (ETModel.TheWarItemPool)typeof(ETModel.TheWarItemPool).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.UpdateRedNoticeState_CanMerge();

            return __ret;
        }

        static StackObject* GetTechDataByProType_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Skill.PetClass @proType = (FightLogic_Hotfix.Scripts.Skill.PetClass)typeof(FightLogic_Hotfix.Scripts.Skill.PetClass).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarItemPool instance_of_this_method = (ETModel.TheWarItemPool)typeof(ETModel.TheWarItemPool).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetTechDataByProType(@proType);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* UpdateRedNoticeState_CanLevelUp_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarItemPool instance_of_this_method = (ETModel.TheWarItemPool)typeof(ETModel.TheWarItemPool).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.UpdateRedNoticeState_CanLevelUp();

            return __ret;
        }


        static object get_classEnumName_0(ref object o)
        {
            return ETModel.TheWarItemPool.classEnumName;
        }


    }
}
