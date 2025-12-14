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
    unsafe class Excel_WishWellConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.WishWellConfig);

            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_0);
            app.RegisterCLRFieldSetter(field, set_id_0);
            field = type.GetField("replenishsignprice", flag);
            app.RegisterCLRFieldGetter(field, get_replenishsignprice_1);
            app.RegisterCLRFieldSetter(field, set_replenishsignprice_1);
            field = type.GetField("makeupprice", flag);
            app.RegisterCLRFieldGetter(field, get_makeupprice_2);
            app.RegisterCLRFieldSetter(field, set_makeupprice_2);
            field = type.GetField("claimday", flag);
            app.RegisterCLRFieldGetter(field, get_claimday_3);
            app.RegisterCLRFieldSetter(field, set_claimday_3);
            field = type.GetField("describ", flag);
            app.RegisterCLRFieldGetter(field, get_describ_4);
            app.RegisterCLRFieldSetter(field, set_describ_4);
            field = type.GetField("rewardoptions", flag);
            app.RegisterCLRFieldGetter(field, get_rewardoptions_5);
            app.RegisterCLRFieldSetter(field, set_rewardoptions_5);


        }



        static object get_id_0(ref object o)
        {
            return ((Excel.WishWellConfig)o).id;
        }
        static void set_id_0(ref object o, object v)
        {
            ((Excel.WishWellConfig)o).id = (System.Int32)v;
        }
        static object get_replenishsignprice_1(ref object o)
        {
            return ((Excel.WishWellConfig)o).replenishsignprice;
        }
        static void set_replenishsignprice_1(ref object o, object v)
        {
            ((Excel.WishWellConfig)o).replenishsignprice = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_makeupprice_2(ref object o)
        {
            return ((Excel.WishWellConfig)o).makeupprice;
        }
        static void set_makeupprice_2(ref object o, object v)
        {
            ((Excel.WishWellConfig)o).makeupprice = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_claimday_3(ref object o)
        {
            return ((Excel.WishWellConfig)o).claimday;
        }
        static void set_claimday_3(ref object o, object v)
        {
            ((Excel.WishWellConfig)o).claimday = (System.Int32)v;
        }
        static object get_describ_4(ref object o)
        {
            return ((Excel.WishWellConfig)o).describ;
        }
        static void set_describ_4(ref object o, object v)
        {
            ((Excel.WishWellConfig)o).describ = (System.Int32)v;
        }
        static object get_rewardoptions_5(ref object o)
        {
            return ((Excel.WishWellConfig)o).rewardoptions;
        }
        static void set_rewardoptions_5(ref object o, object v)
        {
            ((Excel.WishWellConfig)o).rewardoptions = (System.Int32)v;
        }


    }
}
