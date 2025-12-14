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
    unsafe class Excel_MineGradeConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.MineGradeConfig);

            field = type.GetField("needexp", flag);
            app.RegisterCLRFieldGetter(field, get_needexp_0);
            app.RegisterCLRFieldSetter(field, set_needexp_0);
            field = type.GetField("grade", flag);
            app.RegisterCLRFieldGetter(field, get_grade_1);
            app.RegisterCLRFieldSetter(field, set_grade_1);
            field = type.GetField("plusfactor_type1", flag);
            app.RegisterCLRFieldGetter(field, get_plusfactor_type1_2);
            app.RegisterCLRFieldSetter(field, set_plusfactor_type1_2);
            field = type.GetField("plusfactor_type2", flag);
            app.RegisterCLRFieldGetter(field, get_plusfactor_type2_3);
            app.RegisterCLRFieldSetter(field, set_plusfactor_type2_3);
            field = type.GetField("plusfactor_type3", flag);
            app.RegisterCLRFieldGetter(field, get_plusfactor_type3_4);
            app.RegisterCLRFieldSetter(field, set_plusfactor_type3_4);
            field = type.GetField("dailylimitplusfactor", flag);
            app.RegisterCLRFieldGetter(field, get_dailylimitplusfactor_5);
            app.RegisterCLRFieldSetter(field, set_dailylimitplusfactor_5);


        }



        static object get_needexp_0(ref object o)
        {
            return ((Excel.MineGradeConfig)o).needexp;
        }
        static void set_needexp_0(ref object o, object v)
        {
            ((Excel.MineGradeConfig)o).needexp = (System.Int32)v;
        }
        static object get_grade_1(ref object o)
        {
            return ((Excel.MineGradeConfig)o).grade;
        }
        static void set_grade_1(ref object o, object v)
        {
            ((Excel.MineGradeConfig)o).grade = (System.Int32)v;
        }
        static object get_plusfactor_type1_2(ref object o)
        {
            return ((Excel.MineGradeConfig)o).plusfactor_type1;
        }
        static void set_plusfactor_type1_2(ref object o, object v)
        {
            ((Excel.MineGradeConfig)o).plusfactor_type1 = (System.Int32)v;
        }
        static object get_plusfactor_type2_3(ref object o)
        {
            return ((Excel.MineGradeConfig)o).plusfactor_type2;
        }
        static void set_plusfactor_type2_3(ref object o, object v)
        {
            ((Excel.MineGradeConfig)o).plusfactor_type2 = (System.Int32)v;
        }
        static object get_plusfactor_type3_4(ref object o)
        {
            return ((Excel.MineGradeConfig)o).plusfactor_type3;
        }
        static void set_plusfactor_type3_4(ref object o, object v)
        {
            ((Excel.MineGradeConfig)o).plusfactor_type3 = (System.Int32)v;
        }
        static object get_dailylimitplusfactor_5(ref object o)
        {
            return ((Excel.MineGradeConfig)o).dailylimitplusfactor;
        }
        static void set_dailylimitplusfactor_5(ref object o, object v)
        {
            ((Excel.MineGradeConfig)o).dailylimitplusfactor = (System.Int32)v;
        }


    }
}
