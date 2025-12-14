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
    unsafe class GPPlatform_HyzChannel_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.HyzChannel);

            field = type.GetField("ShowHyzLoginTip", flag);
            app.RegisterCLRFieldGetter(field, get_ShowHyzLoginTip_0);
            app.RegisterCLRFieldSetter(field, set_ShowHyzLoginTip_0);
            field = type.GetField("StartHyzLogin", flag);
            app.RegisterCLRFieldGetter(field, get_StartHyzLogin_1);
            app.RegisterCLRFieldSetter(field, set_StartHyzLogin_1);
            field = type.GetField("StartHyzGuestLogin", flag);
            app.RegisterCLRFieldGetter(field, get_StartHyzGuestLogin_2);
            app.RegisterCLRFieldSetter(field, set_StartHyzGuestLogin_2);


        }



        static object get_ShowHyzLoginTip_0(ref object o)
        {
            return ((GPPlatform.HyzChannel)o).ShowHyzLoginTip;
        }
        static void set_ShowHyzLoginTip_0(ref object o, object v)
        {
            ((GPPlatform.HyzChannel)o).ShowHyzLoginTip = (System.Action<GPPlatform.Login.Output>)v;
        }
        static object get_StartHyzLogin_1(ref object o)
        {
            return ((GPPlatform.HyzChannel)o).StartHyzLogin;
        }
        static void set_StartHyzLogin_1(ref object o, object v)
        {
            ((GPPlatform.HyzChannel)o).StartHyzLogin = (System.Func<System.Threading.Tasks.Task<GPPlatform.HyzLoginUserInput>>)v;
        }
        static object get_StartHyzGuestLogin_2(ref object o)
        {
            return ((GPPlatform.HyzChannel)o).StartHyzGuestLogin;
        }
        static void set_StartHyzGuestLogin_2(ref object o, object v)
        {
            ((GPPlatform.HyzChannel)o).StartHyzGuestLogin = (System.Func<System.Threading.Tasks.Task<GPPlatform.HyzLoginUserInput>>)v;
        }


    }
}
