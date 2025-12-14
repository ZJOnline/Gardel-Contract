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
    unsafe class GameClass_Defines_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.Defines);

            field = type.GetField("FightLogic", flag);
            app.RegisterCLRFieldGetter(field, get_FightLogic_0);
            app.RegisterCLRFieldSetter(field, set_FightLogic_0);
            field = type.GetField("channelType", flag);
            app.RegisterCLRFieldGetter(field, get_channelType_1);
            app.RegisterCLRFieldSetter(field, set_channelType_1);
            field = type.GetField("UNITY_EDITOR", flag);
            app.RegisterCLRFieldGetter(field, get_UNITY_EDITOR_2);
            app.RegisterCLRFieldSetter(field, set_UNITY_EDITOR_2);
            field = type.GetField("iOSPlatform", flag);
            app.RegisterCLRFieldGetter(field, get_iOSPlatform_3);
            app.RegisterCLRFieldSetter(field, set_iOSPlatform_3);
            field = type.GetField("AndroidPlatform", flag);
            app.RegisterCLRFieldGetter(field, get_AndroidPlatform_4);
            app.RegisterCLRFieldSetter(field, set_AndroidPlatform_4);
            field = type.GetField("DEBUG_UI", flag);
            app.RegisterCLRFieldGetter(field, get_DEBUG_UI_5);
            app.RegisterCLRFieldSetter(field, set_DEBUG_UI_5);
            field = type.GetField("DEBUG_MISTBATTLE", flag);
            app.RegisterCLRFieldGetter(field, get_DEBUG_MISTBATTLE_6);
            app.RegisterCLRFieldSetter(field, set_DEBUG_MISTBATTLE_6);
            field = type.GetField("NEWBEE_DISABLE", flag);
            app.RegisterCLRFieldGetter(field, get_NEWBEE_DISABLE_7);
            app.RegisterCLRFieldSetter(field, set_NEWBEE_DISABLE_7);


        }



        static object get_FightLogic_0(ref object o)
        {
            return GameClass.Defines.FightLogic;
        }
        static void set_FightLogic_0(ref object o, object v)
        {
            GameClass.Defines.FightLogic = (System.Boolean)v;
        }
        static object get_channelType_1(ref object o)
        {
            return GameClass.Defines.channelType;
        }
        static void set_channelType_1(ref object o, object v)
        {
            GameClass.Defines.channelType = (GameClass.ChannelType)v;
        }
        static object get_UNITY_EDITOR_2(ref object o)
        {
            return GameClass.Defines.UNITY_EDITOR;
        }
        static void set_UNITY_EDITOR_2(ref object o, object v)
        {
            GameClass.Defines.UNITY_EDITOR = (System.Boolean)v;
        }
        static object get_iOSPlatform_3(ref object o)
        {
            return GameClass.Defines.iOSPlatform;
        }
        static void set_iOSPlatform_3(ref object o, object v)
        {
            GameClass.Defines.iOSPlatform = (System.Boolean)v;
        }
        static object get_AndroidPlatform_4(ref object o)
        {
            return GameClass.Defines.AndroidPlatform;
        }
        static void set_AndroidPlatform_4(ref object o, object v)
        {
            GameClass.Defines.AndroidPlatform = (System.Boolean)v;
        }
        static object get_DEBUG_UI_5(ref object o)
        {
            return GameClass.Defines.DEBUG_UI;
        }
        static void set_DEBUG_UI_5(ref object o, object v)
        {
            GameClass.Defines.DEBUG_UI = (System.Boolean)v;
        }
        static object get_DEBUG_MISTBATTLE_6(ref object o)
        {
            return GameClass.Defines.DEBUG_MISTBATTLE;
        }
        static void set_DEBUG_MISTBATTLE_6(ref object o, object v)
        {
            GameClass.Defines.DEBUG_MISTBATTLE = (System.Boolean)v;
        }
        static object get_NEWBEE_DISABLE_7(ref object o)
        {
            return GameClass.Defines.NEWBEE_DISABLE;
        }
        static void set_NEWBEE_DISABLE_7(ref object o, object v)
        {
            GameClass.Defines.NEWBEE_DISABLE = (System.Boolean)v;
        }


    }
}
