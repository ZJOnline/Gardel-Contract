using UnityEngine;

namespace GameClass
{
    public class ShopCellViewer : BaseCellViewer
    {
        public TextMesh txtName;

        public override void SetData(CellObject dataContext)
        {
            base.SetData(dataContext);
            ShopCell shopCell = dataContext as ShopCell;
            if (shopCell.NameId > 0)
            {
                txtName.gameObject.SetActive(true);
                txtName.text = MistBattleEnvironment.LocalStringGetter(shopCell.NameId);
            }
            else
            {
                txtName.gameObject.SetActive(false);
            }
        }
    }
}