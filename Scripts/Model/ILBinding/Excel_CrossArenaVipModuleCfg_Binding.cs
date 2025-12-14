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
    unsafe class Excel_CrossArenaVipModuleCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrossArenaVipModuleCfg);

            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_0);
            app.RegisterCLRFieldSetter(field, set_desc_0);
            field = type.GetField("viplvl", flag);
            app.RegisterCLRFieldGetter(field, get_viplvl_1);
            app.RegisterCLRFieldSetter(field, set_viplvl_1);
            field = type.GetField("icon", flag);
            app.RegisterCLRFieldGetter(field, get_icon_2);
            app.RegisterCLRFieldSetter(field, set_icon_2);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_3);
            app.RegisterCLRFieldSetter(field, set_id_3);


        }



        static object get_desc_0(ref object o)
        {
            return ((Excel.CrossArenaVipModuleCfg)o).desc;
        }
        static void set_desc_0(ref object o, object v)
        {
            ((Excel.CrossArenaVipModuleCfg)o).desc = (System.Int32)v;
        }
        static object get_viplvl_1(ref object o)
        {
            return ((Excel.CrossArenaVipModuleCfg)o).viplvl;
        }
        static void set_viplvl_1(ref object o, object v)
        {
            ((Excel.CrossArenaVipModuleCfg)o).viplvl = (System.Int32)v;
        }
        static object get_icon_2(ref object o)
        {
            return ((Excel.CrossArenaVipModuleCfg)o).icon;
        }
        static void set_icon_2(ref object o, object v)
        {
            ((Excel.CrossArenaVipModuleCfg)o).icon = (System.String)v;
        }
        static object get_id_3(ref object o)
        {
            return ((Excel.CrossArenaVipModuleCfg)o).id;
        }
        static void set_id_3(ref object o, object v)
        {
            ((Excel.CrossArenaVipModuleCfg)o).id = (System.Int32)v;
        }


    }
}
