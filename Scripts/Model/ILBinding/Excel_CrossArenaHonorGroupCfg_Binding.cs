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
    unsafe class Excel_CrossArenaHonorGroupCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrossArenaHonorGroupCfg);

            field = type.GetField("name", flag);
            app.RegisterCLRFieldGetter(field, get_name_0);
            app.RegisterCLRFieldSetter(field, set_name_0);
            field = type.GetField("prefab", flag);
            app.RegisterCLRFieldGetter(field, get_prefab_1);
            app.RegisterCLRFieldSetter(field, set_prefab_1);
            field = type.GetField("redpointname", flag);
            app.RegisterCLRFieldGetter(field, get_redpointname_2);
            app.RegisterCLRFieldSetter(field, set_redpointname_2);
            field = type.GetField("bigtypelist", flag);
            app.RegisterCLRFieldGetter(field, get_bigtypelist_3);
            app.RegisterCLRFieldSetter(field, set_bigtypelist_3);


        }



        static object get_name_0(ref object o)
        {
            return ((Excel.CrossArenaHonorGroupCfg)o).name;
        }
        static void set_name_0(ref object o, object v)
        {
            ((Excel.CrossArenaHonorGroupCfg)o).name = (System.Int32)v;
        }
        static object get_prefab_1(ref object o)
        {
            return ((Excel.CrossArenaHonorGroupCfg)o).prefab;
        }
        static void set_prefab_1(ref object o, object v)
        {
            ((Excel.CrossArenaHonorGroupCfg)o).prefab = (System.String)v;
        }
        static object get_redpointname_2(ref object o)
        {
            return ((Excel.CrossArenaHonorGroupCfg)o).redpointname;
        }
        static void set_redpointname_2(ref object o, object v)
        {
            ((Excel.CrossArenaHonorGroupCfg)o).redpointname = (System.String)v;
        }
        static object get_bigtypelist_3(ref object o)
        {
            return ((Excel.CrossArenaHonorGroupCfg)o).bigtypelist;
        }
        static void set_bigtypelist_3(ref object o, object v)
        {
            ((Excel.CrossArenaHonorGroupCfg)o).bigtypelist = (System.Collections.Generic.List<System.Int32>)v;
        }


    }
}
