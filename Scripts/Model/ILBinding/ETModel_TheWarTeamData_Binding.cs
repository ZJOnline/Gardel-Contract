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
    unsafe class ETModel_TheWarTeamData_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(ETModel.TheWarTeamData);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetOnlySkillIdBySlotId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetOnlySkillIdBySlotId_0);
            args = new Type[]{typeof(ETModel.TheWarPetInfo)};
            method = type.GetMethod("CheckIsInTeam", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CheckIsInTeam_1);
            args = new Type[]{};
            method = type.GetMethod("get_TeamType", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_TeamType_2);
            args = new Type[]{};
            method = type.GetMethod("GetTeamSlotList", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetTeamSlotList_3);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetSkillIdBySlotId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetSkillIdBySlotId_4);
            args = new Type[]{};
            method = type.GetMethod("get_IndexInTeamList", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IndexInTeamList_5);
            args = new Type[]{};
            method = type.GetMethod("get_TeamName", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_TeamName_6);

            field = type.GetField("m_petSlotList", flag);
            app.RegisterCLRFieldGetter(field, get_m_petSlotList_0);
            app.RegisterCLRFieldSetter(field, set_m_petSlotList_0);
            field = type.GetField("m_skillInsideList", flag);
            app.RegisterCLRFieldGetter(field, get_m_skillInsideList_1);
            app.RegisterCLRFieldSetter(field, set_m_skillInsideList_1);
            field = type.GetField("SkillEquipUpdate", flag);
            app.RegisterCLRFieldGetter(field, get_SkillEquipUpdate_2);
            app.RegisterCLRFieldSetter(field, set_SkillEquipUpdate_2);


        }


        static StackObject* GetOnlySkillIdBySlotId_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @slotIndex = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarTeamData instance_of_this_method = (ETModel.TheWarTeamData)typeof(ETModel.TheWarTeamData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetOnlySkillIdBySlotId(@slotIndex);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* CheckIsInTeam_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarPetInfo @petInfo = (ETModel.TheWarPetInfo)typeof(ETModel.TheWarPetInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarTeamData instance_of_this_method = (ETModel.TheWarTeamData)typeof(ETModel.TheWarTeamData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.CheckIsInTeam(@petInfo);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_TeamType_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarTeamData instance_of_this_method = (ETModel.TheWarTeamData)typeof(ETModel.TheWarTeamData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.TeamType;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetTeamSlotList_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarTeamData instance_of_this_method = (ETModel.TheWarTeamData)typeof(ETModel.TheWarTeamData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetTeamSlotList();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetSkillIdBySlotId_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @slotIndex = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            ETModel.TheWarTeamData instance_of_this_method = (ETModel.TheWarTeamData)typeof(ETModel.TheWarTeamData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetSkillIdBySlotId(@slotIndex);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_IndexInTeamList_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarTeamData instance_of_this_method = (ETModel.TheWarTeamData)typeof(ETModel.TheWarTeamData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IndexInTeamList;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_TeamName_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.TheWarTeamData instance_of_this_method = (ETModel.TheWarTeamData)typeof(ETModel.TheWarTeamData).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.TeamName;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }


        static object get_m_petSlotList_0(ref object o)
        {
            return ((ETModel.TheWarTeamData)o).m_petSlotList;
        }
        static void set_m_petSlotList_0(ref object o, object v)
        {
            ((ETModel.TheWarTeamData)o).m_petSlotList = (System.Collections.Generic.List<ETModel.TheWarTeamData.TeamSlot>)v;
        }
        static object get_m_skillInsideList_1(ref object o)
        {
            return ((ETModel.TheWarTeamData)o).m_skillInsideList;
        }
        static void set_m_skillInsideList_1(ref object o, object v)
        {
            ((ETModel.TheWarTeamData)o).m_skillInsideList = (System.Collections.Generic.List<ETModel.TheWarTeamData.TeamSkill>)v;
        }
        static object get_SkillEquipUpdate_2(ref object o)
        {
            return ((ETModel.TheWarTeamData)o).SkillEquipUpdate;
        }
        static void set_SkillEquipUpdate_2(ref object o, object v)
        {
            ((ETModel.TheWarTeamData)o).SkillEquipUpdate = (System.Action)v;
        }


    }
}
