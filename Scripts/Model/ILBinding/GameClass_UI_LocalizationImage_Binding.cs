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
    unsafe class GameClass_UI_LocalizationImage_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.UI.LocalizationImage);

            field = type.GetField("NeedSetNativeSize", flag);
            app.RegisterCLRFieldGetter(field, get_NeedSetNativeSize_0);
            app.RegisterCLRFieldSetter(field, set_NeedSetNativeSize_0);
            field = type.GetField("NeedReplaceSex", flag);
            app.RegisterCLRFieldGetter(field, get_NeedReplaceSex_1);
            app.RegisterCLRFieldSetter(field, set_NeedReplaceSex_1);
            field = type.GetField("NeedLocaliztion", flag);
            app.RegisterCLRFieldGetter(field, get_NeedLocaliztion_2);
            app.RegisterCLRFieldSetter(field, set_NeedLocaliztion_2);
            field = type.GetField("LocaliziedSprite", flag);
            app.RegisterCLRFieldGetter(field, get_LocaliziedSprite_3);
            app.RegisterCLRFieldSetter(field, set_LocaliziedSprite_3);


        }



        static object get_NeedSetNativeSize_0(ref object o)
        {
            return ((GameClass.UI.LocalizationImage)o).NeedSetNativeSize;
        }
        static void set_NeedSetNativeSize_0(ref object o, object v)
        {
            ((GameClass.UI.LocalizationImage)o).NeedSetNativeSize = (System.Boolean)v;
        }
        static object get_NeedReplaceSex_1(ref object o)
        {
            return ((GameClass.UI.LocalizationImage)o).NeedReplaceSex;
        }
        static void set_NeedReplaceSex_1(ref object o, object v)
        {
            ((GameClass.UI.LocalizationImage)o).NeedReplaceSex = (System.Boolean)v;
        }
        static object get_NeedLocaliztion_2(ref object o)
        {
            return ((GameClass.UI.LocalizationImage)o).NeedLocaliztion;
        }
        static void set_NeedLocaliztion_2(ref object o, object v)
        {
            ((GameClass.UI.LocalizationImage)o).NeedLocaliztion = (System.Boolean)v;
        }
        static object get_LocaliziedSprite_3(ref object o)
        {
            return GameClass.UI.LocalizationImage.LocaliziedSprite;
        }
        static void set_LocaliziedSprite_3(ref object o, object v)
        {
            GameClass.UI.LocalizationImage.LocaliziedSprite = (System.Action<GameClass.UI.LocalizationImage>)v;
        }


    }
}
