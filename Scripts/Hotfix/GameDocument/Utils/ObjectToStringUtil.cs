using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using Google.Protobuf.Collections;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix.PetUtils
{
    //TODO:！！！注意当Rune类或者Pet类有发生变化时，此处需要做相应的修改
    public static class ObjectToStringUtil
    {
        static Dictionary<string, object> tempCopyDic = new Dictionary<string, object>() { {Pet, null}, {Rune, null}, { Gem, null }, { Artifact, null }, { ArtifactAddition, null},{ AvatarId, null },{ AvatarBorderId, null},
                { PlayerName, null },{ Rank, null },{ PlayerId, null} ,{ TitleId, null} };
        #region 分割符
        /// <summary>
        /// 对象分割
        /// </summary>
        public const char ObjSplit = '#';
        /// <summary>
        /// 字段分割
        /// </summary>
        public const char FiledSplit = '|';
        /// <summary>
        /// 字段名分割
        /// </summary>
        public const char FiledNameSplitHead = ':';
        /// <summary>
        /// 最里层数组分割
        /// </summary>
        public const char InArrarySplit = '~';
        /// <summary>
        /// 最外层数组分割
        /// </summary>
        public const char OutArrarySplit = ']';
        #endregion
        #region Keys
        public const string Pet = "pet";
        public const string Rune = "rune";
        public const string Gem = "gem";
        public const string Artifact = "artifact";
        public const string ArtifactAddition = "artifactAddition";
        public const string AvatarId = "avatarId";
        public const string AvatarBorderId = "avatarBorderId";
        public const string PlayerName = "playerName";
        public const string Rank = "rank";
        public const string PlayerId = "playerId";
        public const string TitleId = "titleId";

        public const string Ability = "Ability";
        public const string PetBookId = "PetBookId";
        public const string PetLvl = "PetLvl";
        public const string Perties = "Perties";
        public const string PetRarity = "PetRarity";
        public const string GemId = "GemId";
        public const string PetUpLvl = "PetUpLvl";
        public const string PetTeamStatus = "PetTeamStatus";
        public const string InsId = "InsId";
        public const string RuneBookId = "RuneBookId";
        public const string RuneLvl = "RuneLvl";
        public const string BaseP = "BaseP";
        public const string POne = "POne";
        public const string SuitNumber = "SuitNumber";
        public const string ArtifactId = "ArtifactId";
        public const string EnhanceLv = "EnhanceLv";
        public const string StarLv = "StarLv";
        public const string PropertyType = "PropertyType";
        public const string PropertyValue = "PropertyValue";
        /// <summary>
        /// 符文祝福
        /// </summary>
        public const string BlessTotalLvl = "BlessTotalLvl";
        public const string BlessLvls = "BlessLvls";
        /// <summary>
        /// 觉醒等级
        /// </summary>
        public const string EvolveLv = "EvolveLv";


        #endregion
        #region Format
        public const string FiledFormat = "{0}:{1}|";
        public const string FiledEndFormat = "{0}:{1}";
        public const string FiledArraryHeadFormat = "{0}:";
        public const string FiledArraryBodyFormat = "{0}^{1}~";
        public const string OneFiledArraryBodyFormat = "{0}~";
        public const string PropertyArrayForamt = "{0}^{1}^{2}~";
        public const string ObjectArrayFormat = "{0}#";
        #endregion




        private static StringBuilder stringBuilder = new StringBuilder();
        #region  复制分享链接

        #region 数据转字符串
        public static string ToPetString(this PetInfo petInfo)
        {
            var pet = petInfo.petProto;
            stringBuilder.Clear();
            stringBuilder.AppendFormat(FiledFormat, Ability, petInfo.Ability);
            //stringBuilder.AppendFormat(FiledFromat, "InsId", pet.Id);//实例id
            //stringBuilder.AppendFormat(FiledFromat, "PetAliveStatus", pet.PetAliveStatus);
            stringBuilder.AppendFormat(FiledFormat, PetBookId, pet.PetBookId);
            //stringBuilder.AppendFormat(FiledFromat, "PetLockStatus", pet.PetLockStatus);
            stringBuilder.AppendFormat(FiledFormat, PetLvl, pet.PetLvl);
            //stringBuilder.AppendFormat(FiledFromat, "PetMineStatus", pet.PetMineStatus);
            //stringBuilder.AppendFormat(FiledFromat, "PetMissionStatus", pet.PetMissionStatus);
            stringBuilder.AppendFormat(FiledArraryHeadFormat, Perties);
            foreach (var it in petInfo.SumProperty)
            {
                stringBuilder.AppendFormat(FiledArraryBodyFormat, it.Key, it.Value);
            }
            stringBuilder.Append(FiledSplit);
            stringBuilder.AppendFormat(FiledFormat, PetRarity, pet.PetRarity);
            //stringBuilder.AppendFormat(FiledFromat, "PetTeamStatus", pet.PetTeamStatus);
            //stringBuilder.AppendFormat(FiledFromat, "VoidStoneId", pet.VoidStoneId);
            stringBuilder.AppendFormat(FiledFormat, GemId, pet.GemId);
            stringBuilder.AppendFormat(FiledFormat, EvolveLv, pet.EvolveLv);
            stringBuilder.AppendFormat(FiledEndFormat, PetUpLvl, pet.PetUpLvl);
            return stringBuilder.ToString();
        }
        public static Pet ToPet(this string str)
        {
            Pet pet = new Pet();
            string[] strs = str.Split(FiledSplit);
            foreach (string it in strs)
            {
                string content = it.Split(FiledNameSplitHead)[1];
                if (it.Contains(Ability))
                {
                    pet.Ability = long.Parse(content);
                }
                else if (it.Contains(PetBookId))
                {
                    pet.PetBookId = int.Parse(content);
                }
                else if (it.Contains(PetLvl))
                {
                    pet.PetLvl = int.Parse(content);
                }
                else if (it.Contains(Perties))
                {
                    pet.PetProperty = new PetProperties() { Property = new RepeatedField<PetPropertyEntity>() };
                    SetPropertyEntity(content, pet.PetProperty.Property);
                }
                else if (it.Contains(PetRarity))
                {
                    pet.PetRarity = int.Parse(content);
                }
                else if (it.Contains(PetTeamStatus))
                {
                    pet.PetTeamStatus = int.Parse(content);
                }
                else if (it.Contains(PetUpLvl))
                {
                    pet.PetUpLvl = int.Parse(content);
                }
                //else if (it.Contains("VoidStoneId"))
                //{
                //    pet.VoidStoneId = int.Parse(content);
                //}
                else if (it.Contains(EvolveLv))
                {
                    pet.EvolveLv = int.Parse(content);
                }
            }
            return pet;
        }
        public static string ToRunesString(this List<Rune> runes)
        {
            stringBuilder.Clear();
            foreach (var it in runes)
            {
                it.ToRuneStringBuilder(stringBuilder);
                stringBuilder.Append(OutArrarySplit);
            }
            return stringBuilder.ToString();
        }
        /// <summary>
        ///  目前9个字段 示例： InsId:6010|RuneBookId:6010|RuneLvl:20|BaseP:1^1950000^0~3^1220000^0~|POne:5^1745^0~7^883^0~2^4276^0~6^2538^0~|RuneBlessTotalLvl:4|5~6~|
        /// </summary>
        /// <param name="rune"></param>
        /// <param name="builder"></param>
        public static void ToRuneStringBuilder(this Rune rune, StringBuilder builder)
        {
            builder.AppendFormat(FiledFormat, InsId, rune.RuneBookId);
            builder.AppendFormat(FiledFormat, RuneBookId, rune.RuneBookId);
            builder.AppendFormat(FiledFormat, RuneLvl, rune.RuneLvl);
            builder.AppendFormat(FiledArraryHeadFormat, BaseP);
            if (rune.RuneBaseProperty != null)
                foreach (var property in rune.RuneBaseProperty.Property)
                {
                    builder.AppendFormat(PropertyArrayForamt, property.PropertyType, property.PropertyValue, property.UpTimes);
                }
            builder.Append(FiledSplit);

            builder.AppendFormat(FiledArraryHeadFormat, POne);
            if (rune.RuneExProperty != null)
                foreach (var property in rune.RuneExProperty.Property)
                {
                    builder.AppendFormat(PropertyArrayForamt, property.PropertyType, property.PropertyValue, property.UpTimes);
                }
            builder.Append(FiledSplit);
            if (rune.BlessRating != null)
            {
                builder.AppendFormat(FiledFormat, BlessTotalLvl, rune.BlessRating.TotalLv);      //BlessRating.TotalLvif (rune.RuneExProperty != null)
                if (rune.BlessRating.ItemLv != null)
                {
                    builder.AppendFormat(FiledArraryHeadFormat, BlessLvls);
                    foreach (var property in rune.BlessRating.ItemLv)
                    {
                        builder.AppendFormat(OneFiledArraryBodyFormat, property);
                    }
                }
                //由于rune.consumes没有再界面展示，暂时不需要序列化该字段
                builder.Append(FiledSplit);
            }
        }
        /// <summary>
        /// 包含了套装信息
        /// </summary>
        /// <param name="rune"></param>
        /// <param name="runes"></param>
        /// <returns></returns>
        public static string ToRuneString(this Rune rune, List<Rune> runes = null)
        {
            stringBuilder.Clear();
            rune.ToRuneStringBuilder(stringBuilder);
            int suitNumber = 0;
            if (runes != null)
                foreach (Rune it in runes)
                {
                    if (GameDocument.Instance.RuneManager.PetRuneBaseFindId(it.RuneBookId).runesuit == GameDocument.Instance.RuneManager.PetRuneBaseFindId(rune.RuneBookId).runesuit && it.Id != rune.Id)
                    {
                        suitNumber++;
                    }
                }
            stringBuilder.AppendFormat(FiledFormat, SuitNumber, suitNumber);
            return stringBuilder.ToString();
        }
        public static void ToSimpleArtifactStringBuilder(this SimpleArtifact simpleArtifact, StringBuilder builder)
        {
            builder.AppendFormat(FiledFormat, ArtifactId, simpleArtifact.ArtifactId);
            builder.AppendFormat(FiledFormat, EnhanceLv, simpleArtifact.EnhanceLv);
            builder.AppendFormat(FiledFormat, StarLv, simpleArtifact.StarLv);
        }
        public static string ToSimpleArtifactListString(this List<SimpleArtifact> simpleArtifacts)
        {
            stringBuilder.Clear();
            foreach (var it in simpleArtifacts)
            {
                it.ToSimpleArtifactStringBuilder(stringBuilder);
                stringBuilder.Append(OutArrarySplit);
            }
            return stringBuilder.ToString();
        }
        public static void ToArtifactAdditionStringBuilder(this ETModel.ArtifactProperty simpleArtifact, StringBuilder builder)
        {
            builder.AppendFormat(FiledFormat, "PropertyType", simpleArtifact.PropertyType);
            builder.AppendFormat(FiledFormat, "PropertyValue", simpleArtifact.PropertyValue);
        }
        public static string ToArtifactAdditionListString(this List<ETModel.ArtifactProperty> artifactAddition)
        {
            stringBuilder.Clear();
            foreach (var it in artifactAddition)
            {
                it.ToArtifactAdditionStringBuilder(stringBuilder);
                stringBuilder.Append(OutArrarySplit);
            }
            return stringBuilder.ToString();
        }
        public static string ToTitleListString(this List<int> titleIds)
        {
            stringBuilder.Clear();
            foreach (var it in titleIds)
            {
                stringBuilder.Append(it.ToString() + InArrarySplit);
            }
            return stringBuilder.ToString();
        }
        #endregion

        #region 字符转对象
        public static List<Rune> ToRunes(this string str)
        {
            if (string.IsNullOrEmpty(str))
                return new List<Rune>();
            string[] temp = str.Split(']');
            List<Rune> runes = new List<Rune>();
            foreach (var item in temp)
            {
                if (string.IsNullOrEmpty(item))
                    continue;
                runes.Add(item.ToRune());
            }
            return runes;
        }
        public static Rune ToRune(this string str, string key = "", Action<string> getValue = null)
        {
            Rune rune = new Rune();
            rune.RuneBaseProperty = new RuneProperties() { Property = new RepeatedField<RunePropertieyEntity>() };
            rune.RuneExProperty = new RuneProperties() { Property = new RepeatedField<RunePropertieyEntity>() };
            string[] strs = str.Split(FiledSplit);
            foreach (string it in strs)
            {
                if (string.IsNullOrEmpty(it))
                    continue;
                string content = it.Split(FiledNameSplitHead)[1];
                if (it.Contains(InsId))
                {
                    rune.Id = content;
                }
                else if (it.Contains(RuneBookId))
                {
                    rune.RuneBookId = int.Parse(content);
                }
                else if (it.Contains(RuneLvl))
                {
                    rune.RuneLvl = int.Parse(content);
                }
                else if (it.Contains(BaseP))
                {
                    SetRunePropertyEntity(content, rune.RuneBaseProperty.Property);
                }
                else if (it.Contains(POne))
                {
                    SetRunePropertyEntity(content, rune.RuneExProperty.Property);
                }
                else if (it.Contains(BlessTotalLvl))
                {
                    if (rune.BlessRating == null)
                    {
                        rune.BlessRating = new BlessRating();
                    }
                    rune.BlessRating.TotalLv = int.Parse(content);
                }
                else if (it.Contains(BlessLvls))
                {
                    if (rune.BlessRating == null)
                    {
                        rune.BlessRating = new BlessRating();
                    }
                    rune.BlessRating.ItemLv = new RepeatedField<int>();
                    temp1 = content.Split(InArrarySplit);
                    foreach (var item in temp1)
                    {
                        if (int.TryParse(item, out int number))
                        {
                            rune.BlessRating.ItemLv.Add(number);
                        }
                    }
                }
                if ((!string.IsNullOrEmpty(key)) && (it.Contains(key)))
                {
                    getValue?.Invoke(content);
                }

            }
            return rune;
        }
        public static Rune ToRuneWithSuit(this string str, System.Action<int> suitNumber)
        {
            string[] strs = str.Split(FiledSplit);
            Rune rune = str.ToRune("SuitNumber", (it) => suitNumber?.Invoke(int.Parse(it)));
            return rune;
        }
        static string[] temp1;
        static string[] temp2;
        public static RepeatedField<PetPropertyEntity> SetPropertyEntity(string content, RepeatedField<PetPropertyEntity> list)
        {
            temp1 = content.Split(InArrarySplit);
            for (int i = 0; i < temp1.Length; i++)
            {
                if (string.IsNullOrEmpty(temp1[i]))
                    continue;
                temp2 = temp1[i].Split('^');
                PetPropertyEntity entity = new PetPropertyEntity();
                entity.PropertyType = int.Parse(temp2[0]);
                entity.PropertyValue = int.Parse(temp2[1]);
                list.Add(entity);
            }
            return list;
        }
        public static RepeatedField<RunePropertieyEntity> SetRunePropertyEntity(string content, RepeatedField<RunePropertieyEntity> list)
        {
            temp1 = content.Split(InArrarySplit);
            for (int i = 0; i < temp1.Length; i++)
            {
                if (string.IsNullOrEmpty(temp1[i]))
                    continue;
                temp2 = temp1[i].Split('^');
                RunePropertieyEntity entity = new RunePropertieyEntity();
                entity.PropertyType = int.Parse(temp2[0]);
                entity.PropertyValue = int.Parse(temp2[1]);
                entity.UpTimes = int.Parse(temp2[2]);
                list.Add(entity);
            }
            return list;
        }
        public static SimpleArtifact ToSimpleArtifact(this string str)
        {
            SimpleArtifact simpleArtifact = new SimpleArtifact();

            string[] strs = str.Split(FiledSplit);
            foreach (string it in strs)
            {
                if (string.IsNullOrEmpty(it))
                    continue;
                string content = it.Split(FiledNameSplitHead)[1];
                if (it.Contains("ArtifactId"))
                {
                    simpleArtifact.ArtifactId = int.Parse(content);
                }
                else if (it.Contains(EnhanceLv))
                {
                    simpleArtifact.EnhanceLv = int.Parse(content);
                }
                else if (it.Contains(StarLv))
                {
                    simpleArtifact.StarLv = int.Parse(content);
                }
            }
            return simpleArtifact;
        }
        public static Vector2Int ToArtifactProperty(this string str)
        {
            Vector2Int simpleArtifact = new Vector2Int();

            string[] strs = str.Split(FiledSplit);
            foreach (string it in strs)
            {
                if (string.IsNullOrEmpty(it))
                    continue;
                string content = it.Split(FiledNameSplitHead)[1];
                if (it.Contains("PropertyType"))
                {
                    simpleArtifact.x = int.Parse(content);
                }
                else if (it.Contains("PropertyValue"))
                {
                    simpleArtifact.y = int.Parse(content);
                }
            }
            return simpleArtifact;
        }
        public static List<SimpleArtifact> ToSimpleArtifactList(this string str)
        {
            List<SimpleArtifact> list = new List<SimpleArtifact>();
            if (string.IsNullOrEmpty(str))
                return list;
            string[] temp = str.Split(']');
            foreach (var item in temp)
            {
                if (string.IsNullOrEmpty(item))
                    continue;
                list.Add(item.ToSimpleArtifact());
            }
            return list;
        }

        public static List<Vector2Int> ToArtifactPropertyList(this string str)
        {
            List<Vector2Int> list = new List<Vector2Int>();
            if (string.IsNullOrEmpty(str))
                return list;
            string[] temp = str.Split(']');
            foreach (var item in temp)
            {
                if (string.IsNullOrEmpty(item))
                    continue;
                list.Add(item.ToArtifactProperty());
            }
            return list;
        }
        public static List<int> ToTitleIntList(this string str)
        {
            List<int> list = new List<int>();
            if (string.IsNullOrEmpty(str))
                return list;
            string[] temp = str.Split(InArrarySplit);
            foreach (var item in temp)
            {
                if (string.IsNullOrEmpty(item))
                    continue;
                list.Add(int.Parse(item));
            }
            return list;
        }

        #endregion

        /// <summary>
        /// '#'分割类型(宠物 符文 技能)  
        /// </summary>
        /// <param name="pairs"></param>
        /// <returns></returns>
        public static string ConnectionStr(Dictionary<string, string> pairs)
        {
            stringBuilder.Clear();
            foreach (KeyValuePair<string, string> it in pairs)
            {
                stringBuilder.AppendFormat(ObjectArrayFormat, it.Value);
            }
            return stringBuilder.ToString();
        }
        public static Dictionary<string, object> AnalysisPetStr(string str)
        {
            string[] array = str.Split(ObjSplit);
            tempCopyDic[Pet] = array[0].ToPet();
            tempCopyDic[Rune] = array[1].ToRunes();
            tempCopyDic[Gem] = int.Parse(array[2]);
            tempCopyDic[Artifact] = array[3].ToSimpleArtifactList();
            tempCopyDic[ArtifactAddition] = array[4].ToArtifactPropertyList();
            tempCopyDic[AvatarId] = int.Parse(array[5]);
            tempCopyDic[AvatarBorderId] = int.Parse(array[6]);
            tempCopyDic[PlayerName] = array[7];
            tempCopyDic[Rank] = int.Parse(array[8]);
            tempCopyDic[PlayerId] = array[9];
            tempCopyDic[TitleId] = array[10].ToTitleIntList();

            return tempCopyDic;
        }
        #endregion
    }
}