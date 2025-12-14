using GameClass;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.Proto;
using System.Linq;
using ETHotfix.GameManager;

namespace ETHotfix
{
    [UIViewModel("OtherInfo", EnumUIType.Window)]
    public partial class OtherInfo : UIViewModelBase
    {
        private bool isApply;
        private Proto.RecentPassed Info;
        protected override void OnAwake()
        {
            Close.onClick.Add(() =>
            {
                Hide();
            });

            Button_ButtonEx.onClick.Add(() =>
            {
                if (Info != null)
                {
                    var idxList = new List<string>();
                    idxList.Add(Info.PlayerIdx);
                    if (isApply)
                    {
                        GameDocument.Instance.FriendManager.RespondAddFriend(true, idxList);
                        Hide();
                    }
                    else
                    {
                        GameDocument.Instance.FriendManager.ApplyAddFriend(idxList, () =>
                        {
                            Button_ButtonEx.interactable = false;
                        });
                    }
                }
            });

            DelButton_ButtonEx.onClick.Add(() =>
            {
                MessageBox.Invoke(GameDocument.Instance.StrLib[333], GameDocument.Instance.StrLib[339], MessageBox.MessageBoxStyleFlag.BTN_OK | MessageBox.MessageBoxStyleFlag.BTN_CANCEL, (it) =>
                {
                    if (it == MessageBox.MessageBoxStyleFlag.BTN_OK)
                    {
                        GameDocument.Instance.FriendManager.DeleteFriend(Info.PlayerIdx, () => { Hide(); });
                    }
                });

            });

            challengeButton_ButtonEx.onClick.Add(async () =>
            {
                if (Info != null)
                {
                    var teamInfo = await GameDocument.Instance.PlayerManager.ClaimPlayerTeamInfo(Info.PlayerIdx);
                    if (teamInfo != null)
                    {
                        var OtherChallengData = new GameManager.ChallengData(Info, teamInfo);
                        var myChallengData = new GameManager.ChallengData(GameDocument.Instance.PlayerManager, GameDocument.Instance.ArenaManager.PlayerRanking);//GameDocument.Instance.PrepareWarManager.TeamInfos[GameDocument.Instance.PrepareWarManager.Selection]
                        GameDocument.Instance.UIManager.ShowUI<ChallengeReadyFightView>().SetInfo(myChallengData, OtherChallengData);
                    }
                }
            });

            ContestToggle_Toggle.onValueChanged.Add((isOn) =>
            {
                if (isOn && Info != null)
                {
                    ContestNode.SetData(Info.PlayerIdx);
                }
            });

        }
        public void SetInfo(Proto.RecentPassed baseInfo, bool isApply = false)
        {
            if (baseInfo != null)
            {
                this.isApply = isApply;
                Info = baseInfo;
                Name_Text.text = baseInfo.PlayerName;
                TitleIdentifyControl_TitleIdentifyControl.SetTitle(baseInfo.TitleId);
                RoleNewTitleItem_RoleNewTitleItem.SetTitleId(baseInfo.CurEquipNewTitleId);
                Vip.text = $"{baseInfo.VipLv}";
                Id_Text.text = $"{baseInfo.ShortId}({GameDocument.Instance.LoginManager.GetServerNameByIndex(baseInfo.ServerIndex)})";
                lv_Text.text = CommonTools.GetLvlString(baseInfo.PlayerLv);
                Avatar.SetData(baseInfo.AvatarBorder, baseInfo.AvatarId, baseInfo.AvatarBorderRank);
                SexController_SexController.SetSex(baseInfo.Sex);
                if (ContestToggle_Toggle.isOn)
                {
                    ContestNode.SetData(Info.PlayerIdx);
                }
                //for (int i = 0; i < rolePetItem_RolePetItem.Count; i++)
                //{
                //    if (i < baseInfo.Pets.count)
                //    {
                //        Pet PetInfo = baseInfo.Pets[i];
                //        var config = GameDocument.Instance.PetViewManager.FindPetCfgByBookId(PetInfo.PetBookId);
                //        if (config != null)
                //        {
                //            rolePetItem_RolePetItem[i].SetData(new PetInfo(PetInfo, config), i, false);
                //        }
                //        else
                //        {
                //            rolePetItem_RolePetItem[i].SetData(null, i, false);
                //        }
                //    }
                //    else
                //    {
                //        rolePetItem_RolePetItem[i].SetData(null, i, false);
                //    }
                //}

                //PetNode_UIControlPool.UpdateList<>();
                long TotalAbility = 0;
                for (int i = 0; i < Item_MainLinePassTeamPetItem.Count; i++)
                {
                    var tempInfo = baseInfo.Pets.FirstOrDefault(s => s != null && (int)s.Position == i + 1);
                    Item_MainLinePassTeamPetItem[i].SetData(tempInfo, baseInfo.AvatarBorder, baseInfo.AvatarId, baseInfo.PlayerName, baseInfo.AvatarBorderRank, baseInfo.Artifact.ToList(),
                        PetUtils.PetTools.GetArtifactPropertys(baseInfo.ArtifactAdditionKeys, baseInfo.ArtifactAdditionValues), baseInfo.NewTitleId.ToList(), baseInfo.PlayerIdx);
                    if (tempInfo != null && tempInfo.Pet != null)
                    {
                        TotalAbility += tempInfo.Pet.Ability;
                    }
                }
                BattlePower_Text.text = TotalAbility.ToKMString();
                Button_ButtonEx.interactable = true;
                bool isSameServer = LoginManager.ServerIndex == baseInfo.ServerIndex.IntToString();
                bool isSelf = baseInfo.PlayerIdx == GameDocument.Instance.PlayerManager.PlayerId;
                bool isAddBtn = !isSelf && isSameServer &&
                                GameDocument.Instance.FriendManager.FindFriendByIdx(baseInfo.PlayerIdx) == null;
                Button_ButtonEx.gameObject.SetActive(isAddBtn);
                challengeButton_ButtonEx.gameObject.SetActive(isSameServer && !isSelf);
                var info = GameDocument.Instance.FriendManager.FriendRecommend.FirstOrDefault(s => s.PlayerIdx == baseInfo.PlayerIdx);
                if (info != null && info.SendAddFriend == true)
                {
                    Button_ButtonEx.interactable = false;
                }

                DelButton_ButtonEx.gameObject.SetActive(GameDocument.Instance.FriendManager.FindFriendByIdx(baseInfo.PlayerIdx) != null);
            }

        }
        
