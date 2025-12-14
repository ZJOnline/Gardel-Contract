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
    unsafe class FightLogic_Hotfix_Scripts_LogicObject_LogicObjectBase_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase);
            args = new Type[]{};
            method = type.GetMethod("get_Camp", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_Camp_0);
            args = new Type[]{};
            method = type.GetMethod("get_Gid", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_Gid_1);
            args = new Type[]{};
            method = type.GetMethod("get_LogicObjectType", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_LogicObjectType_2);
            args = new Type[]{};
            method = type.GetMethod("get_LogicPos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_LogicPos_3);
            args = new Type[]{};
            method = type.GetMethod("get_LogicPosX", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_LogicPosX_4);
            args = new Type[]{typeof(FightLogic_Hotfix.Scripts.Data.FaceDir)};
            method = type.GetMethod("FaceTo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, FaceTo_5);
            args = new Type[]{typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.FixVector3)};
            method = type.GetMethod("SetLogicPosOnly", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetLogicPosOnly_6);


        }


        static StackObject* get_Camp_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase instance_of_this_method = (FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase)typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.Camp;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_Gid_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase instance_of_this_method = (FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase)typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.Gid;

            __ret->ObjectType = ObjectTypes.Long;
            *(long*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_LogicObjectType_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase instance_of_this_method = (FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase)typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.LogicObjectType;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_LogicPos_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase instance_of_this_method = (FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase)typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.LogicPos;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_LogicPosX_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase instance_of_this_method = (FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase)typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.LogicPosX;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* FaceTo_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Hotfix.Scripts.Data.FaceDir @forward = (FightLogic_Hotfix.Scripts.Data.FaceDir)typeof(FightLogic_Hotfix.Scripts.Data.FaceDir).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase instance_of_this_method = (FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase)typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.FaceTo(@forward);

            return __ret;
        }

        static StackObject* SetLogicPosOnly_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            FightLogic_Model.Scripts.Core.Math.FixedPoint.FixVector3 @targetPos = (FightLogic_Model.Scripts.Core.Math.FixedPoint.FixVector3)typeof(FightLogic_Model.Scripts.Core.Math.FixedPoint.FixVector3).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase instance_of_this_method = (FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase)typeof(FightLogic_Hotfix.Scripts.LogicObject.LogicObjectBase).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetLogicPosOnly(@targetPos);

            return __ret;
        }



    }
}
