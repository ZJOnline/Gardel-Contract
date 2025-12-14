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
    unsafe class Excel_CrossArenaHonorBigTypeCfg_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.CrossArenaHonorBigTypeCfg);

            field = type.GetField("nameimage", flag);
            app.RegisterCLRFieldGetter(field, get_nameimage_0);
            app.RegisterCLRFieldSetter(field, set_nameimage_0);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_1);
            app.RegisterCLRFieldSetter(field, set_desc_1);
            field = type.GetField("bg", flag);
            app.RegisterCLRFieldGetter(field, get_bg_2);
            app.RegisterCLRFieldSetter(field, set_bg_2);
            field = type.GetField("bigtype", flag);
            app.RegisterCLRFieldGetter(field, get_bigtype_3);
            app.RegisterCLRFieldSetter(field, set_bigtype_3);


        }



        static object get_nameimage_0(ref object o)
        {
            return ((Excel.CrossArenaHonorBigTypeCfg)o).nameimage;
        }
        static void set_nameimage_0(ref object o, object v)
        {
            ((Excel.CrossArenaHonorBigTypeCfg)o).nameimage = (System.String)v;
        }
        static object get_desc_1(ref object o)
        {
            return ((Excel.CrossArenaHonorBigTypeCfg)o).desc;
        }
        static void set_desc_1(ref object o, object v)
        {
            ((Excel.CrossArenaHonorBigTypeCfg)o).desc = (System.Int32)v;
        }
        static object get_bg_2(ref object o)
        {
            return ((Excel.CrossArenaHonorBigTypeCfg)o).bg;
        }
        static void set_bg_2(ref object o, object v)
        {
            ((Excel.CrossArenaHonorBigTypeCfg)o).bg = (System.String)v;
        }
        static object get_bigtype_3(ref object o)
        {
            return ((Excel.CrossArenaHonorBigTypeCfg)o).bigtype;
        }
        static void set_bigtype_3(ref object o, object v)
        {
            ((Excel.CrossArenaHonorBigTypeCfg)o).bigtype = (System.Int32)v;
        }


    }
}
