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
    unsafe class GPPlatform_TouristsRegister_Binding_Output_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.TouristsRegister.Output);

            field = type.GetField("passportId", flag);
            app.RegisterCLRFieldGetter(field, get_passportId_0);
            app.RegisterCLRFieldSetter(field, set_passportId_0);
            field = type.GetField("password", flag);
            app.RegisterCLRFieldGetter(field, get_password_1);
            app.RegisterCLRFieldSetter(field, set_password_1);
            field = type.GetField("newUser", flag);
            app.RegisterCLRFieldGetter(field, get_newUser_2);
            app.RegisterCLRFieldSetter(field, set_newUser_2);
            field = type.GetField("userId", flag);
            app.RegisterCLRFieldGetter(field, get_userId_3);
            app.RegisterCLRFieldSetter(field, set_userId_3);


        }



        static object get_passportId_0(ref object o)
        {
            return ((GPPlatform.TouristsRegister.Output)o).passportId;
        }
        static void set_passportId_0(ref object o, object v)
        {
            ((GPPlatform.TouristsRegister.Output)o).passportId = (System.String)v;
        }
        static object get_password_1(ref object o)
        {
            return ((GPPlatform.TouristsRegister.Output)o).password;
        }
        static void set_password_1(ref object o, object v)
        {
            ((GPPlatform.TouristsRegister.Output)o).password = (System.String)v;
        }
        static object get_newUser_2(ref object o)
        {
            return ((GPPlatform.TouristsRegister.Output)o).newUser;
        }
        static void set_newUser_2(ref object o, object v)
        {
            ((GPPlatform.TouristsRegister.Output)o).newUser = (System.Int32)v;
        }
        static object get_userId_3(ref object o)
        {
            return ((GPPlatform.TouristsRegister.Output)o).userId;
        }
        static void set_userId_3(ref object o, object v)
        {
            ((GPPlatform.TouristsRegister.Output)o).userId = (System.String)v;
        }


    }
}
