using System.Collections.Generic;
using System.Text;
using ETHotfix.Proto;
using ETModel;
using Excel;
using FightLogic_Hotfix.Scripts.Core.Config;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix.GameManager
{
    public static class TrainingUtil
    {
        public static string GetPropertyName(this TrainingBuffData buffData)
        {
            var propConf = LogicConfigManager.Instance.Property_id[buffData.PropId];
            if (propConf == null) return ((PetProperty)buffData.PropId).ToString();
            else return GameDocument.Instance.StrLib[propConf.name];
        }

        /// <summary>
        /// buff属性描述 (例如：攻击+30%)
        /// </summary>
        /// <param name="buffData"></param>
        /// <returns>例如：攻击+30%</returns>
        public static string GetPropertyText(this TrainingBuffData buffData)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(buffData.GetPropertyName());
            sb.Append(buffData.Value > 0 ? "+" + buffData.Value : "" + buffData.Value);
            if (buffData.IsPer) sb.Append("%");
            return sb.ToString();
        }
        
        public static string GetAllPropertyText(this TrainingBuffPetType buffPetType)
        {
            string propDesc = string.Empty;
            for (int i = 0; i < buffPetType.BuffDataProps.Count; i++)
            {
                var buffData = buffPetType.BuffDataProps[i];
                propDesc += buffData.GetPropertyText();
                if (i + 1 == buffPetType.BuffDataProps.Count) propDesc += " ";
            }

            return propDesc;
        }
        
        /// <summary>
        /// 通过buffid获取具体加成
        /// </summary>
        /// <param name="buffId">buffid</param>
        /// <returns>返回类似:攻击+30% 防御+30000</returns>
        public static string GetAttBuff(int buffId)
        {
            var buffCfg = LogicConfigManager.Instance.BuffConfig_id[buffId];
            if (buffCfg == null)
            {
                return string.Empty;
            }

            List<TrainingBuffData> buffs = new List<TrainingBuffData>();
            foreach (var rawData in buffCfg.addcmd)
            {
                buffs.Add(new TrainingBuffData(buffCfg.id, rawData));
            }

            string attDesc = string.Empty;
            for (int i = 0; i < buffs.Count; i++)
            {
                var bd = buffs[i];
                attDesc += bd.GetPropertyText();
                if (i + 1 == buffs.Count) attDesc += " ";
            }

            return attDesc;
        }
        
        public static int GetHighBit(int v)
        {
            return v >> 16;
        }

        public static int GetLowBit(int v)
        {
            return v & 0xff;
        }

        public static int GetHighLow(int high, int low)
        {
            return high << 16 | low;
        }

        public static int GetMapAndPointId(this TrainingPoint point)
        {
            return GetHighLow(point.mapid, point.pointid);
        }

        public static string GetWishName(this TrainingLuck luck)
        {
            switch (luck.grade)
            {
                case 1:
                    return GameDocument.Instance.StrLib[luck.name].SetColorByForamt(ColorStringUtil.TRAINING_BLUE);
                case 2:
                    return GameDocument.Instance.StrLib[luck.name].SetColorByForamt(ColorStringUtil.TRAINING_PURPLE);
                case 3:
                case 4:
                    return GameDocument.Instance.StrLib[luck.name].SetColorByForamt(ColorStringUtil.TRAINING_YELLOW);
            }

            return $"quality={luck.grade} not support";
        }
        
        public static string GetBgRes(this TrainingLuck luck)
        {
            switch (luck.grade)
            {
                case 1:
                    return UISpriteLoader.TrainingView._zhufuka_lan2;
                case 2:
                    return UISpriteLoader.TrainingView._zhufuka_zi2;
                case 3:
                case 4:
                    return UISpriteLoader.TrainingView._zhufuka_jin2;
            }

            Debug.LogError($"GetBgRes quality={luck.grade} not support");
            return "quality not support";
        }
        
        public static string GetCardRes(this TrainingLuck luck)
        {
            switch (luck.grade)
            {
                case 1:
                    return UISpriteLoader.TrainingView._zhufuka_lan;
                case 2:
                    return UISpriteLoader.TrainingView._zhufuka_zi;
                case 3:
                case 4:
                    return UISpriteLoader.TrainingView._zhufuka_jin;
            }

            Debug.LogError($"GetCardRes quality={luck.grade} not support");
            return "quality not support";
        }

        public static string GetCardRes_TextBg(this TrainingLuck luck)
        {
            switch (luck.grade)
            {
                case 1:
                    return UISpriteLoader.TrainingView._zhufuka_bg_xinxi_lan;
                case 2:
                    return UISpriteLoader.TrainingView._zhufuka_bg_xinxi_zi;
                case 3:
                case 4:
                    return UISpriteLoader.TrainingView._zhufuka_bg_xinxi;
            }

            Debug.LogError($"GetCardRes quality={luck.grade} not support");
            return UISpriteLoader.TrainingView._zhufuka_bg_xinxi;
        }

        public static string GetCardTextColor(this TrainingLuck luck)
        {
            switch (luck.grade)
            {
                case 1:
                    return "#C2E3FF";
                case 2:
                    return "#FFCEF8";
                case 3:
                case 4:
                    return "#FFE9A1";
            }

            Debug.LogError($"GetCardRes quality={luck.grade} not support");
            return "#FFE9A1";
        }

        public static string GetSelectResVfx(this TrainingLuck luck)
        {
            switch (luck.grade)
            {
                case 1:
                    return UIEffectloader.ui_zhufuka_xuanzhong_003;
                case 2:
                    return UIEffectloader.ui_zhufuka_xuanzhong_002;
                case 3:
                case 4:
                    return UIEffectloader.ui_zhufuka_xuanzhong_001;
            }

            Debug.LogError($"GetSelectResVfx quality={luck.grade} not support");
            return "quality not support";
        }
        
        public static List<int> GetWishCardQualityCountByIds(IList<int> ids)
        {
            var wishQualityCount = new List<int>();
            for (int i = 0; i < ids.Count; i++)
            {
                int cardId = ids[i];
                var cfg = LogicConfigManager.Instance.TrainingLuck_id[cardId];
                if (cfg.grade > wishQualityCount.Count) continue;
            
                wishQualityCount[cfg.grade - 1] += 1;
            }

            return wishQualityCount;
        }

        public static string GetWishQualityName(int quality)
        {
            var rarity = LogicConfigManager.Instance.RarityConfig_key[quality];
            if (rarity == null)
            {
                Debug.LogError("RarityConfig表未配置训练营品质名字");
                return string.Empty;
            }
            return GameDocument.Instance.StrLib[rarity.trainpackname];
        }
        public static void SetCardPackQuality(this Text text, int quality)
        {
            var name = GetWishQualityName(quality);
            
            text.color = string.IsNullOrEmpty(name) ? Color.red : quality.GetQualityColor();
            text.text = name;
        }

        public static int GetResidueCount(this TrainShopItem item)
        {
            int count = item.Have - item.Buy;
            return count < 0 ? 0 : count;
        }
        
        public static int GetResidueCount(this TrainingShopData data)
        {
            int count = data.ShopItem.Have - data.ShopItem.Buy;
            return count < 0 ? 0 : count;
        }
        
        public static bool IsMonster(this TrainingPointType pointType)
        {
            return pointType == TrainingPointType.AdvanceMonster ||
                   pointType == TrainingPointType.BossMonster ||
                   pointType == TrainingPointType.NormalMonster ||
                   pointType == TrainingPointType.BloodBoss;
        }
        
        public static bool IsBoss(this TrainingPointType pointType)
        {
            return pointType == TrainingPointType.BossMonster ||
                   pointType == TrainingPointType.BloodBoss;
        }

        public static string NormalMonsterTypeRes(int petType)
        {
            switch (petType)
            {
                case 1: return UISpriteLoader.TrainingHeadFrame._xunlianyin_touxiangkuang_ziran;
                case 2: return UISpriteLoader.TrainingHeadFrame._xunlianyin_touxiangkuang_manhuang;
                case 3: return UISpriteLoader.TrainingHeadFrame._xunlianyin_touxiangkuang_shengyuan;
                case 4: return UISpriteLoader.TrainingHeadFrame._xunlianyin_touxiangkuang_diyu;
            }
            return string.Empty;            
        }
        
        public static string AdvanceMonsterTypeRes(int petType)
        {
            switch (petType)
            {
                case 1: return UISpriteLoader.TrainingHeadFrame._xunlianyin_touxiangkuang_ziran2;
                case 2: return UISpriteLoader.TrainingHeadFrame._xunlianyin_touxiangkuang_manhuang2;
                case 3: return UISpriteLoader.TrainingHeadFrame._xunlianyin_touxiangkuang_shengyuan2;
                case 4: return UISpriteLoader.TrainingHeadFrame._xunlianyin_touxiangkuang_diyu2;
            }
            return string.Empty;            
        }

        public static string RateCharRes(string rchar)
        {
            switch (rchar.ToUpper())
            {
                case "C": return UISpriteLoader.TrainingView._xly_jifen_C;
                case "B": return UISpriteLoader.TrainingView._xly_jifen_B;
                case "A": return UISpriteLoader.TrainingView._xly_jifen_A;
                case "S": return UISpriteLoader.TrainingView._xly_jifen_S;
            }

            return string.Empty;
        }
        
        public static int GetQuality(this TrainingLuckPoolLittle poolLittle)
        {
            if (poolLittle.grade == 3 || poolLittle.grade == 4)
            {
                return 3;
            }

            return poolLittle.grade;
        }        
        public static int GetQuality(this TrainingLuck luck)
        {
            if (luck.grade == 3 || luck.grade == 4)
            {
                return 3;
            }

            return luck.grade;
        }
    }
}