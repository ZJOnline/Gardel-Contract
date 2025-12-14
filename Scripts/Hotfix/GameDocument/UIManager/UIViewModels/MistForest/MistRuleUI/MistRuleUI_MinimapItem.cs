using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using BattlePlayerInfo = GameClass.BattlePlayerInfo;
using GPCommon;
using System;

namespace ETHotfix
{
    public class MistRuleUI_MinimapItem : UIControllerBase
    {
        [UIFieldInit("head")]
        public Image Head;
        [UIFieldInit("head")]
        public CircleImageSetter setter;

        private BattlePlayerInfo dataContext;
        internal async void SetData(BattlePlayerInfo info)
        {
            dataContext = info;
            gameObject.SetActive(false);
            await Awaiters.Until(() => dataContext.IsValid);
            gameObject.SetActive(true);
            Head.SetSprite(GameDocument.Instance.PlayerManager.FindAvatarById(info.AvatorId));
            setter.RefreshCircleShader();
        }

        internal void Update(Vector2 minimapScaleFactor)
        {
            if (dataContext == null || !dataContext.IsValid) return;

            var player = MistBattleEnvironment.Instance.UnitSystem.GetPlayerUnitByPlayerId(dataContext.PlayerId);
            if (player == null) return;

            gameObject.transform.localPosition = player.UnityPosition * minimapScaleFactor;
        }
    }
}
