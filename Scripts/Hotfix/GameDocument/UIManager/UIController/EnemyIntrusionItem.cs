using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using System;
using ETHotfix.GameManager;
using DG.Tweening;

namespace ETHotfix
{
    public class EnemyIntrusionItem : UIControllerBase, IUIUpdator
    {

        [UIFieldInit("showEffect")]
        public GameObject showEffect;

        [UIFieldInit("Node")]
        public GameObject Node;


        [UIFieldInit("Time")]
        public Text Timetext;

        [UIFieldInit("attackName")]
        public Text attackName;

        [UIFieldInit("Countdown")]
        public GameObject CountdownGo;

        [UIFieldInit("progress")]
        public Image progress;

        [UIFieldInit("attack")]
        public GameObject attackImg;

        [UIFieldInit("headImg")]
        public Button headImg;

        [UIFieldInit("headImg")]
        public Image headImgImg;

        [UIFieldInit("Type")]
        public Image TypeImg;

        [UIFieldInit("BgImage")]
        public Image BgImage;

        [UIFieldInit("headImg")]
        public CircleImageSetter headImgset;

        public Action<EnemyIntrusionItem> action;

        public MonsterInfoAndPos monsterInfoAndPos;
        private float time;
        private DateTime endTime;
        private double TotalSeconds;
        private bool isBattle;
        private bool animaOver;
        protected override void OnAwake()
        {
            CountdownGo.SetActive(false);
            attackImg.gameObject.SetActive(false);
            headImg.onClick.Add(() =>
            {
                if (monsterInfoAndPos != null && monsterInfoAndPos.monster != null)
                {
                    if (monsterInfoAndPos.Battle == false)
                    {
                        action?.Invoke(this);
                    }
                }
            });
        }
        protected override void OnShow()
        {
            GameDocument.Instance.EnemyIntrusionManager.OnMonsterStatusUpdate += EnemyIntrusionManager_OnMonsterStatusUpdate;
        }
        protected override void OnHide()
        {
            if (monsterInfoAndPos!=null)
            {
                monsterInfoAndPos.IsShow = false;
            }
            GameDocument.Instance.EnemyIntrusionManager.OnMonsterStatusUpdate -= EnemyIntrusionManager_OnMonsterStatusUpdate;
        }
        private void EnemyIntrusionManager_OnMonsterStatusUpdate()
        {
            SetData(monsterInfoAndPos);
        }

        public void SetData(MonsterInfoAndPos info)
        {

            time = 1.0f;
            if (info != null && info.monster != null)
            {
                monsterInfoAndPos = info;
                monsterInfoAndPos.IsShow = true;
                attackName.text = monsterInfoAndPos.AttackName;
                //var item = GameDocument.Instance.EnemyIntrusionManager.GetForeignInvasionConfig(info.monster.MonstetId);
                var fight = GameDocument.Instance.FightConfigManager;
                if (fight != null)
                {
                    var config = fight.GetFightMakeResConfig(info.linkfightmakeid);
                    if (config != null)
                        headImgImg.SetSprite(config.headicon);
                    headImgset.RefreshCircleShader();
                    TypeImg.SetSprite(info.monstertype == 1 ? UISpriteLoader.EnemyIntrusion._wdrq_icon_putong : UISpriteLoader.EnemyIntrusion._wdrq_icon_jingying);
                    BgImage.SetSprite(info.monstertype == 1 ? UISpriteLoader.EnemyIntrusion._wdrq_touxiangkuang_putong : UISpriteLoader.EnemyIntrusion._wdrq_touxiangkuang_jingying,true);
                }
                attackImg.gameObject.SetActive(monsterInfoAndPos.Battle);
                isBattle = monsterInfoAndPos.Battle;
                endTime = monsterInfoAndPos.EndTime;
                TotalSeconds = GameDocument.Instance.EnemyIntrusionManager.Paramconfig.firststagerefeashtime * 60;
                OnUpdate();
            }
        }
        public async void SetData(MonsterInfoAndPos info, Vector3 startV, Transform effectTf)
        {
            animaOver = false;
            SetData(info);
            Node.SetActive(false);
            var effect = CreateUIEffect(UIEffectloader.ui_gwrq_guangqiu_01, effectTf);
            effect.gameObject.SetActive(false);
            effect.gameObject.transform.position = effectTf.position;
            effect.gameObject.transform.localRotation = Quaternion.FromToRotation(Vector3.left, (gameObject.transform.position - effect.gameObject.transform.position));
            effect.gameObject.SetActive(true);
            var tween = effect.gameObject.transform.DOMove(gameObject.transform.position, 1f);
            await new WaitForSeconds(1f);
            if (info != null&& Node!=null)
            {
                Node.SetActive(true);
            }
            if (showEffect!=null)
            {
                var temp = CreateUIEffect(UIEffectloader.ui_gwrq_guangqiu_02, showEffect.transform);
                await new WaitForSeconds(0.5f);
                ReleaseUIEffect(effect);
                ReleaseUIEffect(temp);
                animaOver = true;
            }
        }

        public void OnUpdate()
        {
            if (isBattle == true)
            {
                CountdownGo.gameObject.SetActive(false);
                return;
            }
            if (time >= 1.0f)
            {
                if (monsterInfoAndPos != null && monsterInfoAndPos.monster != null)
                {
                    var span = monsterInfoAndPos.EndTime - CommonTools.ServerTime;
                    CountdownGo.gameObject.SetActive(span.TotalSeconds > 0);
                    if (span.TotalSeconds > 0)
                    {
                        Timetext.text = string.Format("{0:D2}:{1:D2}", span.Minutes, span.Seconds);
                    }
                    else
                    {
                        Node.SetActive(animaOver&& TotalSeconds <= 0);
                    }
                    progress.fillAmount = (float)(span.TotalSeconds / TotalSeconds);
                }
                time = 0;
            }
            time += Time.deltaTime;
        }
    }
}

