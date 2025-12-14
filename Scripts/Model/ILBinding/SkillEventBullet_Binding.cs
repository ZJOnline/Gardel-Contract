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
    unsafe class SkillEventBullet_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::SkillEventBullet);

            field = type.GetField("bulletInfo", flag);
            app.RegisterCLRFieldGetter(field, get_bulletInfo_0);
            app.RegisterCLRFieldSetter(field, set_bulletInfo_0);


        }



        static object get_bulletInfo_0(ref object o)
        {
            return ((global::SkillEventBullet)o).bulletInfo;
        }
        static void set_bulletInfo_0(ref object o, object v)
        {
            ((global::SkillEventBullet)o).bulletInfo = (global::BulletInfo)v;
        }


    }
}
