using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.GameManager;
using ETHotfix.Proto;
using GameClass;
using Google.Protobuf.Collections;
using System.Linq;

namespace ETHotfix
{
    public class RoleInfoCrossArenaItem : UIControllerBase
    {
        [UISerializable]
        public CrossArenaDBKey arenaDBKey;

        [UIFieldInit("Text")]
        public UnityEngine.UI.Text Text;


        public void SetData(RepeatedField<CrossArenaDBKey> crossArenaDBKeys, RepeatedField<int> value)
        {
            Text.text = $"0";
            if (arenaDBKey == CrossArenaDBKey.LtWinrateNum)
            {
                var LtWinnumIndex = crossArenaDBKeys.IndexOf(CrossArenaDBKey.LtWinnum);
                var LtBattlenumIndex = crossArenaDBKeys.IndexOf(CrossArenaDBKey.LtBattlenum);
                if (LtWinnumIndex < 0 || LtBattlenumIndex < 0)
                {
                    Text.text = ColorStringUtil.Zero;
                }
                else
                {
                    Text.text = (value[LtWinnumIndex] / Mathf.Max(1, (float)value[LtBattlenumIndex])).ToPercentStr().Replace("%", string.Empty);
                }
            }
            else
            {
                for (int i = 0; i < crossArenaDBKeys.count; i++)
                {
                    if (crossArenaDBKeys[i] == arenaDBKey)
                    {
                        Text.text = value[i].ToString();
                        break;
                    }
                }
            }

        }
    }
}
