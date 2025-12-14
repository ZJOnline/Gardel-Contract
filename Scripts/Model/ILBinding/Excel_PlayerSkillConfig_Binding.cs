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
    unsafe class Excel_PlayerSkillConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PlayerSkillConfig);

            field = type.GetField("upconsume", flag);
            app.RegisterCLRFieldGetter(field, get_upconsume_0);
            app.RegisterCLRFieldSetter(field, set_upconsume_0);
            field = type.GetField("level", flag);
            app.RegisterCLRFieldGetter(field, get_level_1);
            app.RegisterCLRFieldSetter(field, set_level_1);
            field = type.GetField("playerlv", flag);
            app.RegisterCLRFieldGetter(field, get_playerlv_2);
            app.RegisterCLRFieldSetter(field, set_playerlv_2);
            field = type.GetField("skillid", flag);
            app.RegisterCLRFieldGetter(field, get_skillid_3);
            app.RegisterCLRFieldSetter(field, set_skillid_3);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }



        static object get_upconsume_0(ref object o)
        {
            return ((Excel.PlayerSkillConfig)o).upconsume;
        }
        static void set_upconsume_0(ref object o, object v)
        {
            ((Excel.PlayerSkillConfig)o).upconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_level_1(ref object o)
        {
            return ((Excel.PlayerSkillConfig)o).level;
        }
        static void set_level_1(ref object o, object v)
        {
            ((Excel.PlayerSkillConfig)o).level = (System.Int32)v;
        }
        static object get_playerlv_2(ref object o)
        {
            return ((Excel.PlayerSkillConfig)o).playerlv;
        }
        static void set_playerlv_2(ref object o, object v)
        {
            ((Excel.PlayerSkillConfig)o).playerlv = (System.Int32)v;
        }
        static object get_skillid_3(ref object o)
        {
            return ((Excel.PlayerSkillConfig)o).skillid;
        }
        static void set_skillid_3(ref object o, object v)
        {
            ((Excel.PlayerSkillConfig)o).skillid = (System.Int32)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new Excel.PlayerSkillConfig();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
