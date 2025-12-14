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
    unsafe class C_StatisticData_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::C_StatisticData);

            field = type.GetField("damage", flag);
            app.RegisterCLRFieldGetter(field, get_damage_0);
            app.RegisterCLRFieldSetter(field, set_damage_0);
            field = type.GetField("damaged", flag);
            app.RegisterCLRFieldGetter(field, get_damaged_1);
            app.RegisterCLRFieldSetter(field, set_damaged_1);
            field = type.GetField("cure", flag);
            app.RegisterCLRFieldGetter(field, get_cure_2);
            app.RegisterCLRFieldSetter(field, set_cure_2);
            field = type.GetField("cured", flag);
            app.RegisterCLRFieldGetter(field, get_cured_3);
            app.RegisterCLRFieldSetter(field, set_cured_3);


        }



        static object get_damage_0(ref object o)
        {
            return ((global::C_StatisticData)o).damage;
        }
        static void set_damage_0(ref object o, object v)
        {
            ((global::C_StatisticData)o).damage = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)v;
        }
        static object get_damaged_1(ref object o)
        {
            return ((global::C_StatisticData)o).damaged;
        }
        static void set_damaged_1(ref object o, object v)
        {
            ((global::C_StatisticData)o).damaged = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)v;
        }
        static object get_cure_2(ref object o)
        {
            return ((global::C_StatisticData)o).cure;
        }
        static void set_cure_2(ref object o, object v)
        {
            ((global::C_StatisticData)o).cure = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)v;
        }
        static object get_cured_3(ref object o)
        {
            return ((global::C_StatisticData)o).cured;
        }
        static void set_cured_3(ref object o, object v)
        {
            ((global::C_StatisticData)o).cured = (FightLogic_Model.Scripts.Core.Math.FixedPoint.Fix64)v;
        }


    }
}
