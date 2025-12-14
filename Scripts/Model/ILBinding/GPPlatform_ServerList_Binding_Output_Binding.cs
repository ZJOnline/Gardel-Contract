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
    unsafe class GPPlatform_ServerList_Binding_Output_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.ServerList.Output);

            field = type.GetField("userId", flag);
            app.RegisterCLRFieldGetter(field, get_userId_0);
            app.RegisterCLRFieldSetter(field, set_userId_0);
            field = type.GetField("userToken", flag);
            app.RegisterCLRFieldGetter(field, get_userToken_1);
            app.RegisterCLRFieldSetter(field, set_userToken_1);
            field = type.GetField("serverlist", flag);
            app.RegisterCLRFieldGetter(field, get_serverlist_2);
            app.RegisterCLRFieldSetter(field, set_serverlist_2);
            field = type.GetField("newUser", flag);
            app.RegisterCLRFieldGetter(field, get_newUser_3);
            app.RegisterCLRFieldSetter(field, set_newUser_3);


        }



        static object get_userId_0(ref object o)
        {
            return ((GPPlatform.ServerList.Output)o).userId;
        }
        static void set_userId_0(ref object o, object v)
        {
            ((GPPlatform.ServerList.Output)o).userId = (System.String)v;
        }
        static object get_userToken_1(ref object o)
        {
            return ((GPPlatform.ServerList.Output)o).userToken;
        }
        static void set_userToken_1(ref object o, object v)
        {
            ((GPPlatform.ServerList.Output)o).userToken = (System.String)v;
        }
        static object get_serverlist_2(ref object o)
        {
            return ((GPPlatform.ServerList.Output)o).serverlist;
        }
        static void set_serverlist_2(ref object o, object v)
        {
            ((GPPlatform.ServerList.Output)o).serverlist = (GPPlatform.ServerList.ServerInfo[])v;
        }
        static object get_newUser_3(ref object o)
        {
            return ((GPPlatform.ServerList.Output)o).newUser;
        }
        static void set_newUser_3(ref object o, object v)
        {
            ((GPPlatform.ServerList.Output)o).newUser = (System.Int32)v;
        }


    }
}
