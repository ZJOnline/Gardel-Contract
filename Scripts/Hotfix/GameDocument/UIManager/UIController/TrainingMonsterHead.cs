using ETHotfix.GameManager;
using FightLogic_Hotfix.Scripts.Core.Config;

namespace ETHotfix
{
    public class TrainingMonsterHead : UIControllerBase
    {
        [UIFieldInit("MonsterHead")]
        public CImage MonsterHead_Image;
        [UIFieldInit("MonsterHead")]
        public CircleImageSetter MonsterHead_CircleImageSetter;
        [UIFieldInit("MonsterHead")]
        public Coffee.UIExtensions.UIFlip MonsterHead_UIFlip;
        [UIFieldInit("FrameImage")]
        public CImage FrameImage;


        private int fightMakeId;
        
        public void SetData(int fightMakeId,TrainingPointType pointType)
        {
            if (this.fightMakeId == fightMakeId)
            {
                return;
            }

            this.fightMakeId = fightMakeId;
            
            var petData = GameDocument.Instance.FightConfigManager.GetBossOrFirstEnemy(fightMakeId);
            if (petData == null)
            {
                return;
            }

            var petconfig = LogicConfigManager.Instance.PetBaseProperties_petid[petData.petCfgId];
            if (petconfig == null)
            {
                return;
            }
            
            MonsterHead_Image.SetSprite(petconfig.petres);
            if (pointType == TrainingPointType.NormalMonster)
            {
                FrameImage.SetSprite(TrainingUtil.NormalMonsterTypeRes(petconfig.pettype));
            }
            else
            {
                FrameImage.SetSprite(TrainingUtil.AdvanceMonsterTypeRes(petconfig.pettype));
            }
            MonsterHead_CircleImageSetter.RefreshCircleShader();            
        }
    }
}