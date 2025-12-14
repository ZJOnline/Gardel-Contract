using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using System;
using FightLogic_Hotfix.Scripts.LogicObject;
using FightLogic_Hotfix.Scripts.Battle;

namespace ETHotfix
{
    public class NewbeeUI_PetDeadWords : UIControllerBase
    {
        [UIFieldInit("Text")]
        public Text DeadWordsContent;
        [UIFieldInit("DeadWordLayout")]
        public Transform DeadWordLayout;

        private Vector2 m_offset;
        private bool m_waiting;
        private float m_waitTime;
        public async ETTask WaitEnemyDead(string deadWords, float showTime, Vector2 offset)
        {
            m_waiting = true;
            m_offset = offset;
            DeadWordLayout.gameObject.SetActive(false);
            DeadWordsContent.text = deadWords;
            m_waitTime = showTime;

            EventManager.Regist(EventId.KillMonster, OnMonsterDeadhandle);

            await new WaitUntil(() => !m_waiting);

            if (gameObject == null) return;
            DeadWordLayout.gameObject.SetActive(false);
        }
        public async ETTask WaitAnyEnemy(string word, float showTime, Vector2 offset)
        {
            m_offset = offset;
            m_waiting = true;
            DeadWordLayout.gameObject.SetActive(false);
            DeadWordsContent.text = word;
            m_waitTime = showTime;

            UnitPet targetEnemy = null;
            foreach (var petObj in GameDocument.Instance.FightManager.GetAllLiveObject())
            {
                if (petObj.LogicObjectType == LogicObjectType.Pet && petObj.Camp != GameDocument.Instance.FightManager.SelfCamp)
                {
                    targetEnemy = UnitManager.Instance.GetUpdateUnit(petObj.Gid) as UnitPet;
                    break;
                }
            }
            MonsterSaywords(targetEnemy);

            await new WaitUntil(() => !m_waiting);
            if (gameObject == null) return;
            DeadWordLayout.gameObject.SetActive(false);
        }

        private void OnMonsterDeadhandle(object obj)
        {
            EventManager.UnRegist(EventId.KillMonster, OnMonsterDeadhandle);

            if (obj is LogicPet deadMonster)
            {
                var deadTarget = UnitManager.Instance.GetUpdateUnit(deadMonster.Gid) as UnitPet;
                MonsterSaywords(deadTarget);
            }
        }

        public async ETTask SayWords(UnitPet sayMonster, string word, float showTime, Vector2 offset)
        {
            m_offset = offset;
            m_waiting = true;
            DeadWordLayout.gameObject.SetActive(false);
            DeadWordsContent.text = word;
            m_waitTime = showTime;
            MonsterSaywords(sayMonster);
            await new WaitUntil(() => !m_waiting);

            if (gameObject == null) return;
            DeadWordLayout.gameObject.SetActive(false);
        }

        private async void MonsterSaywords(UnitPet deadMonster)
        {
            if (deadMonster == null)
            {
                Debug.LogError("[新手引导]怪物发言未找到怪物,跳过");
                return;
            }

            DeadWordLayout.gameObject.SetActive(true);
            await new WaitUntil(() =>
            {
                if (DeadWordLayout == null || DeadWordLayout.gameObject == null) return true;

                Vector2 pos = FightViewer.FightCamera.WorldToScreenPoint(deadMonster.Position);
                pos = GameDocument.Instance.UIManager.UICamera.ScreenToWorldPoint(pos);
                DeadWordLayout.transform.position = new Vector3(pos.x, pos.y, DeadWordLayout.transform.position.z);
                DeadWordLayout.transform.localPosition += (Vector3)m_offset;

                m_waitTime -= Time.deltaTime;

                return m_waitTime <= 0;
            });

            m_waiting = false;
        }
    }
}
