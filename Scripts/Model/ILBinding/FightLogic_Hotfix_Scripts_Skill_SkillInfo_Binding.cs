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
    unsafe class FightLogic_Hotfix_Scripts_Skill_SkillInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(FightLogic_Hotfix.Scripts.Skill.SkillInfo);

            field = type.GetField("skillEvents", flag);
            app.RegisterCLRFieldGetter(field, get_skillEvents_0);
            app.RegisterCLRFieldSetter(field, set_skillEvents_0);


        }



        static object get_skillEvents_0(ref object o)
        {
            return ((FightLogic_Hotfix.Scripts.Skill.SkillInfo)o).skillEvents;
        }
        static void set_skillEvents_0(ref object o, object v)
        {
            ((FightLogic_Hotfix.Scripts.Skill.SkillInfo)o).skillEvents = (System.Collections.Generic.List<FightLogic_Hotfix.Scripts.Skill.SkillEvent.SkillEventBase>)v;
        }


    }
}
