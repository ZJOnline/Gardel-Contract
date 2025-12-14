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
    unsafe class GameClass_RedNoticeTreeNode_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.RedNoticeTreeNode);
            args = new Type[]{};
            method = type.GetMethod("get_IsLeaf", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_IsLeaf_0);
            args = new Type[]{};
            method = type.GetMethod("get_InstanceNodeDict", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_InstanceNodeDict_1);
            args = new Type[]{};
            method = type.GetMethod("get_HasNotice", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_HasNotice_2);
            args = new Type[]{typeof(System.Boolean)};
            method = type.GetMethod("set_HasNotice", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, set_HasNotice_3);
            args = new Type[]{};
            method = type.GetMethod("Reset", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Reset_4);

            field = type.GetField("NodeType", flag);
            app.RegisterCLRFieldGetter(field, get_NodeType_0);
            app.RegisterCLRFieldSetter(field, set_NodeType_0);
            field = type.GetField("Name", flag);
            app.RegisterCLRFieldGetter(field, get_Name_1);
            app.RegisterCLRFieldSetter(field, set_Name_1);
            field = type.GetField("InstanceId", flag);
            app.RegisterCLRFieldGetter(field, get_InstanceId_2);
            app.RegisterCLRFieldSetter(field, set_InstanceId_2);
            field = type.GetField("ParentNode", flag);
            app.RegisterCLRFieldGetter(field, get_ParentNode_3);
            app.RegisterCLRFieldSetter(field, set_ParentNode_3);

            args = new Type[]{typeof(System.String)};
            method = type.GetConstructor(flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, Ctor_0);

        }


        static StackObject* get_IsLeaf_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.RedNoticeTreeNode instance_of_this_method = (GameClass.RedNoticeTreeNode)typeof(GameClass.RedNoticeTreeNode).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.IsLeaf;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* get_InstanceNodeDict_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.RedNoticeTreeNode instance_of_this_method = (GameClass.RedNoticeTreeNode)typeof(GameClass.RedNoticeTreeNode).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.InstanceNodeDict;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_HasNotice_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.RedNoticeTreeNode instance_of_this_method = (GameClass.RedNoticeTreeNode)typeof(GameClass.RedNoticeTreeNode).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.HasNotice;

            __ret->ObjectType = ObjectTypes.Integer;
            __ret->Value = result_of_this_method ? 1 : 0;
            return __ret + 1;
        }

        static StackObject* set_HasNotice_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @value = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.RedNoticeTreeNode instance_of_this_method = (GameClass.RedNoticeTreeNode)typeof(GameClass.RedNoticeTreeNode).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.HasNotice = value;

            return __ret;
        }

        static StackObject* Reset_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.RedNoticeTreeNode instance_of_this_method = (GameClass.RedNoticeTreeNode)typeof(GameClass.RedNoticeTreeNode).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.Reset();

            return __ret;
        }


        static object get_NodeType_0(ref object o)
        {
            return ((GameClass.RedNoticeTreeNode)o).NodeType;
        }
        static void set_NodeType_0(ref object o, object v)
        {
            ((GameClass.RedNoticeTreeNode)o).NodeType = (GameClass.RedNodeType)v;
        }
        static object get_Name_1(ref object o)
        {
            return ((GameClass.RedNoticeTreeNode)o).Name;
        }
        static void set_Name_1(ref object o, object v)
        {
            ((GameClass.RedNoticeTreeNode)o).Name = (System.String)v;
        }
        static object get_InstanceId_2(ref object o)
        {
            return ((GameClass.RedNoticeTreeNode)o).InstanceId;
        }
        static void set_InstanceId_2(ref object o, object v)
        {
            ((GameClass.RedNoticeTreeNode)o).InstanceId = (System.String)v;
        }
        static object get_ParentNode_3(ref object o)
        {
            return ((GameClass.RedNoticeTreeNode)o).ParentNode;
        }
        static void set_ParentNode_3(ref object o, object v)
        {
            ((GameClass.RedNoticeTreeNode)o).ParentNode = (GameClass.RedNoticeTreeNode)v;
        }

        static StackObject* Ctor_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);
            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @name = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);


            var result_of_this_method = new GameClass.RedNoticeTreeNode(@name);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


    }
}
