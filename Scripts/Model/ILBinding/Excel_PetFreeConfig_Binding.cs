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
    unsafe class Excel_PetFreeConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetFreeConfig);

            field = type.GetField("rewardbylvl", flag);
            app.RegisterCLRFieldGetter(field, get_rewardbylvl_0);
            app.RegisterCLRFieldSetter(field, set_rewardbylvl_0);
            field = type.GetField("petcorereward", flag);
            app.RegisterCLRFieldGetter(field, get_petcorereward_1);
            app.RegisterCLRFieldSetter(field, set_petcorereward_1);
            field = type.GetField("reorderbylvl", flag);
            app.RegisterCLRFieldGetter(field, get_reorderbylvl_2);
            app.RegisterCLRFieldSetter(field, set_reorderbylvl_2);
            field = type.GetField("petcorereorder", flag);
            app.RegisterCLRFieldGetter(field, get_petcorereorder_3);
            app.RegisterCLRFieldSetter(field, set_petcorereorder_3);
            field = type.GetField("freetype", flag);
            app.RegisterCLRFieldGetter(field, get_freetype_4);
            app.RegisterCLRFieldSetter(field, set_freetype_4);
            field = type.GetField("lvl", flag);
            app.RegisterCLRFieldGetter(field, get_lvl_5);
            app.RegisterCLRFieldSetter(field, set_lvl_5);

            args = new Type[]{};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }



        static object get_rewardbylvl_0(ref object o)
        {
            return ((Excel.PetFreeConfig)o).rewardbylvl;
        }
        static void set_rewardbylvl_0(ref object o, object v)
        {
            ((Excel.PetFreeConfig)o).rewardbylvl = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_petcorereward_1(ref object o)
        {
            return ((Excel.PetFreeConfig)o).petcorereward;
        }
        static void set_petcorereward_1(ref object o, object v)
        {
            ((Excel.PetFreeConfig)o).petcorereward = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_reorderbylvl_2(ref object o)
        {
            return ((Excel.PetFreeConfig)o).reorderbylvl;
        }
        static void set_reorderbylvl_2(ref object o, object v)
        {
            ((Excel.PetFreeConfig)o).reorderbylvl = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_petcorereorder_3(ref object o)
        {
            return ((Excel.PetFreeConfig)o).petcorereorder;
        }
        static void set_petcorereorder_3(ref object o, object v)
        {
            ((Excel.PetFreeConfig)o).petcorereorder = (System.Collections.Generic.List<System.Collections.Generic.List<System.Int32>>)v;
        }
        static object get_freetype_4(ref object o)
        {
            return ((Excel.PetFreeConfig)o).freetype;
        }
        static void set_freetype_4(ref object o, object v)
        {
            ((Excel.PetFreeConfig)o).freetype = (System.Int32)v;
        }
        static object get_lvl_5(ref object o)
        {
            return ((Excel.PetFreeConfig)o).lvl;
        }
        static void set_lvl_5(ref object o, object v)
        {
            ((Excel.PetFreeConfig)o).lvl = (System.Int32)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);

            var result_of_this_method = new Excel.PetFreeConfig();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
