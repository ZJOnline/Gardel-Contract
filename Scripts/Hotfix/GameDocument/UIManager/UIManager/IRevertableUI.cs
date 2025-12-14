using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameClass.UI
{
    /// <summary>
    /// 当触发闪断重连后,UI界面的恢复逻辑
    /// </summary>
    public interface IRevertableUI
    {
        void RevertUI();
    }
}
