/* ========================================================================
* 【本类功能概述】
* 
* 作者：zxl 时间：2021/12/20 14:28:29
* 文件名：PetFight_BattleDedPetItem
* 版本：V1.0.1
*
* 修改者： 时间： 
* 修改说明：
* ========================================================================
*/

using FightLogic_Hotfix.Scripts.LogicObject;
using System.Collections;
using UnityEngine;

namespace ETHotfix
{
    /// <summary>
    /// 战斗中死亡的宠物
    /// </summary>
    public class PetFight_BattleDedPetItem : UIControllerBase, IUIPool<LogicPet>
    {
        [UIFieldInit("AvatarIcon_CircleImageControl")]
        public CImage AvatarIcon_CircleImageControl_Image;
        [UIFieldInit("AvatarIcon_CircleImageControl")]
        public CircleImageSetter AvatarIcon_CircleImageControl_CircleImageSetter;
        [UIFieldInit("AvatarIcon_CircleImageControl")]
        public ETHotfix.AvatarIcon_CircleImageControl AvatarIcon_CircleImageControl_AvatarIcon_CircleImageControl;
        [UIFieldInit("effect")]
        public UnityEngine.GameObject effect;
        float duration = 2f;
        public LogicPet Data => m_data;
        public LogicPet m_data;
        Coroutine playEffectIE;

        private void StopPlayEffect()
        {
            if (playEffectIE != null)
                StopCoroutine(playEffectIE);
            playEffectIE = null;
        }

        protected override void OnHide()
        {
            effect.gameObject.SetActive(false);
            StopPlayEffect();

        }
        public void PoolSetData(LogicPet data)
        {
            PlayEffect();
            m_data = data;
            var icon = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(m_data.PetCfgId).petres;
            AvatarIcon_CircleImageControl_AvatarIcon_CircleImageControl.SetIcon(icon);
        }
        public void PlayEffect()
        {
            StopPlayEffect();
            playEffectIE = StartCoroutine(PlayEffectIE());
        }
        IEnumerator PlayEffectIE()
        {
            effect.gameObject.SetActive(true);
            yield return new WaitForSeconds(duration);
            effect.gameObject.SetActive(false);
        }
    }
}