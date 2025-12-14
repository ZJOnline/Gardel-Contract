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
    unsafe class Excel_CrossArenaLvCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrossArenaLvCfg);

            field = type.GetField("mist_pointgoldstonereduction", flag);
            app.RegisterCLRFieldGetter(field, get_mist_pointgoldstonereduction_0);
            app.RegisterCLRFieldSetter(field, set_mist_pointgoldstonereduction_0);
            field = type.GetField("mist_buystaminaconsume", flag);
            app.RegisterCLRFieldGetter(field, get_mist_buystaminaconsume_1);
            app.RegisterCLRFieldSetter(field, set_mist_buystaminaconsume_1);
            field = type.GetField("lv", flag);
            app.RegisterCLRFieldGetter(field, get_lv_2);
            app.RegisterCLRFieldSetter(field, set_lv_2);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_3);
            app.RegisterCLRFieldSetter(field, set_icon_3);
            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_4);
            app.RegisterCLRFieldSetter(field, set_name_4);
            field = type.GetField("serialwinprotect", flag);
            app.RegisterCLRFieldGetter(field, get_serialwinprotect_5);
            app.RegisterCLRFieldSetter(field, set_serialwinprotect_5);
            field = type.GetField("week_box_tips", flag);
            app.RegisterCLRFieldGetter(field, get_week_box_tips_6);
            app.RegisterCLRFieldSetter(field, set_week_box_tips_6);
            field = type.GetField("crazyduelcanrefresh", flag);
            app.RegisterCLRFieldGetter(field, get_crazyduelcanrefresh_7);
            app.RegisterCLRFieldSetter(field, set_crazyduelcanrefresh_7);
            field = type.GetField("nextlvlexp", flag);
            app.RegisterCLRFieldGetter(field, get_nextlvlexp_8);
            app.RegisterCLRFieldSetter(field, set_nextlvlexp_8);
            field = type.GetField("mist_callbossreductiontip", flag);
            app.RegisterCLRFieldGetter(field, get_mist_callbossreductiontip_9);
            app.RegisterCLRFieldSetter(field, set_mist_callbossreductiontip_9);
            field = type.GetField("mist_pointgoldstonetip", flag);
            app.RegisterCLRFieldGetter(field, get_mist_pointgoldstonetip_10);
            app.RegisterCLRFieldSetter(field, set_mist_pointgoldstonetip_10);
            field = type.GetField("bgframeres", flag);
            app.RegisterCLRFieldGetter(field, get_bgframeres_11);
            app.RegisterCLRFieldSetter(field, set_bgframeres_11);
            field = type.GetField("week_box_icon", flag);
            app.RegisterCLRFieldGetter(field, get_week_box_icon_12);
            app.RegisterCLRFieldSetter(field, set_week_box_icon_12);
            field = type.GetField("goodsdiscount", flag);
            app.RegisterCLRFieldGetter(field, get_goodsdiscount_13);
            app.RegisterCLRFieldSetter(field, set_goodsdiscount_13);
            field = type.GetField("freeltatt", flag);
            app.RegisterCLRFieldGetter(field, get_freeltatt_14);
            app.RegisterCLRFieldSetter(field, set_freeltatt_14);
            field = type.GetField("cprevivetimes", flag);
            app.RegisterCLRFieldGetter(field, get_cprevivetimes_15);
            app.RegisterCLRFieldSetter(field, set_cprevivetimes_15);
            field = type.GetField("cpweeklybuycount", flag);
            app.RegisterCLRFieldGetter(field, get_cpweeklybuycount_16);
            app.RegisterCLRFieldSetter(field, set_cpweeklybuycount_16);
            field = type.GetField("mist_buystaminatip", flag);
            app.RegisterCLRFieldGetter(field, get_mist_buystaminatip_17);
            app.RegisterCLRFieldSetter(field, set_mist_buystaminatip_17);


        }



        static object get_mist_pointgoldstonereduction_0(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).mist_pointgoldstonereduction;
        }
        static void set_mist_pointgoldstonereduction_0(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).mist_pointgoldstonereduction = (System.Int32)v;
        }
        static object get_mist_buystaminaconsume_1(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).mist_buystaminaconsume;
        }
        static void set_mist_buystaminaconsume_1(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).mist_buystaminaconsume = (System.Int32)v;
        }
        static object get_lv_2(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).lv;
        }
        static void set_lv_2(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).lv = (System.Int32)v;
        }
        static object get_icon_3(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).icon;
        }
        static void set_icon_3(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).icon = (System.String)v;
        }
        static object get_name_4(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).name;
        }
        static void set_name_4(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).name = (System.Int32)v;
        }
        static object get_serialwinprotect_5(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).serialwinprotect;
        }
        static void set_serialwinprotect_5(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).serialwinprotect = (System.Int32)v;
        }
        static object get_week_box_tips_6(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).week_box_tips;
        }
        static void set_week_box_tips_6(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).week_box_tips = (System.Int32)v;
        }
        static object get_crazyduelcanrefresh_7(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).crazyduelcanrefresh;
        }
        static void set_crazyduelcanrefresh_7(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).crazyduelcanrefresh = (System.Int32)v;
        }
        static object get_nextlvlexp_8(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).nextlvlexp;
        }
        static void set_nextlvlexp_8(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).nextlvlexp = (System.Int32)v;
        }
        static object get_mist_callbossreductiontip_9(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).mist_callbossreductiontip;
        }
        static void set_mist_callbossreductiontip_9(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).mist_callbossreductiontip = (System.Int32)v;
        }
        static object get_mist_pointgoldstonetip_10(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).mist_pointgoldstonetip;
        }
        static void set_mist_pointgoldstonetip_10(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).mist_pointgoldstonetip = (System.Int32)v;
        }
        static object get_bgframeres_11(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).bgframeres;
        }
        static void set_bgframeres_11(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).bgframeres = (System.String)v;
        }
        static object get_week_box_icon_12(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).week_box_icon;
        }
        static void set_week_box_icon_12(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).week_box_icon = (System.String)v;
        }
        static object get_goodsdiscount_13(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).goodsdiscount;
        }
        static void set_goodsdiscount_13(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).goodsdiscount = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_freeltatt_14(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).freeltatt;
        }
        static void set_freeltatt_14(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).freeltatt = (System.Int32)v;
        }
        static object get_cprevivetimes_15(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).cprevivetimes;
        }
        static void set_cprevivetimes_15(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).cprevivetimes = (System.Int32)v;
        }
        static object get_cpweeklybuycount_16(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).cpweeklybuycount;
        }
        static void set_cpweeklybuycount_16(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).cpweeklybuycount = (System.Int32)v;
        }
        static object get_mist_buystaminatip_17(ref object o)
        {
            return ((Excel.CrossArenaLvCfg)o).mist_buystaminatip;
        }
        static void set_mist_buystaminatip_17(ref object o, object v)
        {
            ((Excel.CrossArenaLvCfg)o).mist_buystaminatip = (System.Int32)v;
        }


    }
}
