using ETHotfix.PetUtils;
using ETHotfix.Proto;
using Excel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    /// <summary> 好友助阵队伍数据 </summary>
    public class MineFriendHelpFormData
    {
        List<PetDisplay> petDisplays = new List<PetDisplay>();
        public MineFriendHelpFormData(FriendHelpDisplayInfo info)
        {
            FriendName = info.FriendName;
            FriendPlayerId = long.Parse(info.FriendIdx);
            PetForm = new PetDisplayInfo[MineFriendHelper.FORMSLOT_COUNT];
            for (int i = 0; i < info.PetList.count && i < PetForm.Length; i++)
            {
                PetForm[i] = info.PetList[i];
                petDisplays.Add(new PetDisplay(info.PetList[i]));
            }
            BattlePower = petDisplays.GetPetSumFighting();

        }

        public string FriendName { get; private set; }
        public long FriendPlayerId { get; private set; }
        public long BattlePower { get; private set; }
        public PetDisplayInfo[] PetForm { get; private set; }
        public FormState State
        {
            get
            {
                if (GameDocument.Instance.MinecraftManager.FriendHelper.IsApplying(this))
                    return FormState.Applying;
                else
                    return FormState.Appliable;
            }
        }

        /// <summary> 申请使用助阵队伍 </summary>
        public void SendRequest()
        {
            if (State == FormState.Appliable)
            {
                var request = new CS_ApplyFriendHelp();
                request.TargetIdx = FriendPlayerId.ToString();
                MessageSendHelper.Send(request);
            }
        }

        public enum FormState
        {
            /// <summary> 可申请 </summary>
            Appliable,
            /// <summary> 申请中 </summary>
            Applying
        }
    }
}
