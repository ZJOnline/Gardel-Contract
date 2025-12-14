using ETModel;
using GPCommon;
using Spine.Unity;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ETHotfix
{
    public class ScreenEffectNode : UIControllerBase
    {
        [UIFieldInit("Mask")]
        public UnityEngine.UI.Image Mask;
        [UIFieldInit("Word")]
        public GameClass.UI.LocalizationImage Word;
        [UIFieldInit("EffectParent")]
        public UnityEngine.GameObject EffectParent;

        struct EffectNode
        {
            public int skillId;
            public bool IsSelf;

            public override string ToString()
            {
                return $"skillId:{skillId},isSelf:{IsSelf}";
            }
        }

        UIEffectObject effectGo;
        Queue<EffectNode> effectPlayline = new Queue<EffectNode>();

        Coroutine playCor;

        protected override void OnShow()
        {
            EventManager.Regist(EventId.PetSkillShowTrigger, OnEffectTrigger);
        }

        protected override void OnHide()
        {
            EventManager.UnRegist(EventId.PetSkillShowTrigger, OnEffectTrigger);
            if (playCor != null)
            {
                StopCoroutine(playCor);
                playCor = null;
            }
            foreach (var playInfo in effectPlayline)
            {
                EventManager.Dispatch(EventId.PetSkillShowEnd, playInfo.skillId, playInfo.IsSelf);
            }
            effectPlayline.Clear();
            if (effectGo != null)
            {
                ReleaseUIEffect(effectGo);
                effectGo = null;
            }
        }

        private void OnEffectTrigger(object skillId_obj, object isSelf_obj)
        {
            if (skillId_obj is int skillId && isSelf_obj is bool isSelf)
            {
                effectPlayline.Enqueue(CreateEffectNode(skillId, isSelf));
                if (playCor == null)
                {
                    playCor = StartCoroutine(BeginPlay());
                }
            }
        }

        private IEnumerator BeginPlay()
        {
            while (effectPlayline.Count > 0)
            {
                Mask.gameObject.SetActive(true);
                Word.gameObject.SetActive(false);
                var playInfo = effectPlayline.Dequeue();

                Debug.Log($"<color=#ff00ff>[入场技]播放入场技:{playInfo}</color>");
                Vector3 localScale = playInfo.IsSelf ? Vector3.one : new Vector3(-1, 1, 1);
                var skillConf = GameDocument.Instance.ExcelLoader.GetExcelData<Excel.PetWarcryEffectConfig>()["skillid"][playInfo.skillId];

                if (!string.IsNullOrEmpty(skillConf.effectres))
                {
                    effectGo = CreateUIEffect(skillConf.effectres, EffectParent.transform);
                    gameObject.transform.localScale = localScale;
                    if (!string.IsNullOrEmpty(skillConf.animationname))
                    {
                        effectGo.Play(null, skillConf.animationname);
                    }
                    effectGo.SetSpeed(skillConf.effectspeed);
                }

                float totalDuration = skillConf.duration;
                if (!string.IsNullOrEmpty(skillConf.wordimg))
                {
                    RectTransform wordRect = Word.rectTransform;
                    Word.SetSprite(skillConf.wordimg);
                    wordRect.anchoredPosition = new Vector2(skillConf.wordposx, skillConf.wordposy);
                    wordRect.localScale = localScale;
                    yield return new WaitForSeconds(skillConf.wordappeartime);
                    Word.gameObject.SetActive(true);
                    yield return new WaitForSeconds(skillConf.wordduration);
                    Word.gameObject.SetActive(false);
                    totalDuration -= (skillConf.wordappeartime + skillConf.wordduration);
                }

                if (totalDuration > 0)
                    yield return new WaitForSeconds(totalDuration);
                if (effectGo != null)
                    ReleaseUIEffect(effectGo);

                EventManager.Dispatch(EventId.PetSkillShowEnd, playInfo.skillId, playInfo.IsSelf);
            }

            playCor = null;
            Mask.gameObject.SetActive(false);
        }

        EffectNode CreateEffectNode(int skillId, bool isSelf)
        {
            var res = new EffectNode
            {
                IsSelf = isSelf,
                skillId = skillId,
            };
            return res;
        }
    }
}
