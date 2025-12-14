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
    unsafe class Excel_PetSkillLevelConfig_Binding
    {
        public static void Register(ILRuntime.Runtime.Enviorment.AppDomain app)
        {
            BindingFlags flag = BindingFlags.Public | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
            FieldInfo field;
            Type[] args;
            Type type = typeof(Excel.PetSkillLevelConfig);

            field = type.GetField("unlocklvl", flag);
            app.RegisterCLRFieldGetter(field, get_unlocklvl_0);
            app.RegisterCLRFieldSetter(field, set_unlocklvl_0);
            field = type.GetField("unlockevolution", flag);
            app.RegisterCLRFieldGetter(field, get_unlockevolution_1);
            app.RegisterCLRFieldSetter(field, set_unlockevolution_1);
            field = type.GetField("cd", flag);
            app.RegisterCLRFieldGetter(field, get_cd_2);
            app.RegisterCLRFieldSetter(field, set_cd_2);
            field = type.GetField("skillid", flag);
            app.RegisterCLRFieldGetter(field, get_skillid_3);
            app.RegisterCLRFieldSetter(field, set_skillid_3);
            field = type.GetField("level", flag);
            app.RegisterCLRFieldGetter(field, get_level_4);
            app.RegisterCLRFieldSetter(field, set_level_4);
            field = type.GetField("nextdesc", flag);
            app.RegisterCLRFieldGetter(field, get_nextdesc_5);
            app.RegisterCLRFieldSetter(field, set_nextdesc_5);
            field = type.GetField("nextdescparam", flag);
            app.RegisterCLRFieldGetter(field, get_nextdescparam_6);
            app.RegisterCLRFieldSetter(field, set_nextdescparam_6);
            field = type.GetField("desc", flag);
            app.RegisterCLRFieldGetter(field, get_desc_7);
            app.RegisterCLRFieldSetter(field, set_desc_7);
            field = type.GetField("descparam", flag);
            app.RegisterCLRFieldGetter(field, get_descparam_8);
            app.RegisterCLRFieldSetter(field, set_descparam_8);


        }



        static object get_unlocklvl_0(ref object o)
        {
            return ((Excel.PetSkillLevelConfig)o).unlocklvl;
        }
        static void set_unlocklvl_0(ref object o, object v)
        {
            ((Excel.PetSkillLevelConfig)o).unlocklvl = (System.Int32)v;
        }
        static object get_unlockevolution_1(ref object o)
        {
            return ((Excel.PetSkillLevelConfig)o).unlockevolution;
        }
        static void set_unlockevolution_1(ref object o, object v)
        {
            ((Excel.PetSkillLevelConfig)o).unlockevolution = (System.Int32)v;
        }
        static object get_cd_2(ref object o)
        {
            return ((Excel.PetSkillLevelConfig)o).cd;
        }
        static void set_cd_2(ref object o, object v)
        {
            ((Excel.PetSkillLevelConfig)o).cd = (System.Int32)v;
        }
        static object get_skillid_3(ref object o)
        {
            return ((Excel.PetSkillLevelConfig)o).skillid;
        }
        static void set_skillid_3(ref object o, object v)
        {
            ((Excel.PetSkillLevelConfig)o).skillid = (System.Int32)v;
        }
        static object get_level_4(ref object o)
        {
            return ((Excel.PetSkillLevelConfig)o).level;
        }
        static void set_level_4(ref object o, object v)
        {
            ((Excel.PetSkillLevelConfig)o).level = (System.Int32)v;
        }
        static object get_nextdesc_5(ref object o)
        {
            return ((Excel.PetSkillLevelConfig)o).nextdesc;
        }
        static void set_nextdesc_5(ref object o, object v)
        {
            ((Excel.PetSkillLevelConfig)o).nextdesc = (System.Int32)v;
        }
        static object get_nextdescparam_6(ref object o)
        {
            return ((Excel.PetSkillLevelConfig)o).nextdescparam;
        }
        static void set_nextdescparam_6(ref object o, object v)
        {
            ((Excel.PetSkillLevelConfig)o).nextdescparam = (System.Collections.Generic.List<System.Single>)v;
        }
        static object get_desc_7(ref object o)
        {
            return ((Excel.PetSkillLevelConfig)o).desc;
        }
        static void set_desc_7(ref object o, object v)
        {
            ((Excel.PetSkillLevelConfig)o).desc = (System.Int32)v;
        }
        static object get_descparam_8(ref object o)
        {
            return ((Excel.PetSkillLevelConfig)o).descparam;
        }
        static void set_descparam_8(ref object o, object v)
        {
            ((Excel.PetSkillLevelConfig)o).descparam = (System.Collections.Generic.List<System.Single>)v;
        }


    }
}
