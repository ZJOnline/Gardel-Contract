using ETHotfix;
using ETHotfix.GameManager;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System.Linq;

namespace ETHotfix
{
    public class BossTowerItemView : UIControllerBase, ILoopListItem<BossTowerInfo>
    {
        [UIFieldInit("NoSelect")]
        public Image NoSelect;

        [UIFieldInit("Select")]
        public Image ItemSelect;

        [UIFieldInit("ItemBtn")]
        public Button Button;

        [UIFieldInit("Times")]
        public Text Times;

        [UIFieldInit("LockText")]
        public Text LockText;

        [UIFieldInit("Name")]
        public Text Name;

        [UIFieldInit("Level")]
        public Text Level;


        [UIFieldInit("LockGo")]
        public GameObject LockGo;

        [UIFieldInit("UnLockGo")]
        public GameObject UnLockGo;

        [UIFieldInit("CommPetItem")]
        public CommPetItem CommPetItem;
        [UIFieldInit("PowerContent")]
        public GameObject PowerContent;
        [UIFieldInit("PowerNum")]
        public Text PowerNum;
        [UIFieldInit("PassedImage")]
        public Image PassedImage;
        [UIFieldInit("PassedText")]
        public Text PassedText;

        public Action<BossTowerItemView> OnClickItem;

        public BossTowerInfo bossTowerInfo;

        static readonly string select = "#ffd9b0";
        static readonly string unselect = "#d98674";
        static readonly string unlock = "#646464";

        private int nameId;
        protected override void OnAwake()
        {
            Button.onClick.Add(() => OnClickItem?.Invoke(this));
            //Times.gameObject.SetActive(false);//取消显示每层的次数
        }
        public void SetData(BossTowerInfo obj)
        {
            var color = unselect;
            if (GameDocument.Instance.PlayerManager.PlayerLv < obj.UnLevel)
            {
                NoSelect.SetUIGray();
                LockGo.SetActive(true);
                UnLockGo.gameObject.SetActive(false);
                color = unlock;
            }
            else
            {
                NoSelect.Recovery();
                LockGo.SetActive(false);
                UnLockGo.gameObject.SetActive(true);
            }
            bossTowerInfo = obj;
            // SetTimeColor(color);//取消显示每层的次数
            LockText.text = string.Format(GameDocument.Instance.StrLib[3001], obj.UnLevel);
            var enemys = GameDocument.Instance.FightConfigManager.GetFightMakeEnemyForUI(obj.fightMakeId);
            if (enemys != null && enemys.Count > 0)
            {
                var boss = enemys.FirstOrDefault(s => s.isBoss == true);
                if (boss != null)
                {
                    nameId = boss.name;
                    Name.text = GameDocument.Instance.StrLib[nameId].SetColorByForamt(color);
                    var petCofnig = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(boss.petCfgId);
                    if (petCofnig != null)
                    {
                        CommPetItem.SetPetConfig(petCofnig, boss.petLevel, boss.petRarity, boss.petEvolutionLvl);
                    }
                }
            }
            Level.text = string.Format(GameDocument.Instance.StrLib[586], obj.id).SetColorByForamt(color);
            PowerNum.text = CalPowerNum(obj);
            PassedImage.enabled = obj.sink;
            PassedText.enabled=obj.sink;
        }


        //private void SetTimeColor(string color)
        //{
        //    var target = Mathf.Max(0, bossTowerInfo.passLimit - bossTowerInfo.passCount);
        //    //var str = $"/{ bossTowerInfo.passLimit + GameDocument.Instance.PlayerManager.VipAddition.plusboostowertimes} (Vip +{ GameDocument.Instance.PlayerManager.VipAddition.plusboostowertimes})".SetColorByForamt(color);

        //    var str = $"/{ bossTowerInfo.passLimit }".SetColorByForamt(color);
        //    Times.text = $"{target.ColorByCon(target > 0)}{str}";
        //}

        /// <summary>
        /// 
        /// </summary>
        /// <param name="item">当前被选中的层数</param>
        public void Select(BossTowerInfo item)
        {
            var shouldSelect = bossTowerInfo == item;
            ItemSelect.gameObject.SetActive(shouldSelect);
            NoSelect.gameObject.SetActive(!shouldSelect);
            if (shouldSelect)
            {
                Name.text = GameDocument.Instance.StrLib[nameId].SetColorByForamt(select);
                Level.text = string.Format(GameDocument.Instance.StrLib[586], bossTowerInfo.id).SetColorByForamt(select);
                // SetTimeColor(select);//取消显示每层的次数
            }
            else
            {


                if (GameDocument.Instance.PlayerManager.PlayerLv < bossTowerInfo.UnLevel)
                {
                    Name.text = GameDocument.Instance.StrLib[nameId].SetColorByForamt(unlock);
                    Level.text = string.Format(GameDocument.Instance.StrLib[586], bossTowerInfo.id).SetColorByForamt(unlock);
                }
                else
                {
                    Name.text = GameDocument.Instance.StrLib[nameId].SetColorByForamt(unselect);
                    Level.text = string.Format(GameDocument.Instance.StrLib[586], bossTowerInfo.id).SetColorByForamt(unselect);
                    // SetTimeColor(unselect);//取消显示每层的次数
                }


            }

            if (shouldSelect)
            {
                OnClickItem?.Invoke(this);
            }
        }

        private string CalPowerNum(BossTowerInfo info)
        {
            var buffs = info.enemybuffs;
            List<Vector2Int> buffVector2 = new List<Vector2Int>();
            foreach (var it in buffs)
            {
                buffVector2.Add(new Vector2Int() { x = it, y = 1 });
            }
            var sumFightValue = FightPowerUtils.GetFightMakeSumFight(info.fightMakeId, 1, buffVector2);//总战力
            //sumFightValue += (long)(sumFightValue * 0.1);//增加10%
            return sumFightValue.ToKMString();
        }
    }

}
