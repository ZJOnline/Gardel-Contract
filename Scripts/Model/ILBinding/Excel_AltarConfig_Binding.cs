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
    unsafe class Excel_AltarConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.AltarConfig);

            field = type.GetField("probabilitydesc", flag);
            app.RegisterCLRFieldGetter(field, get_probabilitydesc_0);
            app.RegisterCLRFieldSetter(field, set_probabilitydesc_0);
            field = type.GetField("price", flag);
            app.RegisterCLRFieldGetter(field, get_price_1);
            app.RegisterCLRFieldSetter(field, set_price_1);
            field = type.GetField("mustgetdrawtimes", flag);
            app.RegisterCLRFieldGetter(field, get_mustgetdrawtimes_2);
            app.RegisterCLRFieldSetter(field, set_mustgetdrawtimes_2);


        }



        static object get_probabilitydesc_0(ref object o)
        {
            return ((Excel.AltarConfig)o).probabilitydesc;
        }
        static void set_probabilitydesc_0(ref object o, object v)
        {
            ((Excel.AltarConfig)o).probabilitydesc = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_price_1(ref object o)
        {
            return ((Excel.AltarConfig)o).price;
        }
        static void set_price_1(ref object o, object v)
        {
            ((Excel.AltarConfig)o).price = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_mustgetdrawtimes_2(ref object o)
        {
            return ((Excel.AltarConfig)o).mustgetdrawtimes;
        }
        static void set_mustgetdrawtimes_2(ref object o, object v)
        {
            ((Excel.AltarConfig)o).mustgetdrawtimes = (System.Int32)v;
        }


    }
}
