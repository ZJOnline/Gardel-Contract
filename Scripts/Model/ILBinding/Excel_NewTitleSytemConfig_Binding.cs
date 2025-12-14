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
    unsafe class Excel_NewTitleSytemConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.NewTitleSytemConfig);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("samllprefab", flag);
            app.RegisterCLRFieldGetter(field, get_samllprefab_1);
            app.RegisterCLRFieldSetter(field, set_samllprefab_1);
            field = type.GetField("addproperty", flag);
            app.RegisterCLRFieldGetter(field, get_addproperty_2);
            app.RegisterCLRFieldSetter(field, set_addproperty_2);
            field = type.GetField("tip", flag);
            app.RegisterCLRFieldGetter(field, get_tip_3);
            app.RegisterCLRFieldSetter(field, set_tip_3);
            field = type.GetField("bigprefab", flag);
            app.RegisterCLRFieldGetter(field, get_bigprefab_4);
            app.RegisterCLRFieldSetter(field, set_bigprefab_4);
            field = type.GetField("limittime", flag);
            app.RegisterCLRFieldGetter(field, get_limittime_5);
            app.RegisterCLRFieldSetter(field, set_limittime_5);
            field = type.GetField("sourcetip", flag);
            app.RegisterCLRFieldGetter(field, get_sourcetip_6);
            app.RegisterCLRFieldSetter(field, set_sourcetip_6);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_7);
            app.RegisterCLRFieldSetter(field, set_id_7);
            field = type.GetField("itemicon", flag);
            app.RegisterCLRFieldGetter(field, get_itemicon_8);
            app.RegisterCLRFieldSetter(field, set_itemicon_8);
            field = type.GetField("quality", flag);
            app.RegisterCLRFieldGetter(field, get_quality_9);
            app.RegisterCLRFieldSetter(field, set_quality_9);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.NewTitleSytemConfig)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.NewTitleSytemConfig)o).name = (System.Int32)v;
        }
        static object get_samllprefab_1(ref object o)
        {
            return ((Excel.NewTitleSytemConfig)o).samllprefab;
        }
        static void set_samllprefab_1(ref object o, object v)
        {
            ((Excel.NewTitleSytemConfig)o).samllprefab = (System.String)v;
        }
        static object get_addproperty_2(ref object o)
        {
            return ((Excel.NewTitleSytemConfig)o).addproperty;
        }
        static void set_addproperty_2(ref object o, object v)
        {
            ((Excel.NewTitleSytemConfig)o).addproperty = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_tip_3(ref object o)
        {
            return ((Excel.NewTitleSytemConfig)o).tip;
        }
        static void set_tip_3(ref object o, object v)
        {
            ((Excel.NewTitleSytemConfig)o).tip = (System.Int32)v;
        }
        static object get_bigprefab_4(ref object o)
        {
            return ((Excel.NewTitleSytemConfig)o).bigprefab;
        }
        static void set_bigprefab_4(ref object o, object v)
        {
            ((Excel.NewTitleSytemConfig)o).bigprefab = (System.String)v;
        }
        static object get_limittime_5(ref object o)
        {
            return ((Excel.NewTitleSytemConfig)o).limittime;
        }
        static void set_limittime_5(ref object o, object v)
        {
            ((Excel.NewTitleSytemConfig)o).limittime = (System.Int32)v;
        }
        static object get_sourcetip_6(ref object o)
        {
            return ((Excel.NewTitleSytemConfig)o).sourcetip;
        }
        static void set_sourcetip_6(ref object o, object v)
        {
            ((Excel.NewTitleSytemConfig)o).sourcetip = (System.Int32)v;
        }
        static object get_id_7(ref object o)
        {
            return ((Excel.NewTitleSytemConfig)o).id;
        }
        static void set_id_7(ref object o, object v)
        {
            ((Excel.NewTitleSytemConfig)o).id = (System.Int32)v;
        }
        static object get_itemicon_8(ref object o)
        {
            return ((Excel.NewTitleSytemConfig)o).itemicon;
        }
        static void set_itemicon_8(ref object o, object v)
        {
            ((Excel.NewTitleSytemConfig)o).itemicon = (System.String)v;
        }
        static object get_quality_9(ref object o)
        {
            return ((Excel.NewTitleSytemConfig)o).quality;
        }
        static void set_quality_9(ref object o, object v)
        {
            ((Excel.NewTitleSytemConfig)o).quality = (System.Int32)v;
        }


    }
}
