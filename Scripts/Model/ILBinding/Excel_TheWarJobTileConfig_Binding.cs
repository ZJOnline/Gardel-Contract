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
    unsafe class Excel_TheWarJobTileConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TheWarJobTileConfig);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("jobtilereward", flag);
            app.RegisterCLRFieldGetter(field, get_jobtilereward_1);
            app.RegisterCLRFieldSetter(field, set_jobtilereward_1);
            field = type.GetField("jobtilename", flag);
            app.RegisterCLRFieldGetter(field, get_jobtilename_2);
            app.RegisterCLRFieldSetter(field, set_jobtilename_2);
            field = type.GetField("chaticon", flag);
            app.RegisterCLRFieldGetter(field, get_chaticon_3);
            app.RegisterCLRFieldSetter(field, set_chaticon_3);
            field = type.GetField("chatcolor1", flag);
            app.RegisterCLRFieldGetter(field, get_chatcolor1_4);
            app.RegisterCLRFieldSetter(field, set_chatcolor1_4);
            field = type.GetField("chatcolor2", flag);
            app.RegisterCLRFieldGetter(field, get_chatcolor2_5);
            app.RegisterCLRFieldSetter(field, set_chatcolor2_5);
            field = type.GetField("maxpetcount", flag);
            app.RegisterCLRFieldGetter(field, get_maxpetcount_6);
            app.RegisterCLRFieldSetter(field, set_maxpetcount_6);
            field = type.GetField("maxoccupygirdcount", flag);
            app.RegisterCLRFieldGetter(field, get_maxoccupygirdcount_7);
            app.RegisterCLRFieldSetter(field, set_maxoccupygirdcount_7);
            field = type.GetField("maxtechlevel", flag);
            app.RegisterCLRFieldGetter(field, get_maxtechlevel_8);
            app.RegisterCLRFieldSetter(field, set_maxtechlevel_8);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_9);
            app.RegisterCLRFieldSetter(field, set_icon_9);
            field = type.GetField("achievecondition", flag);
            app.RegisterCLRFieldGetter(field, get_achievecondition_10);
            app.RegisterCLRFieldSetter(field, set_achievecondition_10);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.TheWarJobTileConfig)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.TheWarJobTileConfig)o).id = (System.Int32)v;
        }
        static object get_jobtilereward_1(ref object o)
        {
            return ((Excel.TheWarJobTileConfig)o).jobtilereward;
        }
        static void set_jobtilereward_1(ref object o, object v)
        {
            ((Excel.TheWarJobTileConfig)o).jobtilereward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_jobtilename_2(ref object o)
        {
            return ((Excel.TheWarJobTileConfig)o).jobtilename;
        }
        static void set_jobtilename_2(ref object o, object v)
        {
            ((Excel.TheWarJobTileConfig)o).jobtilename = (System.Int32)v;
        }
        static object get_chaticon_3(ref object o)
        {
            return ((Excel.TheWarJobTileConfig)o).chaticon;
        }
        static void set_chaticon_3(ref object o, object v)
        {
            ((Excel.TheWarJobTileConfig)o).chaticon = (System.String)v;
        }
        static object get_chatcolor1_4(ref object o)
        {
            return ((Excel.TheWarJobTileConfig)o).chatcolor1;
        }
        static void set_chatcolor1_4(ref object o, object v)
        {
            ((Excel.TheWarJobTileConfig)o).chatcolor1 = (System.String)v;
        }
        static object get_chatcolor2_5(ref object o)
        {
            return ((Excel.TheWarJobTileConfig)o).chatcolor2;
        }
        static void set_chatcolor2_5(ref object o, object v)
        {
            ((Excel.TheWarJobTileConfig)o).chatcolor2 = (System.String)v;
        }
        static object get_maxpetcount_6(ref object o)
        {
            return ((Excel.TheWarJobTileConfig)o).maxpetcount;
        }
        static void set_maxpetcount_6(ref object o, object v)
        {
            ((Excel.TheWarJobTileConfig)o).maxpetcount = (System.Int32)v;
        }
        static object get_maxoccupygirdcount_7(ref object o)
        {
            return ((Excel.TheWarJobTileConfig)o).maxoccupygirdcount;
        }
        static void set_maxoccupygirdcount_7(ref object o, object v)
        {
            ((Excel.TheWarJobTileConfig)o).maxoccupygirdcount = (System.Int32)v;
        }
        static object get_maxtechlevel_8(ref object o)
        {
            return ((Excel.TheWarJobTileConfig)o).maxtechlevel;
        }
        static void set_maxtechlevel_8(ref object o, object v)
        {
            ((Excel.TheWarJobTileConfig)o).maxtechlevel = (System.Int32)v;
        }
        static object get_icon_9(ref object o)
        {
            return ((Excel.TheWarJobTileConfig)o).icon;
        }
        static void set_icon_9(ref object o, object v)
        {
            ((Excel.TheWarJobTileConfig)o).icon = (System.String)v;
        }
        static object get_achievecondition_10(ref object o)
        {
            return ((Excel.TheWarJobTileConfig)o).achievecondition;
        }
        static void set_achievecondition_10(ref object o, object v)
        {
            ((Excel.TheWarJobTileConfig)o).achievecondition = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
