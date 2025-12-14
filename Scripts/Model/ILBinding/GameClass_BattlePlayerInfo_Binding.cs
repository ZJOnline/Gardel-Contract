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
    unsafe class GameClass_BattlePlayerInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.BattlePlayerInfo);
            args = new Type[]{typeof(ETModel.Proto.MistPlayerInfo)};
            method = type.GetMethod("Parse", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Parse_0);

            field = type.GetField("PlayerId", flag);
            app.RegisterCLRFieldGetter(field, get_PlayerId_0);
            app.RegisterCLRFieldSetter(field, set_PlayerId_0);
            field = type.GetField("PlayerName", flag);
            app.RegisterCLRFieldGetter(field, get_PlayerName_1);
            app.RegisterCLRFieldSetter(field, set_PlayerName_1);
            field = type.GetField("IsValid", flag);
            app.RegisterCLRFieldGetter(field, get_IsValid_2);
            app.RegisterCLRFieldSetter(field, set_IsValid_2);
            field = type.GetField("AvatorId", flag);
            app.RegisterCLRFieldGetter(field, get_AvatorId_3);
            app.RegisterCLRFieldSetter(field, set_AvatorId_3);
            field = type.GetField("TeamId", flag);
            app.RegisterCLRFieldGetter(field, get_TeamId_4);
            app.RegisterCLRFieldSetter(field, set_TeamId_4);
            field = type.GetField("BattleValue", flag);
            app.RegisterCLRFieldGetter(field, get_BattleValue_5);
            app.RegisterCLRFieldSetter(field, set_BattleValue_5);
            field = type.GetField("AvatorBorderId", flag);
            app.RegisterCLRFieldGetter(field, get_AvatorBorderId_6);
            app.RegisterCLRFieldSetter(field, set_AvatorBorderId_6);
            field = type.GetField("AvatarRankIndex", flag);
            app.RegisterCLRFieldGetter(field, get_AvatarRankIndex_7);
            app.RegisterCLRFieldSetter(field, set_AvatarRankIndex_7);
            field = type.GetField("Score", flag);
            app.RegisterCLRFieldGetter(field, get_Score_8);
            app.RegisterCLRFieldSetter(field, set_Score_8);
            field = type.GetField("Level", flag);
            app.RegisterCLRFieldGetter(field, get_Level_9);
            app.RegisterCLRFieldSetter(field, set_Level_9);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* Parse_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.Proto.MistPlayerInfo @playerInfo = (ETModel.Proto.MistPlayerInfo)typeof(ETModel.Proto.MistPlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.BattlePlayerInfo instance_of_this_method = (GameClass.BattlePlayerInfo)typeof(GameClass.BattlePlayerInfo).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.Parse(@playerInfo);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_PlayerId_0(ref object o)
        {
            return ((GameClass.BattlePlayerInfo)o).PlayerId;
        }
        static void set_PlayerId_0(ref object o, object v)
        {
            ((GameClass.BattlePlayerInfo)o).PlayerId = (System.Int64)v;
        }
        static object get_PlayerName_1(ref object o)
        {
            return ((GameClass.BattlePlayerInfo)o).PlayerName;
        }
        static void set_PlayerName_1(ref object o, object v)
        {
            ((GameClass.BattlePlayerInfo)o).PlayerName = (System.String)v;
        }
        static object get_IsValid_2(ref object o)
        {
            return ((GameClass.BattlePlayerInfo)o).IsValid;
        }
        static void set_IsValid_2(ref object o, object v)
        {
            ((GameClass.BattlePlayerInfo)o).IsValid = (System.Boolean)v;
        }
        static object get_AvatorId_3(ref object o)
        {
            return ((GameClass.BattlePlayerInfo)o).AvatorId;
        }
        static void set_AvatorId_3(ref object o, object v)
        {
            ((GameClass.BattlePlayerInfo)o).AvatorId = (System.Int32)v;
        }
        static object get_TeamId_4(ref object o)
        {
            return ((GameClass.BattlePlayerInfo)o).TeamId;
        }
        static void set_TeamId_4(ref object o, object v)
        {
            ((GameClass.BattlePlayerInfo)o).TeamId = (System.Int32)v;
        }
        static object get_BattleValue_5(ref object o)
        {
            return ((GameClass.BattlePlayerInfo)o).BattleValue;
        }
        static void set_BattleValue_5(ref object o, object v)
        {
            ((GameClass.BattlePlayerInfo)o).BattleValue = (System.Int64)v;
        }
        static object get_AvatorBorderId_6(ref object o)
        {
            return ((GameClass.BattlePlayerInfo)o).AvatorBorderId;
        }
        static void set_AvatorBorderId_6(ref object o, object v)
        {
            ((GameClass.BattlePlayerInfo)o).AvatorBorderId = (System.Int32)v;
        }
        static object get_AvatarRankIndex_7(ref object o)
        {
            return ((GameClass.BattlePlayerInfo)o).AvatarRankIndex;
        }
        static void set_AvatarRankIndex_7(ref object o, object v)
        {
            ((GameClass.BattlePlayerInfo)o).AvatarRankIndex = (System.Int32)v;
        }
        static object get_Score_8(ref object o)
        {
            return ((GameClass.BattlePlayerInfo)o).Score;
        }
        static void set_Score_8(ref object o, object v)
        {
            ((GameClass.BattlePlayerInfo)o).Score = (System.Int32)v;
        }
        static object get_Level_9(ref object o)
        {
            return ((GameClass.BattlePlayerInfo)o).Level;
        }
        static void set_Level_9(ref object o, object v)
        {
            ((GameClass.BattlePlayerInfo)o).Level = (System.Int32)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new GameClass.BattlePlayerInfo();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
