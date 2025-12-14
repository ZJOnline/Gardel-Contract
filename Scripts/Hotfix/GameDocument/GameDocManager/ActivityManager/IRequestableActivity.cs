using ETModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix.GameManager
{
    /// <summary> 可初始化活动 </summary>
    public interface IRequestableActivity
    {
        ETTask RequestServerData();
    }
}
