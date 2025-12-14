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
    unsafe class ETModel_ItemTechSet_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(ETModel.ItemTechSet);
            args = new Type[]{typeof(ETModel.Proto.TheWarItemPos)};
            method = type.GetMethod("GetFixItem", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetFixItem_0);
            args = new Type[]{};
            method = type.GetMethod("GetSkill", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetSkill_1);
            args = new Type[]{};
            method = type.GetMethod("GetBaseBuff", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetBaseBuff_2);
            args = new Type[]{typeof(ETModel.Proto.TheWarItemPos)};
            method = type.GetMethod("GetEquipItemByPos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetEquipItemByPos_3);
            args = new Type[]{};
            method = type.GetMethod("get_EnableLevelUp", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_EnableLevelUp_4);
            args = new Type[]{};
            method = type.GetMethod("get_TechRaceType", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_TechRaceType_5);
            args = new Type[]{};
            method = type.GetMethod("get_Level", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_Level_6);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("set_Level", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_Level_7);
            args = new Type[]{};
            method = type.GetMethod("UpdateFixVirtualItem", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, UpdateFixVirtualItem_8);
            args = new Type[]{};
            method = type.GetMethod("get_Config", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_Config_9);
            args = new Type[]{typeof(ETModel.TheWarItem)};
            method = type.GetMethod("Equip", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Equip_10);
            args = new Type[]{};
            method = type.GetMethod("GetLevelUpState", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetLevelUpState_11);
            args = new Type[]{};
            method = type.GetMethod("get_FightPower", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_FightPower_12);

            field = type.GetField("m_posItemInfo", flag);
            app.RegisterCLRFieldGetter(field, get_m_posItemInfo_0);
            app.RegisterCLRFieldSetter(field, set_m_posItemInfo_0);
            field = type.GetField("m_host", flag);
            app.RegisterCLRFieldGetter(field, get_m_host_1);
            app.RegisterCLRFieldSetter(field, set_m_host_1);


        }


        static StackObject* GetFixItem_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.Proto.TheWarItemPos @specialPos = (ETModel.Proto.TheWarItemPos)typeof(ETModel.Proto.TheWarItemPos).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.ItemTechSet instance_of_this_method = (ETModel.ItemTechSet)typeof(ETModel.ItemTechSet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetFixItem(@specialPos);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetSkill_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.ItemTechSet instance_of_this_method = (ETModel.ItemTechSet)typeof(ETModel.ItemTechSet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetSkill();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetBaseBuff_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.ItemTechSet instance_of_this_method = (ETModel.ItemTechSet)typeof(ETModel.ItemTechSet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetBaseBuff();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetEquipItemByPos_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.Proto.TheWarItemPos @pos = (ETModel.Proto.TheWarItemPos)typeof(ETModel.Proto.TheWarItemPos).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.ItemTechSet instance_of_this_method = (ETModel.ItemTechSet)typeof(ETModel.ItemTechSet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetEquipItemByPos(@pos);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_EnableLevelUp_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.ItemTechSet instance_of_this_method = (ETModel.ItemTechSet)typeof(ETModel.ItemTechSet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.EnableLevelUp;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_TechRaceType_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.ItemTechSet instance_of_this_method = (ETModel.ItemTechSet)typeof(ETModel.ItemTechSet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.TechRaceType;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_Level_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.ItemTechSet instance_of_this_method = (ETModel.ItemTechSet)typeof(ETModel.ItemTechSet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.Level;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* set_Level_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @value = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.ItemTechSet instance_of_this_method = (ETModel.ItemTechSet)typeof(ETModel.ItemTechSet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Level = value;

            return __ret;
        }

        static StackObject* UpdateFixVirtualItem_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.ItemTechSet instance_of_this_method = (ETModel.ItemTechSet)typeof(ETModel.ItemTechSet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.UpdateFixVirtualItem();

            return __ret;
        }

        static StackObject* get_Config_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.ItemTechSet instance_of_this_method = (ETModel.ItemTechSet)typeof(ETModel.ItemTechSet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.Config;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* Equip_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarItem @theWarItem = (ETModel.TheWarItem)typeof(ETModel.TheWarItem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.ItemTechSet instance_of_this_method = (ETModel.ItemTechSet)typeof(ETModel.ItemTechSet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Equip(@theWarItem);

            return __ret;
        }

        static StackObject* GetLevelUpState_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.ItemTechSet instance_of_this_method = (ETModel.ItemTechSet)typeof(ETModel.ItemTechSet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetLevelUpState();

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_FightPower_12(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.ItemTechSet instance_of_this_method = (ETModel.ItemTechSet)typeof(ETModel.ItemTechSet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.FightPower;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }


        static object get_m_posItemInfo_0(ref object o)
        {
            return ((ETModel.ItemTechSet)o).m_posItemInfo;
        }
        static void set_m_posItemInfo_0(ref object o, object v)
        {
            ((ETModel.ItemTechSet)o).m_posItemInfo = (System.Collections.Generic.Dictionary<ETModel.Proto.TheWarItemPos, System.String>)v;
        }
        static object get_m_host_1(ref object o)
        {
            return ((ETModel.ItemTechSet)o).m_host;
        }
        static void set_m_host_1(ref object o, object v)
        {
            ((ETModel.ItemTechSet)o).m_host = (ETModel.TheWarItemPool)v;
        }


    }
}
