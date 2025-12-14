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
    unsafe class GameClass_MistForestIniter_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(GameClass.MistForestIniter);
            args = new Type[]{typeof(GameClass.MistUnit)};
            method = type.GetMethod("RemoveUnitViewer", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, RemoveUnitViewer_0);
            args = new Type[]{typeof(GameClass.MistUnit), typeof(UnityEngine.GameObject)};
            method = type.GetMethod("AddUnitViewer", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, AddUnitViewer_1);
            args = new Type[]{typeof(ETModel.Proto.BattleCMD_ExplodeReward)};
            method = type.GetMethod("OnExplodeRewards", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, OnExplodeRewards_2);
            args = new Type[]{typeof(UnityEngine.GameObject), typeof(UnityEngine.Vector2Int), typeof(System.String), typeof(System.Collections.Generic.List<UnityEngine.Vector2Int>)};
            method = type.GetMethod("SetMap", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, SetMap_3);
            args = new Type[]{typeof(GameClass.CellObject), typeof(UnityEngine.GameObject)};
            method = type.GetMethod("AddCellViewer", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, AddCellViewer_4);

            field = type.GetField("CameraOffset", flag);
            app.RegisterCLRFieldGetter(field, get_CameraOffset_0);
            app.RegisterCLRFieldSetter(field, set_CameraOffset_0);
            field = type.GetField("Camera", flag);
            app.RegisterCLRFieldGetter(field, get_Camera_1);
            app.RegisterCLRFieldSetter(field, set_Camera_1);
            field = type.GetField("VirtualCamera", flag);
            app.RegisterCLRFieldGetter(field, get_VirtualCamera_2);
            app.RegisterCLRFieldSetter(field, set_VirtualCamera_2);
            field = type.GetField("UnitViewDic", flag);
            app.RegisterCLRFieldGetter(field, get_UnitViewDic_3);
            app.RegisterCLRFieldSetter(field, set_UnitViewDic_3);


        }


        static StackObject* RemoveUnitViewer_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            GameClass.MistUnit @removingUnit = (GameClass.MistUnit)typeof(GameClass.MistUnit).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistForestIniter instance_of_this_method = (GameClass.MistForestIniter)typeof(GameClass.MistForestIniter).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.RemoveUnitViewer(@removingUnit);

            return __ret;
        }

        static StackObject* AddUnitViewer_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.GameObject @unitPrefab = (UnityEngine.GameObject)typeof(UnityEngine.GameObject).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistUnit @unit = (GameClass.MistUnit)typeof(GameClass.MistUnit).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            GameClass.MistForestIniter instance_of_this_method = (GameClass.MistForestIniter)typeof(GameClass.MistForestIniter).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.AddUnitViewer(@unit, @unitPrefab);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* OnExplodeRewards_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            ETModel.Proto.BattleCMD_ExplodeReward @cmd = (ETModel.Proto.BattleCMD_ExplodeReward)typeof(ETModel.Proto.BattleCMD_ExplodeReward).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.MistForestIniter instance_of_this_method = (GameClass.MistForestIniter)typeof(GameClass.MistForestIniter).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.OnExplodeRewards(@cmd);

            return __ret;
        }

        static StackObject* SetMap_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 5);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Collections.Generic.List<UnityEngine.Vector2Int> @safeRegion = (System.Collections.Generic.List<UnityEngine.Vector2Int>)typeof(System.Collections.Generic.List<UnityEngine.Vector2Int>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.String @mapPrefabName = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            UnityEngine.Vector2Int @mapSize = (UnityEngine.Vector2Int)typeof(UnityEngine.Vector2Int).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            UnityEngine.GameObject @mapTemplatePrefab = (UnityEngine.GameObject)typeof(UnityEngine.GameObject).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 5);
            GameClass.MistForestIniter instance_of_this_method = (GameClass.MistForestIniter)typeof(GameClass.MistForestIniter).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.SetMap(@mapTemplatePrefab, @mapSize, @mapPrefabName, @safeRegion);

            return __ret;
        }

        static StackObject* AddCellViewer_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.GameObject @cellPrefab = (UnityEngine.GameObject)typeof(UnityEngine.GameObject).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            GameClass.CellObject @cellObj = (GameClass.CellObject)typeof(GameClass.CellObject).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            GameClass.MistForestIniter instance_of_this_method = (GameClass.MistForestIniter)typeof(GameClass.MistForestIniter).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.AddCellViewer(@cellObj, @cellPrefab);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }


        static object get_CameraOffset_0(ref object o)
        {
            return ((GameClass.MistForestIniter)o).CameraOffset;
        }
        static void set_CameraOffset_0(ref object o, object v)
        {
            ((GameClass.MistForestIniter)o).CameraOffset = (global::CinemachineCameraOffset)v;
        }
        static object get_Camera_1(ref object o)
        {
            return ((GameClass.MistForestIniter)o).Camera;
        }
        static void set_Camera_1(ref object o, object v)
        {
            ((GameClass.MistForestIniter)o).Camera = (UnityEngine.Camera)v;
        }
        static object get_VirtualCamera_2(ref object o)
        {
            return ((GameClass.MistForestIniter)o).VirtualCamera;
        }
        static void set_VirtualCamera_2(ref object o, object v)
        {
            ((GameClass.MistForestIniter)o).VirtualCamera = (Cinemachine.CinemachineVirtualCamera)v;
        }
        static object get_UnitViewDic_3(ref object o)
        {
            return ((GameClass.MistForestIniter)o).UnitViewDic;
        }
        static void set_UnitViewDic_3(ref object o, object v)
        {
            ((GameClass.MistForestIniter)o).UnitViewDic = (System.Collections.Generic.Dictionary<GameClass.MistUnit, GameClass.UnitViewer>)v;
        }


    }
}
