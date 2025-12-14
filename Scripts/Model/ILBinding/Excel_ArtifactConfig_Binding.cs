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
    unsafe class Excel_ArtifactConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ArtifactConfig);

            field = type.GetField("starconfgid", flag);
            app.RegisterCLRFieldGetter(field, get_starconfgid_0);
            app.RegisterCLRFieldSetter(field, set_starconfgid_0);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_1);
            app.RegisterCLRFieldSetter(field, set_name_1);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_2);
            app.RegisterCLRFieldSetter(field, set_icon_2);
            field = type.GetField("iconres_unselected", flag);
            app.RegisterCLRFieldGetter(field, get_iconres_unselected_3);
            app.RegisterCLRFieldSetter(field, set_iconres_unselected_3);
            field = type.GetField("iconres_selected", flag);
            app.RegisterCLRFieldGetter(field, get_iconres_selected_4);
            app.RegisterCLRFieldSetter(field, set_iconres_selected_4);
            field = type.GetField("artprefabname", flag);
            app.RegisterCLRFieldGetter(field, get_artprefabname_5);
            app.RegisterCLRFieldSetter(field, set_artprefabname_5);
            field = type.GetField("mapicon", flag);
            app.RegisterCLRFieldGetter(field, get_mapicon_6);
            app.RegisterCLRFieldSetter(field, set_mapicon_6);
            field = type.GetField("enhancepointid", flag);
            app.RegisterCLRFieldGetter(field, get_enhancepointid_7);
            app.RegisterCLRFieldSetter(field, set_enhancepointid_7);
            field = type.GetField("key", flag);
            app.RegisterCLRFieldGetter(field, get_key_8);
            app.RegisterCLRFieldSetter(field, set_key_8);
            field = type.GetField("playerskillid", flag);
            app.RegisterCLRFieldGetter(field, get_playerskillid_9);
            app.RegisterCLRFieldSetter(field, set_playerskillid_9);
            field = type.GetField("talent", flag);
            app.RegisterCLRFieldGetter(field, get_talent_10);
            app.RegisterCLRFieldSetter(field, set_talent_10);


        }



        static object get_starconfgid_0(ref object o)
        {
            return ((Excel.ArtifactConfig)o).starconfgid;
        }
        static void set_starconfgid_0(ref object o, object v)
        {
            ((Excel.ArtifactConfig)o).starconfgid = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_name_1(ref object o)
        {
            return ((Excel.ArtifactConfig)o).name;
        }
        static void set_name_1(ref object o, object v)
        {
            ((Excel.ArtifactConfig)o).name = (System.Int32)v;
        }
        static object get_icon_2(ref object o)
        {
            return ((Excel.ArtifactConfig)o).icon;
        }
        static void set_icon_2(ref object o, object v)
        {
            ((Excel.ArtifactConfig)o).icon = (System.String)v;
        }
        static object get_iconres_unselected_3(ref object o)
        {
            return ((Excel.ArtifactConfig)o).iconres_unselected;
        }
        static void set_iconres_unselected_3(ref object o, object v)
        {
            ((Excel.ArtifactConfig)o).iconres_unselected = (System.String)v;
        }
        static object get_iconres_selected_4(ref object o)
        {
            return ((Excel.ArtifactConfig)o).iconres_selected;
        }
        static void set_iconres_selected_4(ref object o, object v)
        {
            ((Excel.ArtifactConfig)o).iconres_selected = (System.String)v;
        }
        static object get_artprefabname_5(ref object o)
        {
            return ((Excel.ArtifactConfig)o).artprefabname;
        }
        static void set_artprefabname_5(ref object o, object v)
        {
            ((Excel.ArtifactConfig)o).artprefabname = (System.String)v;
        }
        static object get_mapicon_6(ref object o)
        {
            return ((Excel.ArtifactConfig)o).mapicon;
        }
        static void set_mapicon_6(ref object o, object v)
        {
            ((Excel.ArtifactConfig)o).mapicon = (System.String)v;
        }
        static object get_enhancepointid_7(ref object o)
        {
            return ((Excel.ArtifactConfig)o).enhancepointid;
        }
        static void set_enhancepointid_7(ref object o, object v)
        {
            ((Excel.ArtifactConfig)o).enhancepointid = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_key_8(ref object o)
        {
            return ((Excel.ArtifactConfig)o).key;
        }
        static void set_key_8(ref object o, object v)
        {
            ((Excel.ArtifactConfig)o).key = (System.Int32)v;
        }
        static object get_playerskillid_9(ref object o)
        {
            return ((Excel.ArtifactConfig)o).playerskillid;
        }
        static void set_playerskillid_9(ref object o, object v)
        {
            ((Excel.ArtifactConfig)o).playerskillid = (System.Int32)v;
        }
        static object get_talent_10(ref object o)
        {
            return ((Excel.ArtifactConfig)o).talent;
        }
        static void set_talent_10(ref object o, object v)
        {
            ((Excel.ArtifactConfig)o).talent = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
