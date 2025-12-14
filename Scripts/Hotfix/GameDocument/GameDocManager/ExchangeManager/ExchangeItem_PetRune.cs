using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ETHotfix.Proto;

namespace ETHotfix.GameManager
{
    public class ExchangeItem_PetRune : ExchangeItem, IExchangeFilter_ID, IExchangeFilter_Level, IExchangeFilter_Quality
    {
        public override RewardTypeEnum ItemType => RewardTypeEnum.RteRune;

        public override long ItemCount
        {
            get
            {
                return GameDocument.Instance.RuneManager.GetPetRuneByIdx(m_petRuneIdx) == null ? 0 : 1;

            }
        }

        private PetRuneInfo m_petRuneInfo;
        public PetRuneInfo PetRune => m_petRuneInfo == null ? GameDocument.Instance.RuneManager.GetPetRuneByIdx(m_petRuneIdx) : m_petRuneInfo;

        private int m_ID;
        public int ID
        {
            get
            {
                var temp = PetRune;
                if (temp == null) return m_ID;
                else return temp.ID;
            }
            set
            {
                m_ID = value;
            }
        }

        private int m_level;
        public int Level
        {
            get
            {
                var temp = PetRune;
                if (temp == null) return m_level;
                else return temp.Level;
            }
            set { m_level = value; }
        }

        private int m_quality;
        public int Quality
        {
            get { return PetRune != null ? PetRune.petRuneConfig.runerarity: m_quality; }
            set { m_quality = value; }
        }

        private string m_petRuneIdx;

        public ExchangeItem_PetRune(string petRuneIdx)
        {
            m_petRuneIdx = petRuneIdx;
        }

        public override bool IsMatch(Addition addition)
        {
            if (PetRune == null) return false;
            if (PetRune.rune.RuneLockStatus == 1) return false;

            return base.IsMatch(addition);
        }

        internal void MakeFakeRuneInfo()
        {
            foreach (Excel.PetRuneProperties configData in GameDocument.Instance.RuneManager.PetRuneDataInfo)
            {
                if ((Quality == 0 || configData.runerarity == Quality) &&
                    (ID == 0 || configData.runeid == ID)
                    )
                    m_petRuneInfo = new PetRuneInfo(
                        new Rune
                        {
                            RuneBookId = configData.runeid,
                            RuneLvl = Level > 0 ? Level : 1,
                        });
            }
        }
    }
}
