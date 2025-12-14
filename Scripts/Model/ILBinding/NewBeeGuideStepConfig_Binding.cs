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
    unsafe class NewBeeGuideStepConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::NewBeeGuideStepConfig);

            field = type.GetField("GuideStepJsonStr", flag);
            app.RegisterCLRFieldGetter(field, get_GuideStepJsonStr_0);
            app.RegisterCLRFieldSetter(field, set_GuideStepJsonStr_0);


        }



        static object get_GuideStepJsonStr_0(ref object o)
        {
            return ((global::NewBeeGuideStepConfig)o).GuideStepJsonStr;
        }
        static void set_GuideStepJsonStr_0(ref object o, object v)
        {
            ((global::NewBeeGuideStepConfig)o).GuideStepJsonStr = (System.String)v;
        }


    }
}
