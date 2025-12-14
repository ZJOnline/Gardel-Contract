namespace GameClass
{
    public static class MistVirtualServerConstDefine
    {
        /// <summary>
        /// 拾取道具读条BuffId
        /// </summary>
        public const int BUFF_ID_ITEM_PROGRESS = 1;
        /// <summary>
        /// 拾取宝箱读条BuffId
        /// </summary>
        public const int BUFF_ID_BOX_PROGRESS = 3;
        /// <summary>
        /// 玩家不逮捕buffid
        /// </summary>
        public const int BUFF_ID_PLAYER_ARREST = 42;

        /// <summary>
        /// 单元通关触发添加单元
        /// </summary>
        public const int UNIT_TRIGGER_PROP_PASS_ADD = 900;
        /// <summary>
        /// 单元通关触发移除单元
        /// </summary>
        public const int UNIT_TRIGGER_PROP_PASS_REMOVE = 901;
        /// <summary>
        /// 单元触碰触发传送到指定(x,y)坐标
        /// </summary>
        public const int UNIT_TRIGGER_PROP_TOUCH_COLLISION = 902;
        /// <summary>
        /// 坐标,支持多个（x,y,x,y,x,y）
        /// </summary>
        public const int UNIT_TRIGGER_PROP_POSITION = 903;
    }
}