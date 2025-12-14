using ETModel.Proto;
using Excel;

namespace GameClass
{
    public static class MistBuffId
    {
        /// <summary>
        /// BOSS水晶
        /// </summary>
        public const int BOSS_KEY = 15;
        /// <summary>
        /// 通缉
        /// </summary>
        public const int BE_WANTED = 36;
        /// <summary>
        /// 待死亡状态Buff
        /// </summary>
        public const int WAITING_DEAD_STATE = 70;
    }

    public class Buff
    {
        public int BuffId => BuffConfig.id;
        public int MaxStack => BuffConfig.maxstackcount;
        public bool IsProgressBuff => BuffConfig.isprogressbuff;

        public float CurrentLife;
        public float MaxLife;
        public int Stack;

        /// <summary> 是否在添加buff时添加文字提示 </summary>
        public bool ShowText => BuffConfig.showtext;
        /// <summary> 是否显示在buff栏 </summary>
        public bool ShowInBuffBar => BuffConfig.showinbuffbar;

        public MistBuffConfig BuffConfig { get; private set; }
        /// <summary> 表示buff是否处于暂停倒计时 </summary>
        public bool BuffPause { get; private set; }
        /// <summary> buff生命周期 </summary>
        public float LifePer => CurrentLife / MaxLife;
        /// <summary> buff名称(在字符串表中的ID) </summary>
        public int BuffNameId => BuffConfig.name;
        public bool IsDebuff => BuffConfig.isdebuff;

        /// <summary> buff图标 </summary>
        public string BuffIcon => BuffConfig.bufficon;
        /// <summary> buff描述 </summary>
        public int BuffDes => BuffConfig.buffdescribe;

        public Buff(MistBuffConfig buffConfig, float currentLife, float maxLifeTime, int stack, bool pauseBuff)
        {
            BuffConfig = buffConfig;
            Merge(currentLife, maxLifeTime, stack, pauseBuff);
        }

        public Buff(MistBuffConfig mistBuffConfig, UnitBuffData buffData)
            : this(
                  mistBuffConfig,
                  buffData.RemainLifeTime.NetLong2Float(),
                  buffData.MaxLifeTime.NetLong2Float(),
                  buffData.StackCount,
                  buffData.IsPause)
        {
        }

        public void Merge(float lifeTime, float maxLife, int stack, bool buffPause)
        {
            CurrentLife = lifeTime;
            MaxLife = maxLife;
            Stack = stack;
            BuffPause = buffPause;
        }

        internal void Merge(UnitBuffData buffData)
        {
            Merge(
                buffData.RemainLifeTime.NetLong2Float(),
                buffData.MaxLifeTime.NetLong2Float(),
                buffData.StackCount,
                buffData.IsPause);
        }
    }
}
