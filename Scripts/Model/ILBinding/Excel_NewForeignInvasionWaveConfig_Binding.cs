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
    unsafe class Excel_NewForeignInvasionWaveConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.NewForeignInvasionWaveConfig);

            field = type.GetField("linkbuildingid", flag);
            app.RegisterCLRFieldGetter(field, get_linkbuildingid_0);
            app.RegisterCLRFieldSetter(field, set_linkbuildingid_0);
            field = type.GetField("wave", flag);
            app.RegisterCLRFieldGetter(field, get_wave_1);
            app.RegisterCLRFieldSetter(field, set_wave_1);
            field = type.GetField("battlerewards", flag);
            app.RegisterCLRFieldGetter(field, get_battlerewards_2);
            app.RegisterCLRFieldSetter(field, set_battlerewards_2);


        }



        static object get_linkbuildingid_0(ref object o)
        {
            return ((Excel.NewForeignInvasionWaveConfig)o).linkbuildingid;
        }
        static void set_linkbuildingid_0(ref object o, object v)
        {
            ((Excel.NewForeignInvasionWaveConfig)o).linkbuildingid = (System.Int32)v;
        }
        static object get_wave_1(ref object o)
        {
            return ((Excel.NewForeignInvasionWaveConfig)o).wave;
        }
        static void set_wave_1(ref object o, object v)
        {
            ((Excel.NewForeignInvasionWaveConfig)o).wave = (System.Int32)v;
        }
        static object get_battlerewards_2(ref object o)
        {
            return ((Excel.NewForeignInvasionWaveConfig)o).battlerewards;
        }
        static void set_battlerewards_2(ref object o, object v)
        {
            ((Excel.NewForeignInvasionWaveConfig)o).battlerewards = (System.Int32)v;
        }


    }
}
