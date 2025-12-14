using ETModel;
using ETModel.Proto;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GameClass
{
    public class BlockGridViewer : UnitViewer
    {
        public BoxCollider2D BlockCollider;
        public Animation anim;

        public BlockGridUnit BlockGrid => DataContext as BlockGridUnit;

        public override void Init(MistUnit dataContext)
        {
            if(DataContext!=null)
            {
                DataContext.OnPropertyChangedEvent -= DataContext_OnPropertyChangedEvent;
            }

            base.Init(dataContext);

            BlockCollider.gameObject.layer = MistBattleEnvironment.OBSTRUCT_LAYER;

            UpdateBlockAnim();

            dataContext.OnPropertyChangedEvent += DataContext_OnPropertyChangedEvent;
        }

        private void DataContext_OnPropertyChangedEvent(MistUnitPropTypeEnum arg1, long arg2, long arg3)
        {
            if (arg1 == MistUnitPropTypeEnum.MuptLifeState)
            {
                UpdateBlockAnim();
            }
        }

        void UpdateBlockAnim()
        {
            if (BlockGrid.LifeState == LifeStateEnum.LseSurvival)
            {
                anim.Play("mist_blockgrid_01");
            }
            else if (BlockGrid.LifeState == LifeStateEnum.LseDead)
            {
                anim.Play("mist_blockgrid_02");
            }

            BlockCollider.gameObject.SetActive(BlockGrid.LifeState == LifeStateEnum.LseSurvival);
        }

        protected override void OnDispose()
        {
            if (DataContext != null)
                DataContext.OnPropertyChangedEvent -= DataContext_OnPropertyChangedEvent;
        }
    }
}
