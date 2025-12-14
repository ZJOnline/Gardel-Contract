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
    unsafe class Excel_BossTowerConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.BossTowerConfig);

            field = type.GetField("unbeatablefirstreward", flag);
            app.RegisterCLRFieldGetter(field, get_unbeatablefirstreward_0);
            app.RegisterCLRFieldSetter(field, set_unbeatablefirstreward_0);
            field = type.GetField("id", flag);
            app.RegisterCLRFieldGetter(field, get_id_1);
            app.RegisterCLRFieldSetter(field, set_id_1);
            field = type.GetField("passlimit", flag);
            app.RegisterCLRFieldGetter(field, get_passlimit_2);
            app.RegisterCLRFieldSetter(field, set_passlimit_2);
            field = type.GetField("unlevel", flag);
            app.RegisterCLRFieldGetter(field, get_unlevel_3);
            app.RegisterCLRFieldSetter(field, set_unlevel_3);
            field = type.GetField("unbeatablefightmakeid", flag);
            app.RegisterCLRFieldGetter(field, get_unbeatablefightmakeid_4);
            app.RegisterCLRFieldSetter(field, set_unbeatablefightmakeid_4);


        }



        static object get_unbeatablefirstreward_0(ref object o)
        {
            return ((Excel.BossTowerConfig)o).unbeatablefirstreward;
        }
        static void set_unbeatablefirstreward_0(ref object o, object v)
        {
            ((Excel.BossTowerConfig)o).unbeatablefirstreward = (System.Int32)v;
        }
        static object get_id_1(ref object o)
        {
            return ((Excel.BossTowerConfig)o).id;
        }
        static void set_id_1(ref object o, object v)
        {
            ((Excel.BossTowerConfig)o).id = (System.Int32)v;
        }
        static object get_passlimit_2(ref object o)
        {
            return ((Excel.BossTowerConfig)o).passlimit;
        }
        static void set_passlimit_2(ref object o, object v)
        {
            ((Excel.BossTowerConfig)o).passlimit = (System.Int32)v;
        }
        static object get_unlevel_3(ref object o)
        {
            return ((Excel.BossTowerConfig)o).unlevel;
        }
        static void set_unlevel_3(ref object o, object v)
        {
            ((Excel.BossTowerConfig)o).unlevel = (System.Int32)v;
        }
        static object get_unbeatablefightmakeid_4(ref object o)
        {
            return ((Excel.BossTowerConfig)o).unbeatablefightmakeid;
        }
        static void set_unbeatablefightmakeid_4(ref object o, object v)
        {
            ((Excel.BossTowerConfig)o).unbeatablefightmakeid = (System.Int32)v;
        }


    }
}
