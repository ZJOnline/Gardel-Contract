using ETModel;
using GameClass;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class BagViewer : UnitViewer
{
    public SpriteRenderer BagIcon;
    public SpriteRenderer shadow;
    public Transform EffectNode;
    public BoxCollider2D BagCollider;

    public static CustomRandom s_rand = new CustomRandom();

    [HideInInspector]
    public Vector2 randomOffset;

    private GameObject m_effectGo;

    TreasureBagUnit BagDatacontext => DataContext as TreasureBagUnit;

    public override void Init(MistUnit dataContext)
    {
        base.Init(dataContext);

        gameObject.layer = MistBattleEnvironment.LAYER_MIST_BAG;

        if (m_effectGo != null)
        {
            MistBattleEnvironment.EffectReleaser.Invoke(m_effectGo);
            m_effectGo = null;
        }

        if (string.IsNullOrEmpty(BagDatacontext.BagEffect)) //如果未填写BagEffect字段,则显示图标
        {
            BagIcon.enabled = true;
            shadow.enabled = true;
            MistBattleEnvironment.SetSpriteRender(BagIcon, BagDatacontext.BagIcon);
        }
        else
        {
            BagIcon.enabled = false;
            shadow.enabled = false;

            m_effectGo = MistBattleEnvironment.MistEffectGetter.Invoke(BagDatacontext.BagEffect);
            m_effectGo.transform.SetParent(EffectNode);
            m_effectGo.transform.localScale = Vector3.one;
            m_effectGo.transform.localPosition = Vector3.zero;
        }

        BagIcon.transform.localScale = Vector2.one * BagDatacontext.ScaleFactor;
        RandomNodePosition(BagCollider.gameObject);
    }

    public override async ETTask WaitRemove()
    {
        if (BagDatacontext != null && BagDatacontext.Taker != null)
        {
            string effectName = BagDatacontext.takeEffectName;

            var taker = BagDatacontext.Taker;
            DataContext = null;
            if (taker != null)
            {
                await Awaiters.Until(() =>
                {
                    if (BagCollider == null) return true;
                    var targetPos = taker.UnityPosition - (Vector2)BagCollider.transform.localPosition;
                    transform.position = Vector2.MoveTowards(transform.position, targetPos, Time.deltaTime * 5);
                    var dis = Vector2.Distance(transform.position, targetPos);
                    return dis <= 0.001f;
                });

                taker?.RaiseGetTreasure(effectName);
            }

        }
    }

    protected override void OnUpdate()
    {
        //已被拾取的资源袋,不再被碰撞检测
        gameObject.layer = BagDatacontext.IsLooted ? 0 : MistBattleEnvironment.LAYER_MIST_BAG;
    }

    void RandomNodePosition(GameObject go)
    {
        s_rand.Reset((uint)DataContext.UnitId);
        float x = s_rand.Next(-50, 50) * 0.01f;
        float y = s_rand.Next(-50, 50) * 0.01f;
        randomOffset = new Vector2(x, y);
        go.transform.localPosition = randomOffset;
    }

    protected override void InitCollider()
    {
        base.InitCollider();
        ((BoxCollider2D)Collider).size = BagCollider.size * BagCollider.gameObject.transform.localScale;
        Collider.offset = BagCollider.gameObject.transform.localPosition;
    }

    protected override void OnTriggerEnter2D(UnityEngine.Collider2D collision)
    {
    }

    protected override void OnTriggerExit2D(UnityEngine.Collider2D collision)
    {
    }
}
