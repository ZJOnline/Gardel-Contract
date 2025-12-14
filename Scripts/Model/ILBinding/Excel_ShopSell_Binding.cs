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
    unsafe class Excel_ShopSell_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.ShopSell);

            field = type.GetField("cargo", flag);
            app.RegisterCLRFieldGetter(field, get_cargo_0);
            app.RegisterCLRFieldSetter(field, set_cargo_0);
            field = type.GetField("maxbuyonetime", flag);
            app.RegisterCLRFieldGetter(field, get_maxbuyonetime_1);
            app.RegisterCLRFieldSetter(field, set_maxbuyonetime_1);
            field = type.GetField("price", flag);
            app.RegisterCLRFieldGetter(field, get_price_2);
            app.RegisterCLRFieldSetter(field, set_price_2);
            field = type.GetField("buylimit", flag);
            app.RegisterCLRFieldGetter(field, get_buylimit_3);
            app.RegisterCLRFieldSetter(field, set_buylimit_3);
            field = type.GetField("tag", flag);
            app.RegisterCLRFieldGetter(field, get_tag_4);
            app.RegisterCLRFieldSetter(field, set_tag_4);
            field = type.GetField("originalprice", flag);
            app.RegisterCLRFieldGetter(field, get_originalprice_5);
            app.RegisterCLRFieldSetter(field, set_originalprice_5);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_6);
            app.RegisterCLRFieldSetter(field, set_id_6);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_7);
            app.RegisterCLRFieldSetter(field, set_name_7);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_8);
            app.RegisterCLRFieldSetter(field, set_desc_8);
            field = type.GetField("shopid", flag);
            app.RegisterCLRFieldGetter(field, get_shopid_9);
            app.RegisterCLRFieldSetter(field, set_shopid_9);
            field = type.GetField("rarity", flag);
            app.RegisterCLRFieldGetter(field, get_rarity_10);
            app.RegisterCLRFieldSetter(field, set_rarity_10);
            field = type.GetField("unlockcondtion", flag);
            app.RegisterCLRFieldGetter(field, get_unlockcondtion_11);
            app.RegisterCLRFieldSetter(field, set_unlockcondtion_11);
            field = type.GetField("locktip", flag);
            app.RegisterCLRFieldGetter(field, get_locktip_12);
            app.RegisterCLRFieldSetter(field, set_locktip_12);
            field = type.GetField("discounttype", flag);
            app.RegisterCLRFieldGetter(field, get_discounttype_13);
            app.RegisterCLRFieldSetter(field, set_discounttype_13);
            field = type.GetField("selling", flag);
            app.RegisterCLRFieldGetter(field, get_selling_14);
            app.RegisterCLRFieldSetter(field, set_selling_14);


        }



        static object get_cargo_0(ref object o)
        {
            return ((Excel.ShopSell)o).cargo;
        }
        static void set_cargo_0(ref object o, object v)
        {
            ((Excel.ShopSell)o).cargo = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_maxbuyonetime_1(ref object o)
        {
            return ((Excel.ShopSell)o).maxbuyonetime;
        }
        static void set_maxbuyonetime_1(ref object o, object v)
        {
            ((Excel.ShopSell)o).maxbuyonetime = (System.Int32)v;
        }
        static object get_price_2(ref object o)
        {
            return ((Excel.ShopSell)o).price;
        }
        static void set_price_2(ref object o, object v)
        {
            ((Excel.ShopSell)o).price = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_buylimit_3(ref object o)
        {
            return ((Excel.ShopSell)o).buylimit;
        }
        static void set_buylimit_3(ref object o, object v)
        {
            ((Excel.ShopSell)o).buylimit = (System.Int32)v;
        }
        static object get_tag_4(ref object o)
        {
            return ((Excel.ShopSell)o).tag;
        }
        static void set_tag_4(ref object o, object v)
        {
            ((Excel.ShopSell)o).tag = (System.Int32)v;
        }
        static object get_originalprice_5(ref object o)
        {
            return ((Excel.ShopSell)o).originalprice;
        }
        static void set_originalprice_5(ref object o, object v)
        {
            ((Excel.ShopSell)o).originalprice = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_id_6(ref object o)
        {
            return ((Excel.ShopSell)o).id;
        }
        static void set_id_6(ref object o, object v)
        {
            ((Excel.ShopSell)o).id = (System.Int32)v;
        }
        static object get_name_7(ref object o)
        {
            return ((Excel.ShopSell)o).name;
        }
        static void set_name_7(ref object o, object v)
        {
            ((Excel.ShopSell)o).name = (System.Int32)v;
        }
        static object get_desc_8(ref object o)
        {
            return ((Excel.ShopSell)o).desc;
        }
        static void set_desc_8(ref object o, object v)
        {
            ((Excel.ShopSell)o).desc = (System.Int32)v;
        }
        static object get_shopid_9(ref object o)
        {
            return ((Excel.ShopSell)o).shopid;
        }
        static void set_shopid_9(ref object o, object v)
        {
            ((Excel.ShopSell)o).shopid = (System.Int32)v;
        }
        static object get_rarity_10(ref object o)
        {
            return ((Excel.ShopSell)o).rarity;
        }
        static void set_rarity_10(ref object o, object v)
        {
            ((Excel.ShopSell)o).rarity = (System.Int32)v;
        }
        static object get_unlockcondtion_11(ref object o)
        {
            return ((Excel.ShopSell)o).unlockcondtion;
        }
        static void set_unlockcondtion_11(ref object o, object v)
        {
            ((Excel.ShopSell)o).unlockcondtion = (System.Int32)v;
        }
        static object get_locktip_12(ref object o)
        {
            return ((Excel.ShopSell)o).locktip;
        }
        static void set_locktip_12(ref object o, object v)
        {
            ((Excel.ShopSell)o).locktip = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_discounttype_13(ref object o)
        {
            return ((Excel.ShopSell)o).discounttype;
        }
        static void set_discounttype_13(ref object o, object v)
        {
            ((Excel.ShopSell)o).discounttype = (System.Int32)v;
        }
        static object get_selling_14(ref object o)
        {
            return ((Excel.ShopSell)o).selling;
        }
        static void set_selling_14(ref object o, object v)
        {
            ((Excel.ShopSell)o).selling = (System.Boolean)v;
        }


    }
}
