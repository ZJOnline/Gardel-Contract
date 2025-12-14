using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using Random = UnityEngine.Random;

namespace ETHotfix
{
    public static class MathUtils
    {
        static List<int> randomNumberList;
        /// <summary>
        /// 通过权重随机
        /// </summary>
        /// <param name="weightList"></param>
        /// <returns></returns>
        public static int RandomByWeight(List<List<int>> weightList)
        {
            if (randomNumberList == null)
            {
                randomNumberList = new List<int>();
            }
            else
            {
                randomNumberList.Clear();
            }
            int num = 0;
            foreach (var item in weightList)
            {
                int min = num;
                num += item[1];
                randomNumberList.Add(num);
            }
            int random = Random.Range(0, num);
            int index = 0;
            for (int i = 0; i < randomNumberList.Count; i++)
            {
                var item = randomNumberList[i];
                if (random < item)
                {
                    index = i;
                    break;
                }
            }
            return weightList[index][0];
        }
    }
}
