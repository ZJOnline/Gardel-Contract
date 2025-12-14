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
    unsafe class FightLogic_Hotfix_Scripts_Data_C_CampExtendInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.Data.C_CampExtendInfo);

            field = type.GetField("OnBattlePetMaxNum", flag);
            app.RegisterCLRFieldGetter(field, get_OnBattlePetMaxNum_0);
            app.RegisterCLRFieldSetter(field, set_OnBattlePetMaxNum_0);
            field = type.GetField("extendProp", flag);
            app.RegisterCLRFieldGetter(field, get_extendProp_1);
            app.RegisterCLRFieldSetter(field, set_extendProp_1);
            field = type.GetField("extendBuff", flag);
            app.RegisterCLRFieldGetter(field, get_extendBuff_2);
            app.RegisterCLRFieldSetter(field, set_extendBuff_2);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }



        static object get_OnBattlePetMaxNum_0(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_CampExtendInfo)o).OnBattlePetMaxNum;
        }
        static void set_OnBattlePetMaxNum_0(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_CampExtendInfo)o).OnBattlePetMaxNum = (System.Int32)v;
        }
        static object get_extendProp_1(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_CampExtendInfo)o).extendProp;
        }
        static void set_extendProp_1(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_CampExtendInfo)o).extendProp = (System.Collections.Generic.Dictionary<System.Int32, FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64>)v;
        }
        static object get_extendBuff_2(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_CampExtendInfo)o).extendBuff;
        }
        static void set_extendBuff_2(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_CampExtendInfo)o).extendBuff = (FightLogic_Model.Scripts.Core.Math.DictList<System.Int32, System.Int32>)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new FightLogic_Hotfix.Scripts.Data.C_CampExtendInfo();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
