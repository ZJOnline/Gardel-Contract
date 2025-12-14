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
    unsafe class Excel_TrainingLuck_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TrainingLuck);

            field = type.GetField("buff", flag);
            app.RegisterCLRFieldGetter(field, get_buff_0);
            app.RegisterCLRFieldSetter(field, set_buff_0);
            field = type.GetField("grade", flag);
            app.RegisterCLRFieldGetter(field, get_grade_1);
            app.RegisterCLRFieldSetter(field, set_grade_1);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_2);
            app.RegisterCLRFieldSetter(field, set_icon_2);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_3);
            app.RegisterCLRFieldSetter(field, set_desc_3);
            field = type.GetField("speres", flag);
            app.RegisterCLRFieldGetter(field, get_speres_4);
            app.RegisterCLRFieldSetter(field, set_speres_4);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_5);
            app.RegisterCLRFieldSetter(field, set_name_5);


        }



        static object get_buff_0(ref object o)
        {
            return ((Excel.TrainingLuck)o).buff;
        }
        static void set_buff_0(ref object o, object v)
        {
            ((Excel.TrainingLuck)o).buff = (System.Int32)v;
        }
        static object get_grade_1(ref object o)
        {
            return ((Excel.TrainingLuck)o).grade;
        }
        static void set_grade_1(ref object o, object v)
        {
            ((Excel.TrainingLuck)o).grade = (System.Int32)v;
        }
        static object get_icon_2(ref object o)
        {
            return ((Excel.TrainingLuck)o).icon;
        }
        static void set_icon_2(ref object o, object v)
        {
            ((Excel.TrainingLuck)o).icon = (System.String)v;
        }
        static object get_desc_3(ref object o)
        {
            return ((Excel.TrainingLuck)o).desc;
        }
        static void set_desc_3(ref object o, object v)
        {
            ((Excel.TrainingLuck)o).desc = (System.Int32)v;
        }
        static object get_speres_4(ref object o)
        {
            return ((Excel.TrainingLuck)o).speres;
        }
        static void set_speres_4(ref object o, object v)
        {
            ((Excel.TrainingLuck)o).speres = (System.String)v;
        }
        static object get_name_5(ref object o)
        {
            return ((Excel.TrainingLuck)o).name;
        }
        static void set_name_5(ref object o, object v)
        {
            ((Excel.TrainingLuck)o).name = (System.Int32)v;
        }


    }
}
