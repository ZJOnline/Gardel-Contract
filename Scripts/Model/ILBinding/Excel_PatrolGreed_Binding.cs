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
    unsafe class Excel_PatrolGreed_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PatrolGreed);

            field = type.GetField("greed", flag);
            app.RegisterCLRFieldGetter(field, get_greed_0);
            app.RegisterCLRFieldSetter(field, set_greed_0);
            field = type.GetField("abilityaddtion", flag);
            app.RegisterCLRFieldGetter(field, get_abilityaddtion_1);
            app.RegisterCLRFieldSetter(field, set_abilityaddtion_1);
            field = type.GetField("earn", flag);
            app.RegisterCLRFieldGetter(field, get_earn_2);
            app.RegisterCLRFieldSetter(field, set_earn_2);
            field = type.GetField("difficulty", flag);
            app.RegisterCLRFieldGetter(field, get_difficulty_3);
            app.RegisterCLRFieldSetter(field, set_difficulty_3);


        }



        static object get_greed_0(ref object o)
        {
            return ((Excel.PatrolGreed)o).greed;
        }
        static void set_greed_0(ref object o, object v)
        {
            ((Excel.PatrolGreed)o).greed = (System.Int32)v;
        }
        static object get_abilityaddtion_1(ref object o)
        {
            return ((Excel.PatrolGreed)o).abilityaddtion;
        }
        static void set_abilityaddtion_1(ref object o, object v)
        {
            ((Excel.PatrolGreed)o).abilityaddtion = (System.Int32)v;
        }
        static object get_earn_2(ref object o)
        {
            return ((Excel.PatrolGreed)o).earn;
        }
        static void set_earn_2(ref object o, object v)
        {
            ((Excel.PatrolGreed)o).earn = (System.Int32)v;
        }
        static object get_difficulty_3(ref object o)
        {
            return ((Excel.PatrolGreed)o).difficulty;
        }
        static void set_difficulty_3(ref object o, object v)
        {
            ((Excel.PatrolGreed)o).difficulty = (System.Int32)v;
        }


    }
}
