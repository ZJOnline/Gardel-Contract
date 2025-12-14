using ETHotfix.GameManager;
using ETHotfix.Proto;
using ETModel;
using Excel;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ETHotfix
{
    public enum TitlePrefabType
    {
        Big,
        Samll
    }
    public partial class NewTitleMark : UIControllerBase,IUIPool<int>
    {
        [UIFieldInit("Loader")]
        public UnityEngine.GameObject Loader;
        [UIFieldInit("LimitTimeMark")]
        public CImage LimitTimeMark;
        [UIFieldInit("TimeCount")]
        public UnityEngine.UI.Text TimeCount_Text;
        [UIFieldInit("TimeCount")]
        public ETHotfix.CountDownPlayerCtrl TimeCount_CountDownPlayerCtrl;
        [UIFieldInit("CountDown")]
        public CImage CountDown;


        TitleManager titleManager;
        [UISerializable]
        public TitlePrefabType type;
        [UISerializable]
        public bool needShowTimeCorner = true;
        UIEffectObject effect;
        protected override void OnAwake()
        {
            titleManager = GameDocument.Instance.TitleManager;
        }
        /// <summary>
        /// time>=0表示已经开始计时，小于0表示未开始计时
        /// </summary>
        /// <param name="titleId"></param>
        /// <param name="endTime"></param>
        public void SetInfo(int titleId, long endTime = -1)
        {
            if (titleId == 0)
            {
                Loader.gameObject.SetActive(false);
                return;
            }
            var config = titleManager.GetTitleCfg(titleId);
            string prefabName = null;
            switch (type)
            {
                case TitlePrefabType.Samll:
                    prefabName = config.samllprefab;
                    break;
                case TitlePrefabType.Big:
                    prefabName = config.bigprefab;
                    break;
            }
            if (effect != null)
            {
                ReleaseUIEffect(effect);
            }
            effect = CreateUIEffect(prefabName, Loader.transform);
            if (CountDown != null)
            {
                if (needShowTimeCorner)
                {
                    if (config.limittime > 0)
                    {
                        if (endTime >= 0)
                        {
                            CountDown.gameObject.SetActive(true);
                            TimeCount_CountDownPlayerCtrl.SetEndTime(endTime);
                            LimitTimeMark.gameObject.SetActive(false);
                        }
                        else
                        {
                            CountDown.gameObject.SetActive(false);
                            LimitTimeMark.gameObject.SetActive(true);
                        }
                    }
                    else
                    {
                        CountDown.gameObject.SetActive(false);
                        LimitTimeMark.gameObject.SetActive(false);
                    }
                }
                else
                {
                    CountDown.gameObject.SetActive(false);
                    LimitTimeMark.gameObject.SetActive(false);
                }
            }
        }

        public void PoolSetData(int data)
        {
            SetInfo(data);
        }
    }
}