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
    unsafe class Excel_ArtifactStarConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ArtifactStarConfig);

            field = type.GetField("increaseproperty", flag);
            app.RegisterCLRFieldGetter(field, get_increaseproperty_0);
            app.RegisterCLRFieldSetter(field, set_increaseproperty_0);
            field = type.GetField("upconsume", flag);
            app.RegisterCLRFieldGetter(field, get_upconsume_1);
            app.RegisterCLRFieldSetter(field, set_upconsume_1);
            field = type.GetField("skill_desc_total", flag);
            app.RegisterCLRFieldGetter(field, get_skill_desc_total_2);
            app.RegisterCLRFieldSetter(field, set_skill_desc_total_2);
            field = type.GetField("skill_desc_lvl", flag);
            app.RegisterCLRFieldGetter(field, get_skill_desc_lvl_3);
            app.RegisterCLRFieldSetter(field, set_skill_desc_lvl_3);


        }



        static object get_increaseproperty_0(ref object o)
        {
            return ((Excel.ArtifactStarConfig)o).increaseproperty;
        }
        static void set_increaseproperty_0(ref object o, object v)
        {
            ((Excel.ArtifactStarConfig)o).increaseproperty = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_upconsume_1(ref object o)
        {
            return ((Excel.ArtifactStarConfig)o).upconsume;
        }
        static void set_upconsume_1(ref object o, object v)
        {
            ((Excel.ArtifactStarConfig)o).upconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_skill_desc_total_2(ref object o)
        {
            return ((Excel.ArtifactStarConfig)o).skill_desc_total;
        }
        static void set_skill_desc_total_2(ref object o, object v)
        {
            ((Excel.ArtifactStarConfig)o).skill_desc_total = (System.Int32)v;
        }
        static object get_skill_desc_lvl_3(ref object o)
        {
            return ((Excel.ArtifactStarConfig)o).skill_desc_lvl;
        }
        static void set_skill_desc_lvl_3(ref object o, object v)
        {
            ((Excel.ArtifactStarConfig)o).skill_desc_lvl = (System.Int32)v;
        }


    }
}
