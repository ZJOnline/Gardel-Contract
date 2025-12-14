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
    unsafe class Excel_VIPConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.VIPConfig);

            field = type.GetField("minedailyrewardexrate", flag);
            app.RegisterCLRFieldGetter(field, get_minedailyrewardexrate_0);
            app.RegisterCLRFieldSetter(field, set_minedailyrewardexrate_0);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_1);
            app.RegisterCLRFieldSetter(field, set_id_1);
            field = type.GetField("plusboostowertimes", flag);
            app.RegisterCLRFieldGetter(field, get_plusboostowertimes_2);
            app.RegisterCLRFieldSetter(field, set_plusboostowertimes_2);
            field = type.GetField("goldexupperlimit", flag);
            app.RegisterCLRFieldGetter(field, get_goldexupperlimit_3);
            app.RegisterCLRFieldSetter(field, set_goldexupperlimit_3);
            field = type.GetField("glodexaddtion", flag);
            app.RegisterCLRFieldGetter(field, get_glodexaddtion_4);
            app.RegisterCLRFieldSetter(field, set_glodexaddtion_4);
            field = type.GetField("friendlimit", flag);
            app.RegisterCLRFieldGetter(field, get_friendlimit_5);
            app.RegisterCLRFieldSetter(field, set_friendlimit_5);
            field = type.GetField("frienditemgainlimit", flag);
            app.RegisterCLRFieldGetter(field, get_frienditemgainlimit_6);
            app.RegisterCLRFieldSetter(field, set_frienditemgainlimit_6);
            field = type.GetField("onhookexaddtion", flag);
            app.RegisterCLRFieldGetter(field, get_onhookexaddtion_7);
            app.RegisterCLRFieldSetter(field, set_onhookexaddtion_7);
            field = type.GetField("onhooktime", flag);
            app.RegisterCLRFieldGetter(field, get_onhooktime_8);
            app.RegisterCLRFieldSetter(field, set_onhooktime_8);
            field = type.GetField("quickonhooktimes", flag);
            app.RegisterCLRFieldGetter(field, get_quickonhooktimes_9);
            app.RegisterCLRFieldSetter(field, set_quickonhooktimes_9);
            field = type.GetField("rescopyexaddtion", flag);
            app.RegisterCLRFieldGetter(field, get_rescopyexaddtion_10);
            app.RegisterCLRFieldSetter(field, set_rescopyexaddtion_10);
            field = type.GetField("buyrescopylimit", flag);
            app.RegisterCLRFieldGetter(field, get_buyrescopylimit_11);
            app.RegisterCLRFieldSetter(field, set_buyrescopylimit_11);
            field = type.GetField("stonrriftrefreshlimitbuy", flag);
            app.RegisterCLRFieldGetter(field, get_stonrriftrefreshlimitbuy_12);
            app.RegisterCLRFieldSetter(field, set_stonrriftrefreshlimitbuy_12);
            field = type.GetField("bravechallengereborntimes", flag);
            app.RegisterCLRFieldGetter(field, get_bravechallengereborntimes_13);
            app.RegisterCLRFieldSetter(field, set_bravechallengereborntimes_13);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_14);
            app.RegisterCLRFieldSetter(field, set_desc_14);
            field = type.GetField("lvgiftbag", flag);
            app.RegisterCLRFieldGetter(field, get_lvgiftbag_15);
            app.RegisterCLRFieldSetter(field, set_lvgiftbag_15);
            field = type.GetField("buylvlgiftprice", flag);
            app.RegisterCLRFieldGetter(field, get_buylvlgiftprice_16);
            app.RegisterCLRFieldSetter(field, set_buylvlgiftprice_16);
            field = type.GetField("boutiquemanualrefreshlimit", flag);
            app.RegisterCLRFieldGetter(field, get_boutiquemanualrefreshlimit_17);
            app.RegisterCLRFieldSetter(field, set_boutiquemanualrefreshlimit_17);
            field = type.GetField("arenaticketbuylimit", flag);
            app.RegisterCLRFieldGetter(field, get_arenaticketbuylimit_18);
            app.RegisterCLRFieldSetter(field, set_arenaticketbuylimit_18);
            field = type.GetField("bosstowerchallengetimes", flag);
            app.RegisterCLRFieldGetter(field, get_bosstowerchallengetimes_19);
            app.RegisterCLRFieldSetter(field, set_bosstowerchallengetimes_19);
            field = type.GetField("cpdailyrevive", flag);
            app.RegisterCLRFieldGetter(field, get_cpdailyrevive_20);
            app.RegisterCLRFieldSetter(field, set_cpdailyrevive_20);
            field = type.GetField("cpweeklybuycount", flag);
            app.RegisterCLRFieldGetter(field, get_cpweeklybuycount_21);
            app.RegisterCLRFieldSetter(field, set_cpweeklybuycount_21);
            field = type.GetField("mineexaddition", flag);
            app.RegisterCLRFieldGetter(field, get_mineexaddition_22);
            app.RegisterCLRFieldSetter(field, set_mineexaddition_22);
            field = type.GetField("patrolreborntimes", flag);
            app.RegisterCLRFieldGetter(field, get_patrolreborntimes_23);
            app.RegisterCLRFieldSetter(field, set_patrolreborntimes_23);
            field = type.GetField("needtotalexp", flag);
            app.RegisterCLRFieldGetter(field, get_needtotalexp_24);
            app.RegisterCLRFieldSetter(field, set_needtotalexp_24);
            field = type.GetField("ghostbusterfreecount", flag);
            app.RegisterCLRFieldGetter(field, get_ghostbusterfreecount_25);
            app.RegisterCLRFieldSetter(field, set_ghostbusterfreecount_25);


        }



        static object get_minedailyrewardexrate_0(ref object o)
        {
            return ((Excel.VIPConfig)o).minedailyrewardexrate;
        }
        static void set_minedailyrewardexrate_0(ref object o, object v)
        {
            ((Excel.VIPConfig)o).minedailyrewardexrate = (System.Int32)v;
        }
        static object get_id_1(ref object o)
        {
            return ((Excel.VIPConfig)o).id;
        }
        static void set_id_1(ref object o, object v)
        {
            ((Excel.VIPConfig)o).id = (System.Int32)v;
        }
        static object get_plusboostowertimes_2(ref object o)
        {
            return ((Excel.VIPConfig)o).plusboostowertimes;
        }
        static void set_plusboostowertimes_2(ref object o, object v)
        {
            ((Excel.VIPConfig)o).plusboostowertimes = (System.Int32)v;
        }
        static object get_goldexupperlimit_3(ref object o)
        {
            return ((Excel.VIPConfig)o).goldexupperlimit;
        }
        static void set_goldexupperlimit_3(ref object o, object v)
        {
            ((Excel.VIPConfig)o).goldexupperlimit = (System.Int32)v;
        }
        static object get_glodexaddtion_4(ref object o)
        {
            return ((Excel.VIPConfig)o).glodexaddtion;
        }
        static void set_glodexaddtion_4(ref object o, object v)
        {
            ((Excel.VIPConfig)o).glodexaddtion = (System.Int32)v;
        }
        static object get_friendlimit_5(ref object o)
        {
            return ((Excel.VIPConfig)o).friendlimit;
        }
        static void set_friendlimit_5(ref object o, object v)
        {
            ((Excel.VIPConfig)o).friendlimit = (System.Int32)v;
        }
        static object get_frienditemgainlimit_6(ref object o)
        {
            return ((Excel.VIPConfig)o).frienditemgainlimit;
        }
        static void set_frienditemgainlimit_6(ref object o, object v)
        {
            ((Excel.VIPConfig)o).frienditemgainlimit = (System.Int32)v;
        }
        static object get_onhookexaddtion_7(ref object o)
        {
            return ((Excel.VIPConfig)o).onhookexaddtion;
        }
        static void set_onhookexaddtion_7(ref object o, object v)
        {
            ((Excel.VIPConfig)o).onhookexaddtion = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_onhooktime_8(ref object o)
        {
            return ((Excel.VIPConfig)o).onhooktime;
        }
        static void set_onhooktime_8(ref object o, object v)
        {
            ((Excel.VIPConfig)o).onhooktime = (System.Int32)v;
        }
        static object get_quickonhooktimes_9(ref object o)
        {
            return ((Excel.VIPConfig)o).quickonhooktimes;
        }
        static void set_quickonhooktimes_9(ref object o, object v)
        {
            ((Excel.VIPConfig)o).quickonhooktimes = (System.Int32)v;
        }
        static object get_rescopyexaddtion_10(ref object o)
        {
            return ((Excel.VIPConfig)o).rescopyexaddtion;
        }
        static void set_rescopyexaddtion_10(ref object o, object v)
        {
            ((Excel.VIPConfig)o).rescopyexaddtion = (System.Int32)v;
        }
        static object get_buyrescopylimit_11(ref object o)
        {
            return ((Excel.VIPConfig)o).buyrescopylimit;
        }
        static void set_buyrescopylimit_11(ref object o, object v)
        {
            ((Excel.VIPConfig)o).buyrescopylimit = (System.Int32)v;
        }
        static object get_stonrriftrefreshlimitbuy_12(ref object o)
        {
            return ((Excel.VIPConfig)o).stonrriftrefreshlimitbuy;
        }
        static void set_stonrriftrefreshlimitbuy_12(ref object o, object v)
        {
            ((Excel.VIPConfig)o).stonrriftrefreshlimitbuy = (System.Int32)v;
        }
        static object get_bravechallengereborntimes_13(ref object o)
        {
            return ((Excel.VIPConfig)o).bravechallengereborntimes;
        }
        static void set_bravechallengereborntimes_13(ref object o, object v)
        {
            ((Excel.VIPConfig)o).bravechallengereborntimes = (System.Int32)v;
        }
        static object get_desc_14(ref object o)
        {
            return ((Excel.VIPConfig)o).desc;
        }
        static void set_desc_14(ref object o, object v)
        {
            ((Excel.VIPConfig)o).desc = (System.Collections.Generic.List<System.Int32>)v;
        }
        static object get_lvgiftbag_15(ref object o)
        {
            return ((Excel.VIPConfig)o).lvgiftbag;
        }
        static void set_lvgiftbag_15(ref object o, object v)
        {
            ((Excel.VIPConfig)o).lvgiftbag = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_buylvlgiftprice_16(ref object o)
        {
            return ((Excel.VIPConfig)o).buylvlgiftprice;
        }
        static void set_buylvlgiftprice_16(ref object o, object v)
        {
            ((Excel.VIPConfig)o).buylvlgiftprice = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_boutiquemanualrefreshlimit_17(ref object o)
        {
            return ((Excel.VIPConfig)o).boutiquemanualrefreshlimit;
        }
        static void set_boutiquemanualrefreshlimit_17(ref object o, object v)
        {
            ((Excel.VIPConfig)o).boutiquemanualrefreshlimit = (System.Int32)v;
        }
        static object get_arenaticketbuylimit_18(ref object o)
        {
            return ((Excel.VIPConfig)o).arenaticketbuylimit;
        }
        static void set_arenaticketbuylimit_18(ref object o, object v)
        {
            ((Excel.VIPConfig)o).arenaticketbuylimit = (System.Int32)v;
        }
        static object get_bosstowerchallengetimes_19(ref object o)
        {
            return ((Excel.VIPConfig)o).bosstowerchallengetimes;
        }
        static void set_bosstowerchallengetimes_19(ref object o, object v)
        {
            ((Excel.VIPConfig)o).bosstowerchallengetimes = (System.Int32)v;
        }
        static object get_cpdailyrevive_20(ref object o)
        {
            return ((Excel.VIPConfig)o).cpdailyrevive;
        }
        static void set_cpdailyrevive_20(ref object o, object v)
        {
            ((Excel.VIPConfig)o).cpdailyrevive = (System.Int32)v;
        }
        static object get_cpweeklybuycount_21(ref object o)
        {
            return ((Excel.VIPConfig)o).cpweeklybuycount;
        }
        static void set_cpweeklybuycount_21(ref object o, object v)
        {
            ((Excel.VIPConfig)o).cpweeklybuycount = (System.Int32)v;
        }
        static object get_mineexaddition_22(ref object o)
        {
            return ((Excel.VIPConfig)o).mineexaddition;
        }
        static void set_mineexaddition_22(ref object o, object v)
        {
            ((Excel.VIPConfig)o).mineexaddition = (System.Int32)v;
        }
        static object get_patrolreborntimes_23(ref object o)
        {
            return ((Excel.VIPConfig)o).patrolreborntimes;
        }
        static void set_patrolreborntimes_23(ref object o, object v)
        {
            ((Excel.VIPConfig)o).patrolreborntimes = (System.Int32)v;
        }
        static object get_needtotalexp_24(ref object o)
        {
            return ((Excel.VIPConfig)o).needtotalexp;
        }
        static void set_needtotalexp_24(ref object o, object v)
        {
            ((Excel.VIPConfig)o).needtotalexp = (System.Int32)v;
        }
        static object get_ghostbusterfreecount_25(ref object o)
        {
            return ((Excel.VIPConfig)o).ghostbusterfreecount;
        }
        static void set_ghostbusterfreecount_25(ref object o, object v)
        {
            ((Excel.VIPConfig)o).ghostbusterfreecount = (System.Int32)v;
        }


    }
}
