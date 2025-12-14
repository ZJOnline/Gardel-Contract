using ETHotfix;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using ETModel;
using ETHotfix.Proto;

public class CommentController : UIControllerBase
{
    [UIFieldInit("Btn")]
    public ButtonEx Btn;
    [UIFieldInit("Num")]
    public Text Num;

    private CommentTypeEnum CommentType;
    private int CommentLinkId;

    private bool isHideInput;
    protected override void OnAwake()
    {
        Btn.onClick.Add(() =>
        {
            GameDocument.Instance.UIManager.ShowUI<CommentView>().SetData(CommentType, CommentLinkId, isHideInput);
        });
    }

    protected override void OnShow()
    {
        Num.text = string.Empty;
        GameDocument.Instance.CommentManager.OnCommentCountUpdate += CommentManager_OnCommentCountUpdate;
    }

    public void SetData(CommentTypeEnum commentTypeEnum, int linkId, bool bHideInput = false)
    {
        isHideInput = bHideInput;
        CommentType = commentTypeEnum;
        CommentLinkId = linkId;
        GameDocument.Instance.CommentManager.CommentCount(CommentType, CommentLinkId);
    }

    private void CommentManager_OnCommentCountUpdate(int commentCount)
    {
        Num.text = commentCount.ToString();
    }

    protected override void OnHide()
    {
        GameDocument.Instance.CommentManager.OnCommentCountUpdate -= CommentManager_OnCommentCountUpdate;
    }
}
