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
    unsafe class Excel_FarmMineConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.FarmMineConfig);

            field = type.GetField("offerpriceconsume", flag);
            app.RegisterCLRFieldGetter(field, get_offerpriceconsume_0);
            app.RegisterCLRFieldSetter(field, set_offerpriceconsume_0);
            field = type.GetField("addpricepre", flag);
            app.RegisterCLRFieldGetter(field, get_addpricepre_1);
            app.RegisterCLRFieldSetter(field, set_addpricepre_1);
            field = type.GetField("offerpricitem", flag);
            app.RegisterCLRFieldGetter(field, get_offerpricitem_2);
            app.RegisterCLRFieldSetter(field, set_offerpricitem_2);
            field = type.GetField("harvesttimemax", flag);
            app.RegisterCLRFieldGetter(field, get_harvesttimemax_3);
            app.RegisterCLRFieldSetter(field, set_harvesttimemax_3);
            field = type.GetField("hot", flag);
            app.RegisterCLRFieldGetter(field, get_hot_4);
            app.RegisterCLRFieldSetter(field, set_hot_4);
            field = type.GetField("speedadd", flag);
            app.RegisterCLRFieldGetter(field, get_speedadd_5);
            app.RegisterCLRFieldSetter(field, set_speedadd_5);
            field = type.GetField("extawardtime", flag);
            app.RegisterCLRFieldGetter(field, get_extawardtime_6);
            app.RegisterCLRFieldSetter(field, set_extawardtime_6);


        }



        static object get_offerpriceconsume_0(ref object o)
        {
            return ((Excel.FarmMineConfig)o).offerpriceconsume;
        }
        static void set_offerpriceconsume_0(ref object o, object v)
        {
            ((Excel.FarmMineConfig)o).offerpriceconsume = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_addpricepre_1(ref object o)
        {
            return ((Excel.FarmMineConfig)o).addpricepre;
        }
        static void set_addpricepre_1(ref object o, object v)
        {
            ((Excel.FarmMineConfig)o).addpricepre = (System.Int32)v;
        }
        static object get_offerpricitem_2(ref object o)
        {
            return ((Excel.FarmMineConfig)o).offerpricitem;
        }
        static void set_offerpricitem_2(ref object o, object v)
        {
            ((Excel.FarmMineConfig)o).offerpricitem = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_harvesttimemax_3(ref object o)
        {
            return ((Excel.FarmMineConfig)o).harvesttimemax;
        }
        static void set_harvesttimemax_3(ref object o, object v)
        {
            ((Excel.FarmMineConfig)o).harvesttimemax = (System.Int32)v;
        }
        static object get_hot_4(ref object o)
        {
            return ((Excel.FarmMineConfig)o).hot;
        }
        static void set_hot_4(ref object o, object v)
        {
            ((Excel.FarmMineConfig)o).hot = (System.Int32)v;
        }
        static object get_speedadd_5(ref object o)
        {
            return ((Excel.FarmMineConfig)o).speedadd;
        }
        static void set_speedadd_5(ref object o, object v)
        {
            ((Excel.FarmMineConfig)o).speedadd = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_extawardtime_6(ref object o)
        {
            return ((Excel.FarmMineConfig)o).extawardtime;
        }
        static void set_extawardtime_6(ref object o, object v)
        {
            ((Excel.FarmMineConfig)o).extawardtime = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }


    }
}
