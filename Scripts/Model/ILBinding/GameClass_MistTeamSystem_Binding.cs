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
    unsafe class GameClass_MistTeamSystem_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            Type[] args;
            Type type = typeof(GameClass.MistTeamSystem);
            args = new Type[]{typeof(GameClass.BattlePlayerInfo)};
            method = type.GetMethod("SendInviteJoinTeam", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SendInviteJoinTeam_0);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("SendApplicationTeam", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SendApplicationTeam_1);
            args = new Type[]{typeof(ETModel.Proto.SC_ApplyToMistTeamRet)};
            method = type.GetMethod("AcceptJoinTeam", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, AcceptJoinTeam_2);
            args = new Type[]{typeof(ETModel.Proto.SC_InviteJoinMistTeamRet)};
            method = type.GetMethod("AcceptJoinTeamInvation", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, AcceptJoinTeamInvation_3);
            args = new Type[]{typeof(ETModel.Proto.SC_ApplyToMistTeamRet)};
            method = type.GetMethod("RefuseJoinTeam", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, RefuseJoinTeam_4);
            args = new Type[]{typeof(ETModel.Proto.SC_InviteJoinMistTeamRet)};
            method = type.GetMethod("RefuseJoinTeamInvation", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, RefuseJoinTeamInvation_5);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("IsTeamMate", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, IsTeamMate_6);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("JoinTeam", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, JoinTeam_7);
            args = new Type[]{};
            method = type.GetMethod("CreateTeam", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CreateTeam_8);
            args = new Type[]{typeof(System.Boolean)};
            method = type.GetMethod("set_AcceptInvite", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_AcceptInvite_9);
            args = new Type[]{};
            method = type.GetMethod("get_AcceptInvite", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_AcceptInvite_10);
            args = new Type[]{};
            method = type.GetMethod("LeaveTeam", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, LeaveTeam_11);
            args = new Type[]{};
            method = type.GetMethod("get_TeamAttIncrease", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_TeamAttIncrease_12);
            args = new Type[]{};
            method = type.GetMethod("get_LeaderPlayerId", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_LeaderPlayerId_13);
            args = new Type[]{typeof(System.Int64)};
            method = type.GetMethod("KickoutTeammate", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, KickoutTeammate_14);


        }


        static StackObject* SendInviteJoinTeam_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.BattlePlayerInfo @m_dataContext = (GameClass.BattlePlayerInfo)typeof(GameClass.BattlePlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SendInviteJoinTeam(@m_dataContext);

            return __ret;
        }

        static StackObject* SendApplicationTeam_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @idx = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.SendApplicationTeam(@idx);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* AcceptJoinTeam_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.Proto.SC_ApplyToMistTeamRet @currentRequestInfo = (ETModel.Proto.SC_ApplyToMistTeamRet)typeof(ETModel.Proto.SC_ApplyToMistTeamRet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.AcceptJoinTeam(@currentRequestInfo);

            return __ret;
        }

        static StackObject* AcceptJoinTeamInvation_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.Proto.SC_InviteJoinMistTeamRet @currentInvationInfo = (ETModel.Proto.SC_InviteJoinMistTeamRet)typeof(ETModel.Proto.SC_InviteJoinMistTeamRet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.AcceptJoinTeamInvation(@currentInvationInfo);

            return __ret;
        }

        static StackObject* RefuseJoinTeam_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.Proto.SC_ApplyToMistTeamRet @currentRequestInfo = (ETModel.Proto.SC_ApplyToMistTeamRet)typeof(ETModel.Proto.SC_ApplyToMistTeamRet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.RefuseJoinTeam(@currentRequestInfo);

            return __ret;
        }

        static StackObject* RefuseJoinTeamInvation_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.Proto.SC_InviteJoinMistTeamRet @currentInvationInfo = (ETModel.Proto.SC_InviteJoinMistTeamRet)typeof(ETModel.Proto.SC_InviteJoinMistTeamRet).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.RefuseJoinTeamInvation(@currentInvationInfo);

            return __ret;
        }

        static StackObject* IsTeamMate_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @playerId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsTeamMate(@playerId);

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* JoinTeam_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @teamId = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.JoinTeam(@teamId);

            return __ret;
        }

        static StackObject* CreateTeam_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.CreateTeam();

            return __ret;
        }

        static StackObject* set_AcceptInvite_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @value = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.AcceptInvite = value;

            return __ret;
        }

        static StackObject* get_AcceptInvite_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.AcceptInvite;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* LeaveTeam_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.LeaveTeam();

            return __ret;
        }

        static StackObject* get_TeamAttIncrease_12(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.TeamAttIncrease;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* get_LeaderPlayerId_13(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.LeaderPlayerId;

            __ret->ObjectType = ObjectTypes.Long;
            *(long*)&__ret->Value = result_of_this_method;
            return __ret + 1;
        }

        static StackObject* KickoutTeammate_14(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int64 @memberId = *(long*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistTeamSystem instance_of_this_method = (GameClass.MistTeamSystem)typeof(GameClass.MistTeamSystem).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.KickoutTeammate(@memberId);

            return __ret;
        }



    }
}
