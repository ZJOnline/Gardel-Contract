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
    unsafe class PropertyUtil_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(global::PropertyUtil);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetPropertyConfig", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetPropertyConfig_0);
            args = new Type[]{typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>), typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>), typeof(System.Collections.Generic.Dictionary<System.Int32, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)};
            method = type.GetMethod("AddPetProperty", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, AddPetProperty_1);
            args = new Type[]{typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>), typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>), typeof(System.Collections.Generic.Dictionary<System.Int32, System.Int64>)};
            method = type.GetMethod("AddPetProperty", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, AddPetProperty_2);
            args = new Type[]{typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>), typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)};
            method = type.GetMethod("GetFinalAttribute", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetFinalAttribute_3);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetPetBaseProperties", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetPetBaseProperties_4);
            args = new Type[]{typeof(System.Int32), typeof(System.Int32), typeof(System.Int32), typeof(System.Int32), typeof(System.Int32), typeof(System.Boolean)};
            method = type.GetMethod("PetAddADHRateData", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, PetAddADHRateData_5);
            args = new Type[]{typeof(System.Int32), typeof(System.Int32), typeof(System.Int32)};
            method = type.GetMethod("GetMonsterProperty", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetMonsterProperty_6);


        }


        static StackObject* GetPropertyConfig_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @propertyId = ptr_of_this_method->Value;


            var result_of_this_method = global::PropertyUtil.GetPropertyConfig(@propertyId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* AddPetProperty_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Collections.Generic.Dictionary<System.Int32, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64> @propertyDic = (System.Collections.Generic.Dictionary<System.Int32, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)typeof(System.Collections.Generic.Dictionary<System.Int32, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64> @persentDic = (System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64> @valueDic = (System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::PropertyUtil.AddPetProperty(@valueDic, @persentDic, @propertyDic);

            return __ret;
        }

        static StackObject* AddPetProperty_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Collections.Generic.Dictionary<System.Int32, System.Int64> @propertyDic = (System.Collections.Generic.Dictionary<System.Int32, System.Int64>)typeof(System.Collections.Generic.Dictionary<System.Int32, System.Int64>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64> @persentDic = (System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64> @valueDic = (System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            global::PropertyUtil.AddPetProperty(@valueDic, @persentDic, @propertyDic);

            return __ret;
        }

        static StackObject* GetFinalAttribute_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64> @persentDic = (System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64> @valueDic = (System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)typeof(System.Collections.Generic.Dictionary<FightLogic_Hotfix.Scripts.Data.AttributeEnum, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = global::PropertyUtil.GetFinalAttribute(@valueDic, @persentDic);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetPetBaseProperties_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @monsterCfgId = ptr_of_this_method->Value;


            var result_of_this_method = global::PropertyUtil.GetPetBaseProperties(@monsterCfgId);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* PetAddADHRateData_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 6);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @isMonster = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @propertyType = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Int32 @propertymodel = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            System.Int32 @addRate = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 5);
            System.Int32 @lvl = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 6);
            System.Int32 @baseValue = ptr_of_this_method->Value;


            var result_of_this_method = global::PropertyUtil.PetAddADHRateData(@baseValue, @lvl, @addRate, @propertymodel, @propertyType, @isMonster);

            __ret->ObjectType = ObjectTypes.Double;
            *(double*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* GetMonsterProperty_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @rarity = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Int32 @petLevel = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            System.Int32 @monsterCfgId = ptr_of_this_method->Value;


            var result_of_this_method = global::PropertyUtil.GetMonsterProperty(@monsterCfgId, @petLevel, @rarity);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }



    }
}
