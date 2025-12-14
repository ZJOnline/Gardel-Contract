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
    unsafe class Excel_StoneRiftScience_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.StoneRiftScience);

            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_0);
            app.RegisterCLRFieldSetter(field, set_desc_0);
            field = type.GetField("skillupdesc1", flag);
            app.RegisterCLRFieldGetter(field, get_skillupdesc1_1);
            app.RegisterCLRFieldSetter(field, set_skillupdesc1_1);
            field = type.GetField("skillupparm1", flag);
            app.RegisterCLRFieldGetter(field, get_skillupparm1_2);
            app.RegisterCLRFieldSetter(field, set_skillupparm1_2);
            field = type.GetField("skillupdesc2", flag);
            app.RegisterCLRFieldGetter(field, get_skillupdesc2_3);
            app.RegisterCLRFieldSetter(field, set_skillupdesc2_3);
            field = type.GetField("skillupparm2", flag);
            app.RegisterCLRFieldGetter(field, get_skillupparm2_4);
            app.RegisterCLRFieldSetter(field, set_skillupparm2_4);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_5);
            app.RegisterCLRFieldSetter(field, set_id_5);
            field = type.GetField("res", flag);
            app.RegisterCLRFieldGetter(field, get_res_6);
            app.RegisterCLRFieldSetter(field, set_res_6);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_7);
            app.RegisterCLRFieldSetter(field, set_name_7);
            field = type.GetField("studyconsume", flag);
            app.RegisterCLRFieldGetter(field, get_studyconsume_8);
            app.RegisterCLRFieldSetter(field, set_studyconsume_8);
            field = type.GetField("pos", flag);
            app.RegisterCLRFieldGetter(field, get_pos_9);
            app.RegisterCLRFieldSetter(field, set_pos_9);
            field = type.GetField("prveinfo", flag);
            app.RegisterCLRFieldGetter(field, get_prveinfo_10);
            app.RegisterCLRFieldSetter(field, set_prveinfo_10);
            field = type.GetField("maxlevel", flag);
            app.RegisterCLRFieldGetter(field, get_maxlevel_11);
            app.RegisterCLRFieldSetter(field, set_maxlevel_11);


        }



        static object get_desc_0(ref object o)
        {
            return ((Excel.StoneRiftScience)o).desc;
        }
        static void set_desc_0(ref object o, object v)
        {
            ((Excel.StoneRiftScience)o).desc = (System.Int32)v;
        }
        static object get_skillupdesc1_1(ref object o)
        {
            return ((Excel.StoneRiftScience)o).skillupdesc1;
        }
        static void set_skillupdesc1_1(ref object o, object v)
        {
            ((Excel.StoneRiftScience)o).skillupdesc1 = (System.Int32)v;
        }
        static object get_skillupparm1_2(ref object o)
        {
            return ((Excel.StoneRiftScience)o).skillupparm1;
        }
        static void set_skillupparm1_2(ref object o, object v)
        {
            ((Excel.StoneRiftScience)o).skillupparm1 = (System.Collections.Generic.List<System.Collections.Generic.List<System.String>>)v;
        }
        static object get_skillupdesc2_3(ref object o)
        {
            return ((Excel.StoneRiftScience)o).skillupdesc2;
        }
        static void set_skillupdesc2_3(ref object o, object v)
        {
            ((Excel.StoneRiftScience)o).skillupdesc2 = (System.Int32)v;
        }
        static object get_skillupparm2_4(ref object o)
        {
            return ((Excel.StoneRiftScience)o).skillupparm2;
        }
        static void set_skillupparm2_4(ref object o, object v)
        {
            ((Excel.StoneRiftScience)o).skillupparm2 = (System.Collections.Generic.List<System.Collections.Generic.List<System.String>>)v;
        }
        static object get_id_5(ref object o)
        {
            return ((Excel.StoneRiftScience)o).id;
        }
        static void set_id_5(ref object o, object v)
        {
            ((Excel.StoneRiftScience)o).id = (System.Int32)v;
        }
        static object get_res_6(ref object o)
        {
            return ((Excel.StoneRiftScience)o).res;
        }
        static void set_res_6(ref object o, object v)
        {
            ((Excel.StoneRiftScience)o).res = (System.String)v;
        }
        static object get_name_7(ref object o)
        {
            return ((Excel.StoneRiftScience)o).name;
        }
        static void set_name_7(ref object o, object v)
        {
            ((Excel.StoneRiftScience)o).name = (System.Int32)v;
        }
        static object get_studyconsume_8(ref object o)
        {
            return ((Excel.StoneRiftScience)o).studyconsume;
        }
        static void set_studyconsume_8(ref object o, object v)
        {
            ((Excel.StoneRiftScience)o).studyconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_pos_9(ref object o)
        {
            return ((Excel.StoneRiftScience)o).pos;
        }
        static void set_pos_9(ref object o, object v)
        {
            ((Excel.StoneRiftScience)o).pos = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_prveinfo_10(ref object o)
        {
            return ((Excel.StoneRiftScience)o).prveinfo;
        }
        static void set_prveinfo_10(ref object o, object v)
        {
            ((Excel.StoneRiftScience)o).prveinfo = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_maxlevel_11(ref object o)
        {
            return ((Excel.StoneRiftScience)o).maxlevel;
        }
        static void set_maxlevel_11(ref object o, object v)
        {
            ((Excel.StoneRiftScience)o).maxlevel = (System.Int32)v;
        }


    }
}
