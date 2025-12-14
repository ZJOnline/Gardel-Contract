using FightLogic_Model.Scripts.Core.Math.FixedPoint;
using System;
using System.Collections.Generic;

namespace FightLogic_Model.Scripts.Core.Math.Random
{
    public class PRandom
    {
        public static int count = 0;

        ulong randSeed = 1;
        public PRandom(uint seed)
        {
            randSeed = seed;
        }

        public uint Next()
        {
            randSeed = randSeed * 1103515245 + 12345;
            return (uint)(randSeed / 65536);
        }

        // range:[0 ~(max-1)]
        public uint Next(uint max)
        {
            return Next() % max;
        }

        // range:[min~(max-1)]
        public uint Range(uint min, uint max)
        {
            if (min > max)
                throw new ArgumentOutOfRangeException("minValue", string.Format("'{0}' cannot be greater than {1}.", min, max));
            if (min == max)
                return min;
            uint num = max - min;
            return Next(num) + min;
        }

        public int Next(int max)
        {
            return (int)(Next() % max);
        }

        public int Range(int min, int max)
        {
            count++;

            if (min > max)
                throw new ArgumentOutOfRangeException("minValue", string.Format("'{0}' cannot be greater than {1}.", min, max));
            if (min == max)
                return min;

            int num = max - min;

            return Next(num) + min;
        }

        public Fix64 Range(Fix64 min, Fix64 max)
        {
            if (min > max)
                throw new ArgumentOutOfRangeException("minValue", string.Format("'{0}' cannot be greater than {1}.", min, max));
            if (min == max)
                return min;
            uint num = (uint)(max.RawValue - min.RawValue);
            return Fix64.FromRaw(Next(num) + min.RawValue);
        }

        /// <summary>
        /// 是否命中几率
        /// </summary>
        /// <param name="rate"></param>
        /// <returns></returns>
        public bool IsInRate(Fix64 rate)
        {
            if (rate >= Fix64.Hundred)
            {
                return true;
            }
            else if (rate <= Fix64.Zero)
            {
                return false;
            }
            else
            {
                Fix64 randomNum = Range(Fix64.Zero, Fix64.Hundred);
                return randomNum <= rate;
            }
        }

        /// <summary>
        /// 通过权重随机
        /// </summary>
        /// <returns></returns>
        public int WeightRandom(List<int> weightList)
        {
            Fix64 total = Fix64.Zero;
            for (int i = 0, count = weightList.Count; i < count; i++)
            {
                total += weightList[i];
            }
            Fix64 randomValue = Range(Fix64.Zero, total);
            int index = 0;
            Fix64 sum = Fix64.Zero;
            for (int i = 0, count = weightList.Count; i < count; i++)
            {
                sum += weightList[i];
                index = i;
                if (sum >= randomValue)
                {
                    break;
                }
            }
            return index;
        }
    }

}
