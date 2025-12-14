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
    unsafe class Excel_PetWarcryEffectConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetWarcryEffectConfig);

            field = type.GetField("effectres", flag);
            app.RegisterCLRFieldGetter(field, get_effectres_0);
            app.RegisterCLRFieldSetter(field, set_effectres_0);
            field = type.GetField("animationname", flag);
            app.RegisterCLRFieldGetter(field, get_animationname_1);
            app.RegisterCLRFieldSetter(field, set_animationname_1);
            field = type.GetField("effectspeed", flag);
            app.RegisterCLRFieldGetter(field, get_effectspeed_2);
            app.RegisterCLRFieldSetter(field, set_effectspeed_2);
            field = type.GetField("duration", flag);
            app.RegisterCLRFieldGetter(field, get_duration_3);
            app.RegisterCLRFieldSetter(field, set_duration_3);
            field = type.GetField("wordimg", flag);
            app.RegisterCLRFieldGetter(field, get_wordimg_4);
            app.RegisterCLRFieldSetter(field, set_wordimg_4);
            field = type.GetField("wordposx", flag);
            app.RegisterCLRFieldGetter(field, get_wordposx_5);
            app.RegisterCLRFieldSetter(field, set_wordposx_5);
            field = type.GetField("wordposy", flag);
            app.RegisterCLRFieldGetter(field, get_wordposy_6);
            app.RegisterCLRFieldSetter(field, set_wordposy_6);
            field = type.GetField("wordappeartime", flag);
            app.RegisterCLRFieldGetter(field, get_wordappeartime_7);
            app.RegisterCLRFieldSetter(field, set_wordappeartime_7);
            field = type.GetField("wordduration", flag);
            app.RegisterCLRFieldGetter(field, get_wordduration_8);
            app.RegisterCLRFieldSetter(field, set_wordduration_8);


        }



        static object get_effectres_0(ref object o)
        {
            return ((Excel.PetWarcryEffectConfig)o).effectres;
        }
        static void set_effectres_0(ref object o, object v)
        {
            ((Excel.PetWarcryEffectConfig)o).effectres = (System.String)v;
        }
        static object get_animationname_1(ref object o)
        {
            return ((Excel.PetWarcryEffectConfig)o).animationname;
        }
        static void set_animationname_1(ref object o, object v)
        {
            ((Excel.PetWarcryEffectConfig)o).animationname = (System.String)v;
        }
        static object get_effectspeed_2(ref object o)
        {
            return ((Excel.PetWarcryEffectConfig)o).effectspeed;
        }
        static void set_effectspeed_2(ref object o, object v)
        {
            ((Excel.PetWarcryEffectConfig)o).effectspeed = (System.Single)v;
        }
        static object get_duration_3(ref object o)
        {
            return ((Excel.PetWarcryEffectConfig)o).duration;
        }
        static void set_duration_3(ref object o, object v)
        {
            ((Excel.PetWarcryEffectConfig)o).duration = (System.Single)v;
        }
        static object get_wordimg_4(ref object o)
        {
            return ((Excel.PetWarcryEffectConfig)o).wordimg;
        }
        static void set_wordimg_4(ref object o, object v)
        {
            ((Excel.PetWarcryEffectConfig)o).wordimg = (System.String)v;
        }
        static object get_wordposx_5(ref object o)
        {
            return ((Excel.PetWarcryEffectConfig)o).wordposx;
        }
        static void set_wordposx_5(ref object o, object v)
        {
            ((Excel.PetWarcryEffectConfig)o).wordposx = (System.Single)v;
        }
        static object get_wordposy_6(ref object o)
        {
            return ((Excel.PetWarcryEffectConfig)o).wordposy;
        }
        static void set_wordposy_6(ref object o, object v)
        {
            ((Excel.PetWarcryEffectConfig)o).wordposy = (System.Single)v;
        }
        static object get_wordappeartime_7(ref object o)
        {
            return ((Excel.PetWarcryEffectConfig)o).wordappeartime;
        }
        static void set_wordappeartime_7(ref object o, object v)
        {
            ((Excel.PetWarcryEffectConfig)o).wordappeartime = (System.Single)v;
        }
        static object get_wordduration_8(ref object o)
        {
            return ((Excel.PetWarcryEffectConfig)o).wordduration;
        }
        static void set_wordduration_8(ref object o, object v)
        {
            ((Excel.PetWarcryEffectConfig)o).wordduration = (System.Single)v;
        }


    }
}
