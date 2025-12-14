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
    unsafe class SkillHitConditionNode_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::SkillHitConditionNode);

            field = type.GetField("matchNode", flag);
            app.RegisterCLRFieldGetter(field, get_matchNode_0);
            app.RegisterCLRFieldSetter(field, set_matchNode_0);
            field = type.GetField("unMatchNode", flag);
            app.RegisterCLRFieldGetter(field, get_unMatchNode_1);
            app.RegisterCLRFieldSetter(field, set_unMatchNode_1);


        }



        static object get_matchNode_0(ref object o)
        {
            return ((global::SkillHitConditionNode)o).matchNode;
        }
        static void set_matchNode_0(ref object o, object v)
        {
            ((global::SkillHitConditionNode)o).matchNode = (global::SkillHitBaseNode)v;
        }
        static object get_unMatchNode_1(ref object o)
        {
            return ((global::SkillHitConditionNode)o).unMatchNode;
        }
        static void set_unMatchNode_1(ref object o, object v)
        {
            ((global::SkillHitConditionNode)o).unMatchNode = (global::SkillHitBaseNode)v;
        }


    }
}
