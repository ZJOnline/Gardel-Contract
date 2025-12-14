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
    unsafe class Excel_PetSkillConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetSkillConfig);

            field = type.GetField("hasskillinfo", flag);
            app.RegisterCLRFieldGetter(field, get_hasskillinfo_0);
            app.RegisterCLRFieldSetter(field, set_hasskillinfo_0);
            field = type.GetField("showonui", flag);
            app.RegisterCLRFieldGetter(field, get_showonui_1);
            app.RegisterCLRFieldSetter(field, set_showonui_1);
            field = type.GetField("kind", flag);
            app.RegisterCLRFieldGetter(field, get_kind_2);
            app.RegisterCLRFieldSetter(field, set_kind_2);
            field = type.GetField("skillname", flag);
            app.RegisterCLRFieldGetter(field, get_skillname_3);
            app.RegisterCLRFieldSetter(field, set_skillname_3);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_4);
            app.RegisterCLRFieldSetter(field, set_icon_4);
            field = type.GetField("skillid", flag);
            app.RegisterCLRFieldGetter(field, get_skillid_5);
            app.RegisterCLRFieldSetter(field, set_skillid_5);


        }



        static object get_hasskillinfo_0(ref object o)
        {
            return ((Excel.PetSkillConfig)o).hasskillinfo;
        }
        static void set_hasskillinfo_0(ref object o, object v)
        {
            ((Excel.PetSkillConfig)o).hasskillinfo = (System.Int32)v;
        }
        static object get_showonui_1(ref object o)
        {
            return ((Excel.PetSkillConfig)o).showonui;
        }
        static void set_showonui_1(ref object o, object v)
        {
            ((Excel.PetSkillConfig)o).showonui = (System.Int32)v;
        }
        static object get_kind_2(ref object o)
        {
            return ((Excel.PetSkillConfig)o).kind;
        }
        static void set_kind_2(ref object o, object v)
        {
            ((Excel.PetSkillConfig)o).kind = (System.Int32)v;
        }
        static object get_skillname_3(ref object o)
        {
            return ((Excel.PetSkillConfig)o).skillname;
        }
        static void set_skillname_3(ref object o, object v)
        {
            ((Excel.PetSkillConfig)o).skillname = (System.Int32)v;
        }
        static object get_icon_4(ref object o)
        {
            return ((Excel.PetSkillConfig)o).icon;
        }
        static void set_icon_4(ref object o, object v)
        {
            ((Excel.PetSkillConfig)o).icon = (System.String)v;
        }
        static object get_skillid_5(ref object o)
        {
            return ((Excel.PetSkillConfig)o).skillid;
        }
        static void set_skillid_5(ref object o, object v)
        {
            ((Excel.PetSkillConfig)o).skillid = (System.Int32)v;
        }


    }
}
