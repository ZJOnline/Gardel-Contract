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
    unsafe class Excel_BattleSubTypeConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.BattleSubTypeConfig);

            field = type.GetField("battlepetlimit", flag);
            app.RegisterCLRFieldGetter(field, get_battlepetlimit_0);
            app.RegisterCLRFieldSetter(field, set_battlepetlimit_0);
            field = type.GetField("supportedplayback", flag);
            app.RegisterCLRFieldGetter(field, get_supportedplayback_1);
            app.RegisterCLRFieldSetter(field, set_supportedplayback_1);
            field = type.GetField("enabletryagain", flag);
            app.RegisterCLRFieldGetter(field, get_enabletryagain_2);
            app.RegisterCLRFieldSetter(field, set_enabletryagain_2);
            field = type.GetField("autofightswitchgroup", flag);
            app.RegisterCLRFieldGetter(field, get_autofightswitchgroup_3);
            app.RegisterCLRFieldSetter(field, set_autofightswitchgroup_3);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_4);
            app.RegisterCLRFieldSetter(field, set_id_4);
            field = type.GetField("isjumpbattle", flag);
            app.RegisterCLRFieldGetter(field, get_isjumpbattle_5);
            app.RegisterCLRFieldSetter(field, set_isjumpbattle_5);
            field = type.GetField("isinitjumpbattle", flag);
            app.RegisterCLRFieldGetter(field, get_isinitjumpbattle_6);
            app.RegisterCLRFieldSetter(field, set_isinitjumpbattle_6);
            field = type.GetField("jumpbattletip", flag);
            app.RegisterCLRFieldGetter(field, get_jumpbattletip_7);
            app.RegisterCLRFieldSetter(field, set_jumpbattletip_7);


        }



        static object get_battlepetlimit_0(ref object o)
        {
            return ((Excel.BattleSubTypeConfig)o).battlepetlimit;
        }
        static void set_battlepetlimit_0(ref object o, object v)
        {
            ((Excel.BattleSubTypeConfig)o).battlepetlimit = (System.Int32)v;
        }
        static object get_supportedplayback_1(ref object o)
        {
            return ((Excel.BattleSubTypeConfig)o).supportedplayback;
        }
        static void set_supportedplayback_1(ref object o, object v)
        {
            ((Excel.BattleSubTypeConfig)o).supportedplayback = (System.Boolean)v;
        }
        static object get_enabletryagain_2(ref object o)
        {
            return ((Excel.BattleSubTypeConfig)o).enabletryagain;
        }
        static void set_enabletryagain_2(ref object o, object v)
        {
            ((Excel.BattleSubTypeConfig)o).enabletryagain = (System.Boolean)v;
        }
        static object get_autofightswitchgroup_3(ref object o)
        {
            return ((Excel.BattleSubTypeConfig)o).autofightswitchgroup;
        }
        static void set_autofightswitchgroup_3(ref object o, object v)
        {
            ((Excel.BattleSubTypeConfig)o).autofightswitchgroup = (System.Int32)v;
        }
        static object get_id_4(ref object o)
        {
            return ((Excel.BattleSubTypeConfig)o).id;
        }
        static void set_id_4(ref object o, object v)
        {
            ((Excel.BattleSubTypeConfig)o).id = (System.Int32)v;
        }
        static object get_isjumpbattle_5(ref object o)
        {
            return ((Excel.BattleSubTypeConfig)o).isjumpbattle;
        }
        static void set_isjumpbattle_5(ref object o, object v)
        {
            ((Excel.BattleSubTypeConfig)o).isjumpbattle = (System.Boolean)v;
        }
        static object get_isinitjumpbattle_6(ref object o)
        {
            return ((Excel.BattleSubTypeConfig)o).isinitjumpbattle;
        }
        static void set_isinitjumpbattle_6(ref object o, object v)
        {
            ((Excel.BattleSubTypeConfig)o).isinitjumpbattle = (System.Boolean)v;
        }
        static object get_jumpbattletip_7(ref object o)
        {
            return ((Excel.BattleSubTypeConfig)o).jumpbattletip;
        }
        static void set_jumpbattletip_7(ref object o, object v)
        {
            ((Excel.BattleSubTypeConfig)o).jumpbattletip = (System.Int32)v;
        }


    }
}
