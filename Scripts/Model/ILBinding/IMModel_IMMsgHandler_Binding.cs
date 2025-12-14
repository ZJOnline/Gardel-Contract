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
    unsafe class IMModel_IMMsgHandler_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(IMModel.IMMsgHandler);

            field = type.GetField("ConnectCallBack", flag);
            app.RegisterCLRFieldGetter(field, get_ConnectCallBack_0);
            app.RegisterCLRFieldSetter(field, set_ConnectCallBack_0);
            field = type.GetField("LoginResponse", flag);
            app.RegisterCLRFieldGetter(field, get_LoginResponse_1);
            app.RegisterCLRFieldSetter(field, set_LoginResponse_1);
            field = type.GetField("JoinChannelResponse", flag);
            app.RegisterCLRFieldGetter(field, get_JoinChannelResponse_2);
            app.RegisterCLRFieldSetter(field, set_JoinChannelResponse_2);
            field = type.GetField("ExitChannelResponse", flag);
            app.RegisterCLRFieldGetter(field, get_ExitChannelResponse_3);
            app.RegisterCLRFieldSetter(field, set_ExitChannelResponse_3);
            field = type.GetField("SendMsgResponse", flag);
            app.RegisterCLRFieldGetter(field, get_SendMsgResponse_4);
            app.RegisterCLRFieldSetter(field, set_SendMsgResponse_4);
            field = type.GetField("GetMsgListResponse", flag);
            app.RegisterCLRFieldGetter(field, get_GetMsgListResponse_5);
            app.RegisterCLRFieldSetter(field, set_GetMsgListResponse_5);
            field = type.GetField("MarkReadResponse", flag);
            app.RegisterCLRFieldGetter(field, get_MarkReadResponse_6);
            app.RegisterCLRFieldSetter(field, set_MarkReadResponse_6);
            field = type.GetField("Disconnection", flag);
            app.RegisterCLRFieldGetter(field, get_Disconnection_7);
            app.RegisterCLRFieldSetter(field, set_Disconnection_7);
            field = type.GetField("PushMsgNotice", flag);
            app.RegisterCLRFieldGetter(field, get_PushMsgNotice_8);
            app.RegisterCLRFieldSetter(field, set_PushMsgNotice_8);


        }



        static object get_ConnectCallBack_0(ref object o)
        {
            return IMModel.IMMsgHandler.ConnectCallBack;
        }
        static void set_ConnectCallBack_0(ref object o, object v)
        {
            IMModel.IMMsgHandler.ConnectCallBack = (System.Action<System.Net.Sockets.SocketError>)v;
        }
        static object get_LoginResponse_1(ref object o)
        {
            return IMModel.IMMsgHandler.LoginResponse;
        }
        static void set_LoginResponse_1(ref object o, object v)
        {
            IMModel.IMMsgHandler.LoginResponse = (System.Action<IMModel.CodeEnum, System.String, System.Collections.Generic.Dictionary<System.String, System.Int64>>)v;
        }
        static object get_JoinChannelResponse_2(ref object o)
        {
            return IMModel.IMMsgHandler.JoinChannelResponse;
        }
        static void set_JoinChannelResponse_2(ref object o, object v)
        {
            IMModel.IMMsgHandler.JoinChannelResponse = (System.Action<IMModel.CodeEnum, System.String, System.Collections.Generic.List<IMModel.ChannelInfo>>)v;
        }
        static object get_ExitChannelResponse_3(ref object o)
        {
            return IMModel.IMMsgHandler.ExitChannelResponse;
        }
        static void set_ExitChannelResponse_3(ref object o, object v)
        {
            IMModel.IMMsgHandler.ExitChannelResponse = (System.Action<IMModel.CodeEnum, System.String, System.Collections.Generic.List<IMModel.ChannelInfo>>)v;
        }
        static object get_SendMsgResponse_4(ref object o)
        {
            return IMModel.IMMsgHandler.SendMsgResponse;
        }
        static void set_SendMsgResponse_4(ref object o, object v)
        {
            IMModel.IMMsgHandler.SendMsgResponse = (System.Action<IMModel.CodeEnum, System.String>)v;
        }
        static object get_GetMsgListResponse_5(ref object o)
        {
            return IMModel.IMMsgHandler.GetMsgListResponse;
        }
        static void set_GetMsgListResponse_5(ref object o, object v)
        {
            IMModel.IMMsgHandler.GetMsgListResponse = (System.Action<IMModel.CodeEnum, System.String, System.Collections.Generic.List<IMModel.ChatContent>>)v;
        }
        static object get_MarkReadResponse_6(ref object o)
        {
            return IMModel.IMMsgHandler.MarkReadResponse;
        }
        static void set_MarkReadResponse_6(ref object o, object v)
        {
            IMModel.IMMsgHandler.MarkReadResponse = (System.Action<IMModel.CodeEnum, System.String>)v;
        }
        static object get_Disconnection_7(ref object o)
        {
            return IMModel.IMMsgHandler.Disconnection;
        }
        static void set_Disconnection_7(ref object o, object v)
        {
            IMModel.IMMsgHandler.Disconnection = (System.Action)v;
        }
        static object get_PushMsgNotice_8(ref object o)
        {
            return IMModel.IMMsgHandler.PushMsgNotice;
        }
        static void set_PushMsgNotice_8(ref object o, object v)
        {
            IMModel.IMMsgHandler.PushMsgNotice = (System.Action<IMModel.ChatContent>)v;
        }


    }
}
