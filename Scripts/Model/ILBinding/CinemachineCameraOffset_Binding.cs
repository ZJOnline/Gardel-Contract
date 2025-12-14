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
    unsafe class CinemachineCameraOffset_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::CinemachineCameraOffset);

            field = type.GetField("m_Offset", flag);
            app.RegisterCLRFieldGetter(field, get_m_Offset_0);
            app.RegisterCLRFieldSetter(field, set_m_Offset_0);


        }



        static object get_m_Offset_0(ref object o)
        {
            return ((global::CinemachineCameraOffset)o).m_Offset;
        }
        static void set_m_Offset_0(ref object o, object v)
        {
            ((global::CinemachineCameraOffset)o).m_Offset = (UnityEngine.Vector3)v;
        }


    }
}
