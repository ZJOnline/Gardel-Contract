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
    unsafe class Excel_NewForeignInvasionBuildingsConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.NewForeignInvasionBuildingsConfig);

            field = type.GetField("freerewards", flag);
            app.RegisterCLRFieldGetter(field, get_freerewards_0);
            app.RegisterCLRFieldSetter(field, set_freerewards_0);
            field = type.GetField("firename", flag);
            app.RegisterCLRFieldGetter(field, get_firename_1);
            app.RegisterCLRFieldSetter(field, set_firename_1);
            field = type.GetField("firey", flag);
            app.RegisterCLRFieldGetter(field, get_firey_2);
            app.RegisterCLRFieldSetter(field, set_firey_2);
            field = type.GetField("delaytime", flag);
            app.RegisterCLRFieldGetter(field, get_delaytime_3);
            app.RegisterCLRFieldSetter(field, set_delaytime_3);
            field = type.GetField("stonesize", flag);
            app.RegisterCLRFieldGetter(field, get_stonesize_4);
            app.RegisterCLRFieldSetter(field, set_stonesize_4);
            field = type.GetField("y", flag);
            app.RegisterCLRFieldGetter(field, get_y_5);
            app.RegisterCLRFieldSetter(field, set_y_5);
            field = type.GetField("fightmake", flag);
            app.RegisterCLRFieldGetter(field, get_fightmake_6);
            app.RegisterCLRFieldSetter(field, set_fightmake_6);


        }



        static object get_freerewards_0(ref object o)
        {
            return ((Excel.NewForeignInvasionBuildingsConfig)o).freerewards;
        }
        static void set_freerewards_0(ref object o, object v)
        {
            ((Excel.NewForeignInvasionBuildingsConfig)o).freerewards = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_firename_1(ref object o)
        {
            return ((Excel.NewForeignInvasionBuildingsConfig)o).firename;
        }
        static void set_firename_1(ref object o, object v)
        {
            ((Excel.NewForeignInvasionBuildingsConfig)o).firename = (System.String)v;
        }
        static object get_firey_2(ref object o)
        {
            return ((Excel.NewForeignInvasionBuildingsConfig)o).firey;
        }
        static void set_firey_2(ref object o, object v)
        {
            ((Excel.NewForeignInvasionBuildingsConfig)o).firey = (System.Single)v;
        }
        static object get_delaytime_3(ref object o)
        {
            return ((Excel.NewForeignInvasionBuildingsConfig)o).delaytime;
        }
        static void set_delaytime_3(ref object o, object v)
        {
            ((Excel.NewForeignInvasionBuildingsConfig)o).delaytime = (System.Single)v;
        }
        static object get_stonesize_4(ref object o)
        {
            return ((Excel.NewForeignInvasionBuildingsConfig)o).stonesize;
        }
        static void set_stonesize_4(ref object o, object v)
        {
            ((Excel.NewForeignInvasionBuildingsConfig)o).stonesize = (System.Single)v;
        }
        static object get_y_5(ref object o)
        {
            return ((Excel.NewForeignInvasionBuildingsConfig)o).y;
        }
        static void set_y_5(ref object o, object v)
        {
            ((Excel.NewForeignInvasionBuildingsConfig)o).y = (System.Single)v;
        }
        static object get_fightmake_6(ref object o)
        {
            return ((Excel.NewForeignInvasionBuildingsConfig)o).fightmake;
        }
        static void set_fightmake_6(ref object o, object v)
        {
            ((Excel.NewForeignInvasionBuildingsConfig)o).fightmake = (System.Int32)v;
        }


    }
}
