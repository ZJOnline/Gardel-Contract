using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using static GPPlatform.ServerList;
using ETModel;
using System;

namespace ETHotfix
{
    public class ServerInfoItem : UIControllerBase, ILoopListItem<ServerInfo>
    {
        [UIFieldInit("ServerItem")]
        public ButtonEx buttonItem;
        [UIFieldInit("Res")]
        public Image Res;
        [UIFieldInit("status")]
        public Text State;
        [UIFieldInit("Name")]
        public Text Name;
        public Action<ServerInfoItem> action;

        public ServerInfo CurData;
        protected override void OnAwake()
        {
            buttonItem.onClick.Add(() =>
            {
                action?.Invoke(this);
            });
        }
        public void SetData(ServerInfo data)
        {
            CurData = data;
            Name.text = data.serverName;
            Res.SetSprite(UISpriteLoader.LoginView._dl_weihu);
            switch (data.serverState)
            {
                //客户端显示状态0停止、1繁忙、2拥挤、3良好、4正常、5测试、6维护
                case 1:
                    Res.SetSprite(UISpriteLoader.LoginView._dl_baoman);
                    break;
                case 2:
                    Res.SetSprite(UISpriteLoader.LoginView._dl_yongji);
                    break;
                case 3:
                case 4:
                    Res.SetSprite(UISpriteLoader.LoginView._dl_tongchang);
                    break;
                default:
                    Res.SetSprite(UISpriteLoader.LoginView._dl_weihu);
                    break;
            }
            //服务器标签1新 2推荐 4热 2020/04/17
            int recommend = 0;
            int.TryParse(data.recommend, out recommend);
            var news  = recommend & 1;
            var recs = recommend & 2;
            var hots = recommend & 4;
            var tips = string.Empty;
            if (news == 1)
            {
                tips += GameDocument.Instance.StrLib[59];//体验服
            }
            if (recs==2)
            {
                tips+= GameDocument.Instance.StrLib[57]; //推荐
            }
            if (hots == 4)
            {
                tips += GameDocument.Instance.StrLib[58]; //热
            }
            State.text = tips;
            //switch (recommend)
            //{
            //    case "1": { State.text = GameDocument.Instance.StrLib[57]; } break;
            //    case "2": { State.text = GameDocument.Instance.StrLib[58]; } break;
            //    case "4": { State.text = GameDocument.Instance.StrLib[59]; } break;
            //    default:
            //        State.text = string.Empty;
            //        break;
            //}

        }


    }

}

