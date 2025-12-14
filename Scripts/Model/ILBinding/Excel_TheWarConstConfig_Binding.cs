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
    unsafe class Excel_TheWarConstConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.TheWarConstConfig);

            field = type.GetField("cooldown_of_claimafkreward", flag);
            app.RegisterCLRFieldGetter(field, get_cooldown_of_claimafkreward_0);
            app.RegisterCLRFieldSetter(field, set_cooldown_of_claimafkreward_0);
            field = type.GetField("buybackcost", flag);
            app.RegisterCLRFieldGetter(field, get_buybackcost_1);
            app.RegisterCLRFieldSetter(field, set_buybackcost_1);
            field = type.GetField("buystamiacost", flag);
            app.RegisterCLRFieldGetter(field, get_buystamiacost_2);
            app.RegisterCLRFieldSetter(field, set_buystamiacost_2);
            field = type.GetField("preendtime", flag);
            app.RegisterCLRFieldGetter(field, get_preendtime_3);
            app.RegisterCLRFieldSetter(field, set_preendtime_3);
            field = type.GetField("mosterfightstarrecoverenergy", flag);
            app.RegisterCLRFieldGetter(field, get_mosterfightstarrecoverenergy_4);
            app.RegisterCLRFieldSetter(field, set_mosterfightstarrecoverenergy_4);
            field = type.GetField("playerfightstarrecoverenergy", flag);
            app.RegisterCLRFieldGetter(field, get_playerfightstarrecoverenergy_5);
            app.RegisterCLRFieldSetter(field, set_playerfightstarrecoverenergy_5);


        }



        static object get_cooldown_of_claimafkreward_0(ref object o)
        {
            return ((Excel.TheWarConstConfig)o).cooldown_of_claimafkreward;
        }
        static void set_cooldown_of_claimafkreward_0(ref object o, object v)
        {
            ((Excel.TheWarConstConfig)o).cooldown_of_claimafkreward = (System.Int32)v;
        }
        static object get_buybackcost_1(ref object o)
        {
            return ((Excel.TheWarConstConfig)o).buybackcost;
        }
        static void set_buybackcost_1(ref object o, object v)
        {
            ((Excel.TheWarConstConfig)o).buybackcost = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_buystamiacost_2(ref object o)
        {
            return ((Excel.TheWarConstConfig)o).buystamiacost;
        }
        static void set_buystamiacost_2(ref object o, object v)
        {
            ((Excel.TheWarConstConfig)o).buystamiacost = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_preendtime_3(ref object o)
        {
            return ((Excel.TheWarConstConfig)o).preendtime;
        }
        static void set_preendtime_3(ref object o, object v)
        {
            ((Excel.TheWarConstConfig)o).preendtime = (System.Int32)v;
        }
        static object get_mosterfightstarrecoverenergy_4(ref object o)
        {
            return ((Excel.TheWarConstConfig)o).mosterfightstarrecoverenergy;
        }
        static void set_mosterfightstarrecoverenergy_4(ref object o, object v)
        {
            ((Excel.TheWarConstConfig)o).mosterfightstarrecoverenergy = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_playerfightstarrecoverenergy_5(ref object o)
        {
            return ((Excel.TheWarConstConfig)o).playerfightstarrecoverenergy;
        }
        static void set_playerfightstarrecoverenergy_5(ref object o, object v)
        {
            ((Excel.TheWarConstConfig)o).playerfightstarrecoverenergy = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
