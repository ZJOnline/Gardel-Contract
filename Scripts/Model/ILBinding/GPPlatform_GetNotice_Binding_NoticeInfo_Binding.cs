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
    unsafe class GPPlatform_GetNotice_Binding_NoticeInfo_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GPPlatform.GetNotice.NoticeInfo);

            field = type.GetField("noticeCont", flag);
            app.RegisterCLRFieldGetter(field, get_noticeCont_0);
            app.RegisterCLRFieldSetter(field, set_noticeCont_0);
            field = type.GetField("noticeId", flag);
            app.RegisterCLRFieldGetter(field, get_noticeId_1);
            app.RegisterCLRFieldSetter(field, set_noticeId_1);
            field = type.GetField("noticeTitle", flag);
            app.RegisterCLRFieldGetter(field, get_noticeTitle_2);
            app.RegisterCLRFieldSetter(field, set_noticeTitle_2);


        }



        static object get_noticeCont_0(ref object o)
        {
            return ((GPPlatform.GetNotice.NoticeInfo)o).noticeCont;
        }
        static void set_noticeCont_0(ref object o, object v)
        {
            ((GPPlatform.GetNotice.NoticeInfo)o).noticeCont = (System.String)v;
        }
        static object get_noticeId_1(ref object o)
        {
            return ((GPPlatform.GetNotice.NoticeInfo)o).noticeId;
        }
        static void set_noticeId_1(ref object o, object v)
        {
            ((GPPlatform.GetNotice.NoticeInfo)o).noticeId = (System.Int32)v;
        }
        static object get_noticeTitle_2(ref object o)
        {
            return ((GPPlatform.GetNotice.NoticeInfo)o).noticeTitle;
        }
        static void set_noticeTitle_2(ref object o, object v)
        {
            ((GPPlatform.GetNotice.NoticeInfo)o).noticeTitle = (System.String)v;
        }


    }
}
