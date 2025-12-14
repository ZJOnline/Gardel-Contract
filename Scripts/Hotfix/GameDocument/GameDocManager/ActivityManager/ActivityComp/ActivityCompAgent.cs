using ETHotfix.Proto;
using ETModel;
using Excel;
using ExcelModelBase;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
namespace ETHotfix.GameManager
{
    public abstract class ActivityComp
    {
        public long ActivityId { get; set; }
    }
    /// <summary>
    /// 活动组件管理类
    /// </summary>
    public class ActivityCompAgent
    {
        private Dictionary<Type, ActivityComp> dic = new Dictionary<Type, ActivityComp>();
        public Comp AddComp<Comp>() where Comp : ActivityComp
        {
            Type type = typeof(Comp);
            Comp comp = null;
            if (dic.ContainsKey(type))
            {
                Debug.LogError($"已经加入了{type}类型的组件");
                return (Comp)dic[type];
            }
            else
            {
                comp = Activator.CreateInstance<Comp>();
                dic.Add(type, comp);
            }
            return comp;
        }
        public Comp GetComp<Comp>() where Comp : ActivityComp
        {
            Type type = typeof(Comp);
            if (dic.ContainsKey(type))
            {
                return (Comp)dic[type];
            }
            else
            {
                Debug.LogError($"未找到{type}类型的组件");
            }
            return null;
        }
        public ActivityComp AddComp(Type type)
        {
            ActivityComp comp = null;
            if (dic.ContainsKey(type))
            {
                Debug.LogError($"已经加入了{type}类型的组件");
                return dic[type];
            }
            else
            {
                comp = (ActivityComp)Activator.CreateInstance(type);
                dic.Add(type, comp);
            }
            return comp;
        }
        public ActivityComp GetComp(Type type)
        {
            if (dic.ContainsKey(type))
            {
                return dic[type];
            }
            else
            {
                Debug.LogError($"未找到{type}类型的组件");
            }
            return null;
        }
        public ActivityCompAgent(params Type[] types)
        {
            foreach (var item in types)
            {
                AddComp(item);
            }
        }
    }
    public interface IActivityCompAgent
    {
        ActivityCompAgent CompAgent { get; }
    }
}