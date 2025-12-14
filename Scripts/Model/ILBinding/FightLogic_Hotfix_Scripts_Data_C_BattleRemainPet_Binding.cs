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
    unsafe class FightLogic_Hotfix_Scripts_Data_C_BattleRemainPet_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.Data.C_BattleRemainPet);

            field = type.GetField("petId", flag);
            app.RegisterCLRFieldGetter(field, get_petId_0);
            app.RegisterCLRFieldSetter(field, set_petId_0);
            field = type.GetField("camp", flag);
            app.RegisterCLRFieldGetter(field, get_camp_1);
            app.RegisterCLRFieldSetter(field, set_camp_1);
            field = type.GetField("remainHpRate", flag);
            app.RegisterCLRFieldGetter(field, get_remainHpRate_2);
            app.RegisterCLRFieldSetter(field, set_remainHpRate_2);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }



        static object get_petId_0(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_BattleRemainPet)o).petId;
        }
        static void set_petId_0(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_BattleRemainPet)o).petId = (System.String)v;
        }
        static object get_camp_1(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_BattleRemainPet)o).camp;
        }
        static void set_camp_1(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_BattleRemainPet)o).camp = (FightLogic_Hotfix.Scripts.Data.CampEnum)v;
        }
        static object get_remainHpRate_2(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Data.C_BattleRemainPet)o).remainHpRate;
        }
        static void set_remainHpRate_2(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Data.C_BattleRemainPet)o).remainHpRate = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new FightLogic_Hotfix.Scripts.Data.C_BattleRemainPet();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
