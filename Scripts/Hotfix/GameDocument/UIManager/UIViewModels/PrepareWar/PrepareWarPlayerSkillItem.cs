using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using UnityEngine.EventSystems;
using System;
using Excel;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [Obsolete("废弃")]
    public class PrepareWarPlayerSkillItem : UIControllerBase
    {
        [UIFieldInit("Select")]
        public Image SelectImage;
        [UIFieldInit("skillName")]
        public Text skillName;
        [UIFieldInit("LockText")]
        public Text LockText;
        [UIFieldInit("Lock")]
        public Image Lock;
        [UIFieldInit("skillImage")]
        public Image skillImage;

        [UIFieldInit("skilldesc")]
        public Text skilldesc;

        [UIFieldInit("UnSelect")]
        public Image UnSelect;

        [UIFieldInit("jdt")]
        public GameObject jdt;

        [UIFieldInit("jdtEnd")]
        public GameObject jdtEnd;

        public Action<PrepareWarPlayerSkillItem> action;
        public Playerskill CurSkill;
        protected override void OnAwake()
        {
            skillImage.AddListener(UnityEngine.EventSystems.EventTriggerType.PointerClick, OnSelecClick);
        }

        private void OnSelecClick(BaseEventData eventData)
        {
            action?.Invoke(this);
        }
        public void SetData(Playerskill playerskill,bool end)
        {
            if (SelectImage != null)
                SelectImage.gameObject.SetActive(false);

            if (UnSelect != null)
            {
                UnSelect.gameObject.SetActive(false);
            }

            CurSkill = playerskill;
            var player = GameDocument.Instance.PlayerManager;
            skillImage.gameObject.SetActive(playerskill != null);
            skillName.gameObject.SetActive(playerskill != null);
            if (playerskill != null)
            {
                skillImage.SetSprite(playerskill.skillres);
                skillName.text = GameDocument.Instance.StrLib[playerskill.name];
                if (Lock != null)
                    Lock.gameObject.SetActive(GameDocument.Instance.PlayerManager.PlayerLv < playerskill.unlock);
                if (jdt != null)
                {
                    jdt.SetActive(GameDocument.Instance.PlayerManager.PlayerLv >= playerskill.unlock);
                    if (end && jdtEnd != null)
                    {
                        jdtEnd.SetActive(GameDocument.Instance.PlayerManager.PlayerLv >= playerskill.unlock);
                    }
                }
                if (LockText != null)
                {
                    LockText.text = string.Format(GameDocument.Instance.StrLib[127], playerskill.unlock);
                    LockText.gameObject.SetActive(player != null && player.PlayerLv < playerskill.unlock);
                }
                if (skilldesc != null)
                {
                    //skilldesc.text = GameDocument.Instance.StrLib[playerskill.desc];
                }
            }
        }
        public void SetData(int skillId)
        {

            if (SelectImage != null)
            {
                SelectImage.gameObject.SetActive(false);
            }
            if (LockText = null)
            {
                LockText.gameObject.SetActive(false);
                Lock.gameObject.SetActive(false);
            }

            var manager = GameDocument.Instance.PrepareWarManager;
            if (manager != null)
            {
                var config = manager.FindSkillConfigById(skillId);
                skillImage.gameObject.SetActive(config != null);
                skillName.gameObject.SetActive(config != null);
                if (config != null)
                {
                    skillImage.SetSprite(config.skillres);
                    skillName.text = GameDocument.Instance.StrLib[config.name];
                    if (skilldesc != null)
                    {
                        //skilldesc.text = GameDocument.Instance.StrLib[config.desc];
                    }
                }
            }
        }
    }


}
