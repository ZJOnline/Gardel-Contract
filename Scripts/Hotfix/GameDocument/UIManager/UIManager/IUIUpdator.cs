using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ETHotfix
{
    public interface IUIUpdator
    {
        void OnUpdate();
    }

    public interface IUILateUpdator
    {
        void OnLateUpdate();
    }
}
