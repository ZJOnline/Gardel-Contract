using ETHotfix.Proto;
using ETModel;

namespace ETHotfix
{
    /// <summary>
    /// 功能解锁接口，登陆时和解锁时请求协议
    /// </summary>
    public interface IFunctionUnLock
    {
        /// <summary>
        /// 功能类型
        /// </summary>
        EnumFunction Type { get; }
        /// <summary>
        /// 是否需要登陆时请求消息
        /// </summary>
        bool IsReqMessageAtLogin { get; }
        /// <summary>
        /// 解锁功能时触发
        /// </summary>
        ETTask OnUnLockFunction();
    }
}