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
    unsafe class Excel_PetBaseProperties_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetBaseProperties);

            field = type.GetField("petid", flag);
            app.RegisterCLRFieldGetter(field, get_petid_0);
            app.RegisterCLRFieldSetter(field, set_petid_0);
            field = type.GetField("petres", flag);
            app.RegisterCLRFieldGetter(field, get_petres_1);
            app.RegisterCLRFieldSetter(field, set_petres_1);
            field = type.GetField("petname", flag);
            app.RegisterCLRFieldGetter(field, get_petname_2);
            app.RegisterCLRFieldSetter(field, set_petname_2);
            field = type.GetField("startrarity", flag);
            app.RegisterCLRFieldGetter(field, get_startrarity_3);
            app.RegisterCLRFieldSetter(field, set_startrarity_3);
            field = type.GetField("pettype", flag);
            app.RegisterCLRFieldGetter(field, get_pettype_4);
            app.RegisterCLRFieldSetter(field, set_pettype_4);
            field = type.GetField("skill", flag);
            app.RegisterCLRFieldGetter(field, get_skill_5);
            app.RegisterCLRFieldSetter(field, set_skill_5);
            field = type.GetField("maxrarity", flag);
            app.RegisterCLRFieldGetter(field, get_maxrarity_6);
            app.RegisterCLRFieldSetter(field, set_maxrarity_6);
            field = type.GetField("propertymodel", flag);
            app.RegisterCLRFieldGetter(field, get_propertymodel_7);
            app.RegisterCLRFieldSetter(field, set_propertymodel_7);
            field = type.GetField("shoottarget", flag);
            app.RegisterCLRFieldGetter(field, get_shoottarget_8);
            app.RegisterCLRFieldSetter(field, set_shoottarget_8);
            field = type.GetField("pettag", flag);
            app.RegisterCLRFieldGetter(field, get_pettag_9);
            app.RegisterCLRFieldSetter(field, set_pettag_9);
            field = type.GetField("showmap", flag);
            app.RegisterCLRFieldGetter(field, get_showmap_10);
            app.RegisterCLRFieldSetter(field, set_showmap_10);
            field = type.GetField("isoptional", flag);
            app.RegisterCLRFieldGetter(field, get_isoptional_11);
            app.RegisterCLRFieldSetter(field, set_isoptional_11);
            field = type.GetField("petdebrisid", flag);
            app.RegisterCLRFieldGetter(field, get_petdebrisid_12);
            app.RegisterCLRFieldSetter(field, set_petdebrisid_12);
            field = type.GetField("story", flag);
            app.RegisterCLRFieldGetter(field, get_story_13);
            app.RegisterCLRFieldSetter(field, set_story_13);
            field = type.GetField("basedesc", flag);
            app.RegisterCLRFieldGetter(field, get_basedesc_14);
            app.RegisterCLRFieldSetter(field, set_basedesc_14);
            field = type.GetField("petawakeaction", flag);
            app.RegisterCLRFieldGetter(field, get_petawakeaction_15);
            app.RegisterCLRFieldSetter(field, set_petawakeaction_15);
            field = type.GetField("petcore", flag);
            app.RegisterCLRFieldGetter(field, get_petcore_16);
            app.RegisterCLRFieldSetter(field, set_petcore_16);
            field = type.GetField("half_drawicon", flag);
            app.RegisterCLRFieldGetter(field, get_half_drawicon_17);
            app.RegisterCLRFieldSetter(field, set_half_drawicon_17);
            field = type.GetField("petclass", flag);
            app.RegisterCLRFieldGetter(field, get_petclass_18);
            app.RegisterCLRFieldSetter(field, set_petclass_18);
            field = type.GetField("maxuplvl", flag);
            app.RegisterCLRFieldGetter(field, get_maxuplvl_19);
            app.RegisterCLRFieldSetter(field, set_maxuplvl_19);
            field = type.GetField("threetooneres", flag);
            app.RegisterCLRFieldGetter(field, get_threetooneres_20);
            app.RegisterCLRFieldSetter(field, set_threetooneres_20);
            field = type.GetField("sortdes", flag);
            app.RegisterCLRFieldGetter(field, get_sortdes_21);
            app.RegisterCLRFieldSetter(field, set_sortdes_21);
            field = type.GetField("petproperties", flag);
            app.RegisterCLRFieldGetter(field, get_petproperties_22);
            app.RegisterCLRFieldSetter(field, set_petproperties_22);


        }



        static object get_petid_0(ref object o)
        {
            return ((Excel.PetBaseProperties)o).petid;
        }
        static void set_petid_0(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).petid = (System.Int32)v;
        }
        static object get_petres_1(ref object o)
        {
            return ((Excel.PetBaseProperties)o).petres;
        }
        static void set_petres_1(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).petres = (System.String)v;
        }
        static object get_petname_2(ref object o)
        {
            return ((Excel.PetBaseProperties)o).petname;
        }
        static void set_petname_2(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).petname = (System.Int32)v;
        }
        static object get_startrarity_3(ref object o)
        {
            return ((Excel.PetBaseProperties)o).startrarity;
        }
        static void set_startrarity_3(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).startrarity = (System.Int32)v;
        }
        static object get_pettype_4(ref object o)
        {
            return ((Excel.PetBaseProperties)o).pettype;
        }
        static void set_pettype_4(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).pettype = (System.Int32)v;
        }
        static object get_skill_5(ref object o)
        {
            return ((Excel.PetBaseProperties)o).skill;
        }
        static void set_skill_5(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).skill = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_maxrarity_6(ref object o)
        {
            return ((Excel.PetBaseProperties)o).maxrarity;
        }
        static void set_maxrarity_6(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).maxrarity = (System.Int32)v;
        }
        static object get_propertymodel_7(ref object o)
        {
            return ((Excel.PetBaseProperties)o).propertymodel;
        }
        static void set_propertymodel_7(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).propertymodel = (System.Int32)v;
        }
        static object get_shoottarget_8(ref object o)
        {
            return ((Excel.PetBaseProperties)o).shoottarget;
        }
        static void set_shoottarget_8(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).shoottarget = (System.Int32)v;
        }
        static object get_pettag_9(ref object o)
        {
            return ((Excel.PetBaseProperties)o).pettag;
        }
        static void set_pettag_9(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).pettag = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_showmap_10(ref object o)
        {
            return ((Excel.PetBaseProperties)o).showmap;
        }
        static void set_showmap_10(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).showmap = (System.Int32)v;
        }
        static object get_isoptional_11(ref object o)
        {
            return ((Excel.PetBaseProperties)o).isoptional;
        }
        static void set_isoptional_11(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).isoptional = (System.Boolean)v;
        }
        static object get_petdebrisid_12(ref object o)
        {
            return ((Excel.PetBaseProperties)o).petdebrisid;
        }
        static void set_petdebrisid_12(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).petdebrisid = (System.Int32)v;
        }
        static object get_story_13(ref object o)
        {
            return ((Excel.PetBaseProperties)o).story;
        }
        static void set_story_13(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).story = (System.Int32)v;
        }
        static object get_basedesc_14(ref object o)
        {
            return ((Excel.PetBaseProperties)o).basedesc;
        }
        static void set_basedesc_14(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).basedesc = (System.Int32)v;
        }
        static object get_petawakeaction_15(ref object o)
        {
            return ((Excel.PetBaseProperties)o).petawakeaction;
        }
        static void set_petawakeaction_15(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).petawakeaction = (System.String)v;
        }
        static object get_petcore_16(ref object o)
        {
            return ((Excel.PetBaseProperties)o).petcore;
        }
        static void set_petcore_16(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).petcore = (System.Int32)v;
        }
        static object get_half_drawicon_17(ref object o)
        {
            return ((Excel.PetBaseProperties)o).half_drawicon;
        }
        static void set_half_drawicon_17(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).half_drawicon = (System.String)v;
        }
        static object get_petclass_18(ref object o)
        {
            return ((Excel.PetBaseProperties)o).petclass;
        }
        static void set_petclass_18(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).petclass = (System.Int32)v;
        }
        static object get_maxuplvl_19(ref object o)
        {
            return ((Excel.PetBaseProperties)o).maxuplvl;
        }
        static void set_maxuplvl_19(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).maxuplvl = (System.Int32)v;
        }
        static object get_threetooneres_20(ref object o)
        {
            return ((Excel.PetBaseProperties)o).threetooneres;
        }
        static void set_threetooneres_20(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).threetooneres = (System.String)v;
        }
        static object get_sortdes_21(ref object o)
        {
            return ((Excel.PetBaseProperties)o).sortdes;
        }
        static void set_sortdes_21(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).sortdes = (System.Int32)v;
        }
        static object get_petproperties_22(ref object o)
        {
            return ((Excel.PetBaseProperties)o).petproperties;
        }
        static void set_petproperties_22(ref object o, object v)
        {
            ((Excel.PetBaseProperties)o).petproperties = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
