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
    unsafe class GameClass_ProjectStringConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.ProjectStringConfig);

            field = type.GetField("SUFFIX_UITEMPLATE", flag);
            app.RegisterCLRFieldGetter(field, get_SUFFIX_UITEMPLATE_0);
            field = type.GetField("BUNDLE_NAME_SCENES", flag);
            app.RegisterCLRFieldGetter(field, get_BUNDLE_NAME_SCENES_1);
            field = type.GetField("SUFFIX_UISPRITEATLAS_BUNDLE", flag);
            app.RegisterCLRFieldGetter(field, get_SUFFIX_UISPRITEATLAS_BUNDLE_2);
            field = type.GetField("SPRITE_DOWNLOAD_FLOWER", flag);
            app.RegisterCLRFieldGetter(field, get_SPRITE_DOWNLOAD_FLOWER_3);
            field = type.GetField("BUNDLE_NAME_MIST_MAPTEXTURE", flag);
            app.RegisterCLRFieldGetter(field, get_BUNDLE_NAME_MIST_MAPTEXTURE_4);
            field = type.GetField("MIST_TEXTURE_ATLAS_NAME", flag);
            app.RegisterCLRFieldGetter(field, get_MIST_TEXTURE_ATLAS_NAME_5);
            field = type.GetField("SUFFIX_UIEFFECT", flag);
            app.RegisterCLRFieldGetter(field, get_SUFFIX_UIEFFECT_6);
            field = type.GetField("BUNDLE_NAME_UILIST", flag);
            app.RegisterCLRFieldGetter(field, get_BUNDLE_NAME_UILIST_7);
            field = type.GetField("UILIST_NAME", flag);
            app.RegisterCLRFieldGetter(field, get_UILIST_NAME_8);
            field = type.GetField("SUFFIX_THEWAR_MINIMAP", flag);
            app.RegisterCLRFieldGetter(field, get_SUFFIX_THEWAR_MINIMAP_9);
            field = type.GetField("BUNDLE_NAME_MIST_EFFECT", flag);
            app.RegisterCLRFieldGetter(field, get_BUNDLE_NAME_MIST_EFFECT_10);
            field = type.GetField("BUNDLE_NAME_MIST_MAP", flag);
            app.RegisterCLRFieldGetter(field, get_BUNDLE_NAME_MIST_MAP_11);
            field = type.GetField("PRE_SUFFIX_MIST_SPINE", flag);
            app.RegisterCLRFieldGetter(field, get_PRE_SUFFIX_MIST_SPINE_12);
            field = type.GetField("BUNDLE_NAME_NEWBEE_PREFAB", flag);
            app.RegisterCLRFieldGetter(field, get_BUNDLE_NAME_NEWBEE_PREFAB_13);
            field = type.GetField("BUNDLE_NAME_REDNOTICE_TREE", flag);
            app.RegisterCLRFieldGetter(field, get_BUNDLE_NAME_REDNOTICE_TREE_14);
            field = type.GetField("NAME_REDNOTICE_CONFIG", flag);
            app.RegisterCLRFieldGetter(field, get_NAME_REDNOTICE_CONFIG_15);


        }



        static object get_SUFFIX_UITEMPLATE_0(ref object o)
        {
            return GameClass.ProjectStringConfig.SUFFIX_UITEMPLATE;
        }
        static object get_BUNDLE_NAME_SCENES_1(ref object o)
        {
            return GameClass.ProjectStringConfig.BUNDLE_NAME_SCENES;
        }
        static object get_SUFFIX_UISPRITEATLAS_BUNDLE_2(ref object o)
        {
            return GameClass.ProjectStringConfig.SUFFIX_UISPRITEATLAS_BUNDLE;
        }
        static object get_SPRITE_DOWNLOAD_FLOWER_3(ref object o)
        {
            return GameClass.ProjectStringConfig.SPRITE_DOWNLOAD_FLOWER;
        }
        static object get_BUNDLE_NAME_MIST_MAPTEXTURE_4(ref object o)
        {
            return GameClass.ProjectStringConfig.BUNDLE_NAME_MIST_MAPTEXTURE;
        }
        static object get_MIST_TEXTURE_ATLAS_NAME_5(ref object o)
        {
            return GameClass.ProjectStringConfig.MIST_TEXTURE_ATLAS_NAME;
        }
        static object get_SUFFIX_UIEFFECT_6(ref object o)
        {
            return GameClass.ProjectStringConfig.SUFFIX_UIEFFECT;
        }
        static object get_BUNDLE_NAME_UILIST_7(ref object o)
        {
            return GameClass.ProjectStringConfig.BUNDLE_NAME_UILIST;
        }
        static object get_UILIST_NAME_8(ref object o)
        {
            return GameClass.ProjectStringConfig.UILIST_NAME;
        }
        static object get_SUFFIX_THEWAR_MINIMAP_9(ref object o)
        {
            return GameClass.ProjectStringConfig.SUFFIX_THEWAR_MINIMAP;
        }
        static object get_BUNDLE_NAME_MIST_EFFECT_10(ref object o)
        {
            return GameClass.ProjectStringConfig.BUNDLE_NAME_MIST_EFFECT;
        }
        static object get_BUNDLE_NAME_MIST_MAP_11(ref object o)
        {
            return GameClass.ProjectStringConfig.BUNDLE_NAME_MIST_MAP;
        }
        static object get_PRE_SUFFIX_MIST_SPINE_12(ref object o)
        {
            return GameClass.ProjectStringConfig.PRE_SUFFIX_MIST_SPINE;
        }
        static object get_BUNDLE_NAME_NEWBEE_PREFAB_13(ref object o)
        {
            return GameClass.ProjectStringConfig.BUNDLE_NAME_NEWBEE_PREFAB;
        }
        static object get_BUNDLE_NAME_REDNOTICE_TREE_14(ref object o)
        {
            return GameClass.ProjectStringConfig.BUNDLE_NAME_REDNOTICE_TREE;
        }
        static object get_NAME_REDNOTICE_CONFIG_15(ref object o)
        {
            return GameClass.ProjectStringConfig.NAME_REDNOTICE_CONFIG;
        }


    }
}