        /// <summary>
        /// 组队玩法显示玩家信息
        /// </summary>
        /// <param name="baseInfo"></param>
        public void SetInfo(Proto.SC_QueryCpPlayerDetail baseInfo)
        {
            challengeButton_ButtonEx.gameObject.SetActive(false);
            DelButton_ButtonEx.gameObject.SetActive(false);
            Button_ButtonEx.gameObject.SetActive(false);
            if (long.TryParse(baseInfo.PlayerIdx, out var id))
            {
                ContestToggle_Toggle.gameObject.SetActive(true);
            }
            else//表示非玩家，就不显示泰坦页签
            {
                ContestToggle_Toggle.isOn = false;
                InfoToggle_Toggle.isOn = true;
                ContestToggle_Toggle.gameObject.SetActive(false);
                InfoNode.gameObject.SetActive(true);
                ContestNode.gameObject.SetActive(false);
            }
            if (baseInfo != null)
            {
                Name_Text.text = baseInfo.PlayerName;
                TitleIdentifyControl_TitleIdentifyControl.SetTitle(baseInfo.TitleId);
                RoleNewTitleItem_RoleNewTitleItem.SetTitleId(baseInfo.CurEquipNewTitleId);
                Vip.text = $"{baseInfo.VipLv}";
                Id_Text.text = $"{baseInfo.ShortId}({GameDocument.Instance.LoginManager.GetServerNameByIndex(baseInfo.ServerIndex)})";
                lv_Text.text = CommonTools.GetLvlString(baseInfo.PlayerLv);
                Avatar.SetData(baseInfo.AvatarBorder, baseInfo.AvatarId, baseInfo.AvatarBorderRank);
                SexController_SexController.SetSex(baseInfo.Sex);
                long TotalAbility = baseInfo.TotalAbility;
                for (int i = 0; i < Item_MainLinePassTeamPetItem.Count; i++)
                {
                    if (baseInfo.Pets.Count > i)
                    {
                        var tempInfo = baseInfo.Pets[i];
                        Item_MainLinePassTeamPetItem[i].SetData(tempInfo);
                    }
                    else
                    {
                        Item_MainLinePassTeamPetItem[i].SetData(null);
                    }
                }
                BattlePower_Text.text = TotalAbility.ToKMString();
            }

        }
    }

}

