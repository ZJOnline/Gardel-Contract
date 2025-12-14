using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class TimeList<Data>
    {
        Dictionary<Data, float> timeDict = new Dictionary<Data, float>();
        private float m_time;

        public TimeList(float time)
        {
            this.m_time = time;
        }

        public void Clear()
        {
            timeDict.Clear();
        }

        /// <summary>
        /// 重置内部Item的计时到初始状态
        /// </summary>
        /// <param name="data"></param>
        public void ContinueTime(Data data)
        {
            timeDict[data] = Time.time + m_time;
        }

        /// <summary>
        /// 指示对象的时间是否已经结束
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public bool IsDead(Data data)
        {
            if (timeDict.TryGetValue(data, out float life))
            {
                if (life <= Time.time)
                {
                    timeDict.Remove(data);
                    return true;
                }
                else
                {
                    return false;
                }
            }

            return true;
        }
    }
}
