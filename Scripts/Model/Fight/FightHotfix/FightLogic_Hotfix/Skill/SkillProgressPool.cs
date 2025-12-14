using FightLogic_Hotfix.Scripts.Core.Singleton;
using System.Collections.Generic;

namespace FightLogic_Hotfix.Scripts.Skill
{
    public class SkillProgressPool : Singleton<SkillProgressPool>
    {
        private const int InitCount = 1024;
        private const int MaxCount = 2048;
        readonly Stack<SkillProgress> freeObjects;

        public SkillProgressPool()
        {
            freeObjects = new Stack<SkillProgress>(InitCount);
        }

        public SkillProgress GetSkillProgress()
        {
            lock (freeObjects)
            {
                return freeObjects.Count == 0 ? new SkillProgress() : freeObjects.Pop();
            }
        }

        public void Reclaim(SkillProgress sp)
        {
            lock (freeObjects)
            {
                if (freeObjects.Count < MaxCount)
                {
                    freeObjects.Push(sp);
                }
            }
        }
    }
}
