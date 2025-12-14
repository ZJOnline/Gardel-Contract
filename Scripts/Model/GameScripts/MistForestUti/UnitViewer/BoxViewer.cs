using GameClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class BoxViewer : UnitViewer
{
    public Transform BoxEffectNode;

    private GameObject m_boxEffectGo;

    TreasureBoxUnit BoxDatacontext => DataContext as TreasureBoxUnit;

    public override void Init(MistUnit dataContext)
    {
        base.Init(dataContext);

        if (m_boxEffectGo != null)
        {
            MistBattleEnvironment.EffectReleaser.Invoke(m_boxEffectGo);
            m_boxEffectGo = null;
        }
        m_boxEffectGo = MistBattleEnvironment.MistEffectGetter.Invoke(BoxDatacontext.EffectPrefabName);
        if (m_boxEffectGo == null) return;

        m_boxEffectGo.transform.SetParent(BoxEffectNode);
        m_boxEffectGo.transform.localScale = Vector3.one;
        m_boxEffectGo.transform.localPosition = Vector3.zero;
    }
}
