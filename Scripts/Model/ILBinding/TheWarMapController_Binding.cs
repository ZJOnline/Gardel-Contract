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
    unsafe class TheWarMapController_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            MethodBase method;
            FieldInfo field;
            Type[] args;
            Type type = typeof(global::TheWarMapController);
            args = new Type[]{};
            method = type.GetMethod("get_Instance", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_Instance_0);
            args = new Type[]{};
            method = type.GetMethod("get_CellSelectEffect", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_CellSelectEffect_1);
            args = new Type[]{typeof(UnityEngine.Vector3Int)};
            method = type.GetMethod("GetCellWorldPosition", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetCellWorldPosition_2);
            args = new Type[]{typeof(UnityEngine.Vector2), typeof(System.Boolean)};
            method = type.GetMethod("MoveCameraToPosition", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, MoveCameraToPosition_3);
            args = new Type[]{};
            method = type.GetMethod("GetAllCellInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetAllCellInfo_4);
            args = new Type[]{typeof(System.String), typeof(ETModel.ResourcesComponent), typeof(System.Collections.Generic.List<System.String>), typeof(System.Single)};
            method = type.GetMethod("LoadMapAsyn", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, LoadMapAsyn_5);
            args = new Type[]{typeof(UnityEngine.Vector2Int)};
            method = type.GetMethod("CameraJumpToTile", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CameraJumpToTile_6);
            args = new Type[]{};
            method = type.GetMethod("get_MapName", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_MapName_7);
            args = new Type[]{};
            method = type.GetMethod("get_CurrentMiniMap", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_CurrentMiniMap_8);
            args = new Type[]{typeof(UnityEngine.Vector3)};
            method = type.GetMethod("GetClickedTilePos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetClickedTilePos_9);
            args = new Type[]{};
            method = type.GetMethod("DragCamera", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, DragCamera_10);
            args = new Type[]{};
            method = type.GetMethod("RecordLastCameraPos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, RecordLastCameraPos_11);
            args = new Type[]{};
            method = type.GetMethod("GetShowPos", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetShowPos_12);
            args = new Type[]{typeof(UnityEngine.Vector2Int)};
            method = type.GetMethod("GetCellInfo", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetCellInfo_13);
            args = new Type[]{typeof(System.String)};
            method = type.GetMethod("CreateTileObject", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, CreateTileObject_14);
            args = new Type[]{typeof(System.Int32)};
            method = type.GetMethod("GetTilemapByIndex", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, GetTilemapByIndex_15);
            args = new Type[]{};
            method = type.GetMethod("get_OccTileViewTemplate", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, get_OccTileViewTemplate_16);
            args = new Type[]{typeof(global::WarTile)};
            method = type.GetMethod("ReleaseTileObject", flag, null, args, null);
            app.RegisterCLRMethodRedirection(method, ReleaseTileObject_17);

            field = type.GetField("VCConfiner", flag);
            app.RegisterCLRFieldGetter(field, get_VCConfiner_0);
            app.RegisterCLRFieldSetter(field, set_VCConfiner_0);
            field = type.GetField("miniMapDrawConfigList", flag);
            app.RegisterCLRFieldGetter(field, get_miniMapDrawConfigList_1);
            app.RegisterCLRFieldSetter(field, set_miniMapDrawConfigList_1);
            field = type.GetField("GameCamera", flag);
            app.RegisterCLRFieldGetter(field, get_GameCamera_2);
            app.RegisterCLRFieldSetter(field, set_GameCamera_2);


        }


        static StackObject* get_Instance_0(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* __ret = ILIntepreter.Minus(__esp, 0);


            var result_of_this_method = global::TheWarMapController.Instance;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_CellSelectEffect_1(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.CellSelectEffect;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetCellWorldPosition_2(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Vector3Int @cellPos = (UnityEngine.Vector3Int)typeof(UnityEngine.Vector3Int).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetCellWorldPosition(@cellPos);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* MoveCameraToPosition_3(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 3);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Boolean @updateScreenCell = ptr_of_this_method->Value == 1;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            UnityEngine.Vector2 @targetPosition = (UnityEngine.Vector2)typeof(UnityEngine.Vector2).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.MoveCameraToPosition(@targetPosition, @updateScreenCell);

            return __ret;
        }

        static StackObject* GetAllCellInfo_4(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetAllCellInfo();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* LoadMapAsyn_5(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 5);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Single @selectZ = *(float*)&ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            System.Collections.Generic.List<System.String> @mapEffects = (System.Collections.Generic.List<System.String>)typeof(System.Collections.Generic.List<System.String>).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 3);
            ETModel.ResourcesComponent @rc = (ETModel.ResourcesComponent)typeof(ETModel.ResourcesComponent).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 4);
            System.String @mapDataName = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 5);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.LoadMapAsyn(@mapDataName, @rc, @mapEffects, @selectZ);

            object obj_result_of_this_method = result_of_this_method;
            if(obj_result_of_this_method is CrossBindingAdaptorType)
            {    
                return ILIntepreter.PushObject(__ret, __mStack, ((CrossBindingAdaptorType)obj_result_of_this_method).ILInstance);
            }
            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CameraJumpToTile_6(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Vector2Int @tilePos = (UnityEngine.Vector2Int)typeof(UnityEngine.Vector2Int).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.CameraJumpToTile(@tilePos);

            return __ret;
        }

        static StackObject* get_MapName_7(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.MapName;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_CurrentMiniMap_8(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.CurrentMiniMap;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetClickedTilePos_9(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Vector3 @worldPos = (UnityEngine.Vector3)typeof(UnityEngine.Vector3).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetClickedTilePos(@worldPos);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* DragCamera_10(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.DragCamera();

            return __ret;
        }

        static StackObject* RecordLastCameraPos_11(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.RecordLastCameraPos();

            return __ret;
        }

        static StackObject* GetShowPos_12(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetShowPos();

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetCellInfo_13(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            UnityEngine.Vector2Int @pos = (UnityEngine.Vector2Int)typeof(UnityEngine.Vector2Int).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetCellInfo(@pos);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* CreateTileObject_14(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.String @tileName = (System.String)typeof(System.String).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.CreateTileObject(@tileName);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* GetTilemapByIndex_15(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            System.Int32 @index = ptr_of_this_method->Value;

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.GetTilemapByIndex(@index);

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* get_OccTileViewTemplate_16(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 1);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            var result_of_this_method = instance_of_this_method.OccTileViewTemplate;

            return ILIntepreter.PushObject(__ret, __mStack, result_of_this_method);
        }

        static StackObject* ReleaseTileObject_17(ILIntepreter __intp, StackObject* __esp, IList<object> __mStack, CLRMethod __method, bool isNewObj)
        {
            ILRuntime.Runtime.Enviorment.AppDomain __domain = __intp.AppDomain;
            StackObject* ptr_of_this_method;
            StackObject* __ret = ILIntepreter.Minus(__esp, 2);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 1);
            global::WarTile @tile = (global::WarTile)typeof(global::WarTile).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            ptr_of_this_method = ILIntepreter.Minus(__esp, 2);
            global::TheWarMapController instance_of_this_method = (global::TheWarMapController)typeof(global::TheWarMapController).CheckCLRTypes(StackObject.ToObject(ptr_of_this_method, __domain, __mStack));
            __intp.Free(ptr_of_this_method);

            instance_of_this_method.ReleaseTileObject(@tile);

            return __ret;
        }


        static object get_VCConfiner_0(ref object o)
        {
            return ((global::TheWarMapController)o).VCConfiner;
        }
        static void set_VCConfiner_0(ref object o, object v)
        {
            ((global::TheWarMapController)o).VCConfiner = (Cinemachine.CinemachineConfiner)v;
        }
        static object get_miniMapDrawConfigList_1(ref object o)
        {
            return ((global::TheWarMapController)o).miniMapDrawConfigList;
        }
        static void set_miniMapDrawConfigList_1(ref object o, object v)
        {
            ((global::TheWarMapController)o).miniMapDrawConfigList = (System.Collections.Generic.List<ETHotfix.MinimapDrawConfig>)v;
        }
        static object get_GameCamera_2(ref object o)
        {
            return ((global::TheWarMapController)o).GameCamera;
        }
        static void set_GameCamera_2(ref object o, object v)
        {
            ((global::TheWarMapController)o).GameCamera = (UnityEngine.Camera)v;
        }


    }
}
