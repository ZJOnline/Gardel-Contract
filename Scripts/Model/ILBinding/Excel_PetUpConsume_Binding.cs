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
    unsafe class Excel_PetUpConsume_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetUpConsume);

            field = type.GetField("upconsume", flag);
            app.RegisterCLRFieldGetter(field, get_upconsume_0);
            app.RegisterCLRFieldSetter(field, set_upconsume_0);
            field = type.GetField("extraconsume", flag);
            app.RegisterCLRFieldGetter(field, get_extraconsume_1);
            app.RegisterCLRFieldSetter(field, set_extraconsume_1);
            field = type.GetField("uplvl", flag);
            app.RegisterCLRFieldGetter(field, get_uplvl_2);
            app.RegisterCLRFieldSetter(field, set_uplvl_2);
            field = type.GetField("petcfgid", flag);
            app.RegisterCLRFieldGetter(field, get_petcfgid_3);
            app.RegisterCLRFieldSetter(field, set_petcfgid_3);
            field = type.GetField("uptype", flag);
            app.RegisterCLRFieldGetter(field, get_uptype_4);
            app.RegisterCLRFieldSetter(field, set_uptype_4);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }



        static object get_upconsume_0(ref object o)
        {
            return ((Excel.PetUpConsume)o).upconsume;
        }
        static void set_upconsume_0(ref object o, object v)
        {
            ((Excel.PetUpConsume)o).upconsume = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_extraconsume_1(ref object o)
        {
            return ((Excel.PetUpConsume)o).extraconsume;
        }
        static void set_extraconsume_1(ref object o, object v)
        {
            ((Excel.PetUpConsume)o).extraconsume = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_uplvl_2(ref object o)
        {
            return ((Excel.PetUpConsume)o).uplvl;
        }
        static void set_uplvl_2(ref object o, object v)
        {
            ((Excel.PetUpConsume)o).uplvl = (System.Int32)v;
        }
        static object get_petcfgid_3(ref object o)
        {
            return ((Excel.PetUpConsume)o).petcfgid;
        }
        static void set_petcfgid_3(ref object o, object v)
        {
            ((Excel.PetUpConsume)o).petcfgid = (System.Int32)v;
        }
        static object get_uptype_4(ref object o)
        {
            return ((Excel.PetUpConsume)o).uptype;
        }
        static void set_uptype_4(ref object o, object v)
        {
            ((Excel.PetUpConsume)o).uptype = (System.Int32)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new Excel.PetUpConsume();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
