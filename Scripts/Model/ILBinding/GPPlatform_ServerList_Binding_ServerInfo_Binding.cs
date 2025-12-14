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
    unsafe class GPPlatform_ServerList_Binding_ServerInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.ServerList.ServerInfo);

            field = type.GetField("recommend", flag);
            app.RegisterCLRFieldGetter(field, get_recommend_0);
            app.RegisterCLRFieldSetter(field, set_recommend_0);
            field = type.GetField("serverState", flag);
            app.RegisterCLRFieldGetter(field, get_serverState_1);
            app.RegisterCLRFieldSetter(field, set_serverState_1);
            field = type.GetField("sort", flag);
            app.RegisterCLRFieldGetter(field, get_sort_2);
            app.RegisterCLRFieldSetter(field, set_sort_2);
            field = type.GetField("serverIndex", flag);
            app.RegisterCLRFieldGetter(field, get_serverIndex_3);
            app.RegisterCLRFieldSetter(field, set_serverIndex_3);
            field = type.GetField("serverName", flag);
            app.RegisterCLRFieldGetter(field, get_serverName_4);
            app.RegisterCLRFieldSetter(field, set_serverName_4);
            field = type.GetField("retDes", flag);
            app.RegisterCLRFieldGetter(field, get_retDes_5);
            app.RegisterCLRFieldSetter(field, set_retDes_5);
            field = type.GetField("serverIpPort", flag);
            app.RegisterCLRFieldGetter(field, get_serverIpPort_6);
            app.RegisterCLRFieldSetter(field, set_serverIpPort_6);


        }



        static object get_recommend_0(ref object o)
        {
            return ((GPPlatform.ServerList.ServerInfo)o).recommend;
        }
        static void set_recommend_0(ref object o, object v)
        {
            ((GPPlatform.ServerList.ServerInfo)o).recommend = (System.String)v;
        }
        static object get_serverState_1(ref object o)
        {
            return ((GPPlatform.ServerList.ServerInfo)o).serverState;
        }
        static void set_serverState_1(ref object o, object v)
        {
            ((GPPlatform.ServerList.ServerInfo)o).serverState = (System.Int32)v;
        }
        static object get_sort_2(ref object o)
        {
            return ((GPPlatform.ServerList.ServerInfo)o).sort;
        }
        static void set_sort_2(ref object o, object v)
        {
            ((GPPlatform.ServerList.ServerInfo)o).sort = (System.Int32)v;
        }
        static object get_serverIndex_3(ref object o)
        {
            return ((GPPlatform.ServerList.ServerInfo)o).serverIndex;
        }
        static void set_serverIndex_3(ref object o, object v)
        {
            ((GPPlatform.ServerList.ServerInfo)o).serverIndex = (System.String)v;
        }
        static object get_serverName_4(ref object o)
        {
            return ((GPPlatform.ServerList.ServerInfo)o).serverName;
        }
        static void set_serverName_4(ref object o, object v)
        {
            ((GPPlatform.ServerList.ServerInfo)o).serverName = (System.String)v;
        }
        static object get_retDes_5(ref object o)
        {
            return ((GPPlatform.ServerList.ServerInfo)o).retDes;
        }
        static void set_retDes_5(ref object o, object v)
        {
            ((GPPlatform.ServerList.ServerInfo)o).retDes = (System.String)v;
        }
        static object get_serverIpPort_6(ref object o)
        {
            return ((GPPlatform.ServerList.ServerInfo)o).serverIpPort;
        }
        static void set_serverIpPort_6(ref object o, object v)
        {
            ((GPPlatform.ServerList.ServerInfo)o).serverIpPort = (System.String)v;
        }


    }
}
