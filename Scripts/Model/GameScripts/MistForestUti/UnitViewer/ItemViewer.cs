using Excel;
using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace GameClass
{
    public class ItemViewer : UnitViewer
    {
        public SpriteRenderer Icon;
        public Transform EffectNode;

        public ItemUnit ItemDataContext => DataContext as ItemUnit;

        private GameObject m_effectGo;

        public override void Init(MistUnit dataContext)
        {
            base.Init(dataContext);

            if (Icon != null)
            {
                var itemConfig =
                            MistBattleEnvironment
                            .ExcelGetter
                            .GetExcelData<MistItem>()["itemid"][(int)ItemDataContext.ItemId];
                if (itemConfig != null)
                {

                    if (m_effectGo != null)
                    {
                        MistBattleEnvironment.EffectReleaser.Invoke(m_effectGo);
                        m_effectGo = null;
                    }

                    if (string.IsNullOrEmpty(itemConfig.effectname)) //如果未填写Effect字段,则显示图标
                    {
                        Icon.enabled = true;
                        MistBattleEnvironment.SetSpriteRender(Icon, itemConfig.iconres);
                    }
                    else
                    {
                        Icon.enabled = false;

                        m_effectGo = MistBattleEnvironment.MistEffectGetter.Invoke(itemConfig.effectname);
                        m_effectGo.transform.SetParent(EffectNode);
                        m_effectGo.transform.localScale = Vector3.one;
                        m_effectGo.transform.localPosition = Vector3.zero;
                    }
                }
            }
        }
    }
}
