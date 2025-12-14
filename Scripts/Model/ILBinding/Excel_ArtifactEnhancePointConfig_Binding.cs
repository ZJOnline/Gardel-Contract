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
    unsafe class Excel_ArtifactEnhancePointConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ArtifactEnhancePointConfig);

            field = type.GetField("upconsume", flag);
            app.RegisterCLRFieldGetter(field, get_upconsume_0);
            app.RegisterCLRFieldSetter(field, set_upconsume_0);
            field = type.GetField("needplayerlv", flag);
            app.RegisterCLRFieldGetter(field, get_needplayerlv_1);
            app.RegisterCLRFieldSetter(field, set_needplayerlv_1);
            field = type.GetField("increaseproperty", flag);
            app.RegisterCLRFieldGetter(field, get_increaseproperty_2);
            app.RegisterCLRFieldSetter(field, set_increaseproperty_2);
            field = type.GetField("istalent", flag);
            app.RegisterCLRFieldGetter(field, get_istalent_3);
            app.RegisterCLRFieldSetter(field, set_istalent_3);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_4);
            app.RegisterCLRFieldSetter(field, set_id_4);
            field = type.GetField("level", flag);
            app.RegisterCLRFieldGetter(field, get_level_5);
            app.RegisterCLRFieldSetter(field, set_level_5);


        }



        static object get_upconsume_0(ref object o)
        {
            return ((Excel.ArtifactEnhancePointConfig)o).upconsume;
        }
        static void set_upconsume_0(ref object o, object v)
        {
            ((Excel.ArtifactEnhancePointConfig)o).upconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_needplayerlv_1(ref object o)
        {
            return ((Excel.ArtifactEnhancePointConfig)o).needplayerlv;
        }
        static void set_needplayerlv_1(ref object o, object v)
        {
            ((Excel.ArtifactEnhancePointConfig)o).needplayerlv = (System.Int32)v;
        }
        static object get_increaseproperty_2(ref object o)
        {
            return ((Excel.ArtifactEnhancePointConfig)o).increaseproperty;
        }
        static void set_increaseproperty_2(ref object o, object v)
        {
            ((Excel.ArtifactEnhancePointConfig)o).increaseproperty = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_istalent_3(ref object o)
        {
            return ((Excel.ArtifactEnhancePointConfig)o).istalent;
        }
        static void set_istalent_3(ref object o, object v)
        {
            ((Excel.ArtifactEnhancePointConfig)o).istalent = (System.Boolean)v;
        }
        static object get_id_4(ref object o)
        {
            return ((Excel.ArtifactEnhancePointConfig)o).id;
        }
        static void set_id_4(ref object o, object v)
        {
            ((Excel.ArtifactEnhancePointConfig)o).id = (System.Int32)v;
        }
        static object get_level_5(ref object o)
        {
            return ((Excel.ArtifactEnhancePointConfig)o).level;
        }
        static void set_level_5(ref object o, object v)
        {
            ((Excel.ArtifactEnhancePointConfig)o).level = (System.Int32)v;
        }


    }
}
