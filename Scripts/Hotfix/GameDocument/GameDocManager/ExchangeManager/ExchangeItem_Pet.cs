using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETHotfix.Proto;

namespace ETHotfix.GameManager
{
    public class ExchangeItem_Pet : ExchangeItem,
        IExchangeFilter_ID,
        IExchangeFilter_AwakeLevel,
        IExchangeFilter_Class,
        IExchangeFilter_Level,
        IExchangeFilter_Quality,
        IExchangeFilter_RaceType
    {

        public override RewardTypeEnum ItemType => RewardTypeEnum.RtePet;
        public override long ItemCount => GameDocument.Instance.PetViewManager.FindPetInfoByIdx(PetIdx) == null ? 0 : 1;


        private int m_id;
        public int ID
        {
            get { return PetInfo != null ? PetInfo.Id : m_id; }
            set { m_id = value; }
        }
        private int m_awakeLevel;
        public int AwakeLevel
        {
            get { return PetInfo != null ? PetInfo.UpLvl : m_awakeLevel; }
            set { m_awakeLevel = value; }
        }
        private int m_class;
        public int Class
        {
            get { return PetInfo != null ? PetInfo.Class : m_class; }
            set { m_class = value; }
        }
        private int m_level;
        public int Level
        {
            get { return PetInfo != null ? PetInfo.Level : m_level; }
            set { m_level = value; }
        }
        private int m_quality;
        public int Quality
        {
            get { return PetInfo != null ? PetInfo.Rarity : m_quality; }
            set { m_quality = value; }
        }
        private int m_raceType;
        public int RaceType
        {
            get { return PetInfo != null ? PetInfo.PetType : m_raceType; }
            set { m_raceType = value; }
        }

     
        public string PetIdx { get; set; }
        public PetInfo PetInfo => m_petInfo == null ? GameDocument.Instance.PetViewManager.FindPetInfoByIdx(PetIdx) : m_petInfo;
        private PetInfo m_petInfo;

        public ExchangeItem_Pet(string petIdx)
        {
            PetIdx = petIdx;
        }

        public void MakeFakePetInfo()
        {
            foreach (Excel.PetBaseProperties config in GameDocument.Instance.PetViewManager.PetBaseProperties)
            {
                if ((ID == 0 || config.petid == ID) &&
                    (Class == 0 || config.petclass == Class) &&
                    (Quality == 0 || config.startrarity == Quality) &&
                    (RaceType == 0 || config.pettype == RaceType))
                {
                    m_petInfo = new PetInfo(new Pet
                    {
                        PetBookId = config.petid,
                        PetLvl = Level > 0 ? Level : 1,
                        PetUpLvl = AwakeLevel > 0 ? AwakeLevel : 1,
                    }, config);
                    return;
                }
            }
        }

        public override bool IsMatch(Addition addition)
        {
            if (PetInfo == null) return false;
            if (PetInfo.petProto.PetLockStatus == 1) return false;

            return base.IsMatch(addition);
        }
    }
}
