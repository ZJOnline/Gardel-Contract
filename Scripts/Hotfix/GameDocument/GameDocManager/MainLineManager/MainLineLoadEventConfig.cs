using Excel;
using ExcelModelBase;
using GameClass;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace ETHotfix
{
    public abstract class MainLineEffectLoader
    {
        public static float MoveTime = 1f;
        public string EffectName;
        public int PosX;
        public int PosY;
        public UIEffectObject effectObj;
        public bool isFront;
        public bool isMove;
        public int PlayTime;
        public int PlayTime2;
        public int EffectType;
        public int SpinePosX;
        public int SpinePosY;
        public float waitTime;
        public abstract IEnumerator CreateEffect();
        public abstract void ReleaseEffect();
        public abstract IEnumerator ConditonState(int index);

        public abstract void RecoveryState();
    }

    //播放一次
    public class OneEffect : MainLineEffectLoader
    {
        private int NeedPassNodeId;
        private float EffectTime;
        public OneEffect(MainLineCheckPointEvent config)
        {
            EffectName = config.effectname;
            var posParam = config.posxy.Split('|');
            if (posParam.Length == 2)
            {
                int.TryParse(posParam[0], out PosX);
                int.TryParse(posParam[1], out PosY);
            }
            EffectTime = config.effecttime;
            isFront = config.isfront;
            var param = config.parameter.Split('|');
            if (param.Length > 0)
            {
                int.TryParse(param[0], out NeedPassNodeId);
            }
            isMove = config.ismove;
            PlayTime = config.playtime;
            EffectType = config.effecttype;
            var spineParam = config.spinepos.Split('|');
            if (spineParam.Length == 2)
            {
                int.TryParse(spineParam[0], out SpinePosX);
                int.TryParse(spineParam[1], out SpinePosY);
            }
            PlayTime2 = config.playtime2;
        }
        public override IEnumerator CreateEffect()
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
            if (view != null)
            {
                var oldPos = Vector3.zero;
                if (isMove)
                {
                    oldPos = view.Map.MovePos(PosX, PosY);
                    yield return new WaitForSeconds(MainLineEffectLoader.MoveTime);
                }
                if (EffectType == 2)
                {
                    effectObj = view.Map.CreateMapEffect(EffectName, SpinePosX, SpinePosY, isFront);
                }
                else
                {
                    effectObj = view.Map.CreateMapEffect(EffectName, 0, 0, isFront);
                }
                yield return new WaitForSeconds(EffectTime);
                ReleaseEffect();
                if (isMove)
                {
                    //view.Map.MovePos(oldPos.x, oldPos.y);
                    // yield return new WaitForSeconds(MainLineEffectLoader.MoveTime);
                }
            }
        }

        public override void ReleaseEffect()
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
            if (view != null)
            {
                view.Map.ReleaseMapEffect(effectObj);
            }
            effectObj = null;
        }

        public override IEnumerator ConditonState(int index)
        {
            if (GameDocument.Instance.MainLineManager.NewPassNode.Contains(NeedPassNodeId))
            {
                //GameDocument.Instance.MainLineManager.NewPassNode.Remove(NeedPassNodeId);
                var itor = CreateEffect();
                while (itor.MoveNext()) yield return itor.Current;
            }
        }

        public override void RecoveryState()
        {
            //播放一次就完了不恢复
        }

    }
    //2个节点之间存在
    public class ConditonEffect : MainLineEffectLoader
    {
        private int NeedPassNodeId;
        private int EndPassNodeId;
        private string EndName;
        private float EffectTime;
        private string transitionEffect;
        private string Recoveryeffect;
        private float transitionTime;
        public ConditonEffect(MainLineCheckPointEvent config)
        {
            EffectName = config.effectname;
            isFront = config.isfront;
            var posParam = config.posxy.Split('|');
            if (posParam.Length == 2)
            {
                int.TryParse(posParam[0], out PosX);
                int.TryParse(posParam[1], out PosY);
            }
            var param = config.parameter.Split('|');
            if (param.Length > 0)
            {
                int.TryParse(param[0], out NeedPassNodeId);
            }
            if (param.Length > 1)
            {
                int.TryParse(param[1], out EndPassNodeId);
            }
            EndName = config.endname;
            EffectTime = config.effecttime;
            isMove = config.ismove;
            PlayTime = config.playtime;
            EffectType = config.effecttype;
            Recoveryeffect = config.recoveryeffect;
            var spineParam = config.spinepos.Split('|');
            if (spineParam.Length == 2)
            {
                int.TryParse(spineParam[0], out SpinePosX);
                int.TryParse(spineParam[1], out SpinePosY);
            }
            PlayTime2 = config.playtime2;
            transitionEffect = config.transitioneffect;
            transitionTime = config.transitiontime;
        }

        public override IEnumerator CreateEffect()
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
            if (view != null)
            {
                var oldPos = Vector3.zero;
                if (isMove)
                {
                    oldPos = view.Map.MovePos(PosX, PosY);
                    yield return new WaitForSeconds(MainLineEffectLoader.MoveTime);
                }
                if (EffectType == 2)
                {
                    effectObj = view.Map.CreateMapEffect(EffectName, SpinePosX, SpinePosY, isFront);
                }
                else
                {
                    effectObj = view.Map.CreateMapEffect(EffectName, 0, 0, isFront);
                }
                yield return new WaitForSeconds(MainLineEffectLoader.MoveTime);
                //if (isMove)
                //{
                //    view.Map.MovePos(oldPos.x, oldPos.y);
                //    yield return new WaitForSeconds(MainLineEffectLoader.MoveTime);
                //}
                //else
                //{
                //    yield return new WaitForSeconds(MainLineEffectLoader.MoveTime);
                //}
            }
        }

        private IEnumerator MoveEffect()
        {
            if (effectObj != null && EndName.Length > 0)
            {
                var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
                if (view != null)
                {
                    var oldPos = Vector3.zero;
                    if (isMove)
                    {
                        oldPos = view.Map.MovePos(PosX, PosY);
                        yield return new WaitForSeconds(MainLineEffectLoader.MoveTime);
                    }
                    effectObj.Play(EndName);
                    yield return new WaitForSeconds(EffectTime);
                    if (isMove)
                    {
                        view.Map.MovePos(oldPos.x, oldPos.y);
                    }
                    yield return new WaitForSeconds(MainLineEffectLoader.MoveTime);
                }
            }
        }
        public override void ReleaseEffect()
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
            if (view != null)
            {
                view.Map.ReleaseMapEffect(effectObj);
            }
            effectObj = null;
        }
        public override IEnumerator ConditonState(int index)
        {
            if (index == PlayTime && GameDocument.Instance.MainLineManager.NewPassNode.Contains(NeedPassNodeId) && !GameDocument.Instance.MainLineManager.NewPassNode.Contains(EndPassNodeId) ||
                GameDocument.Instance.MainLineManager.NewPassNode.Contains(NeedPassNodeId) && EndPassNodeId == 0)
            {
                //GameDocument.Instance.MainLineManager.NewPassNode.Remove(NeedPassNodeId);
                var itor = CreateEffect();
                while (itor.MoveNext()) yield return itor.Current;
            }
            if (index == PlayTime2 && EndPassNodeId != 0 && GameDocument.Instance.MainLineManager.NewPassNode.Contains(EndPassNodeId))
            {
                //GameDocument.Instance.MainLineManager.NewPassNode.Remove(EndPassNodeId);
                if (effectObj != null && EndName.Length > 0)
                {
                    var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
                    if (view != null)
                    {
                        var oldPos = Vector3.zero;
                        if (isMove)
                        {
                            oldPos = view.Map.MovePos(PosX, PosY);
                            yield return new WaitForSeconds(MainLineEffectLoader.MoveTime);
                        }
                        if (effectObj != null && EffectType == 0)
                        {
                            if (transitionEffect.Length > 0)
                            {
                                effectObj.Play(transitionEffect);
                                yield return new WaitForSeconds(transitionTime);
                            }
                            if (EndName.Length > 0)
                            {
                                Debug.Log(EndName + DateTime.Now);
                                effectObj.Play(EndName);
                            }
                        }
                        else if (effectObj != null && EffectType == 1)
                        {
                            if (effectObj != null)
                            {
                                ReleaseEffect();
                            }
                            if (view != null && effectObj == null)
                            {
                                effectObj = view.Map.CreateMapEffect(EndName, 0, 0, isFront);
                            }
                            yield return new WaitForSeconds(transitionTime);
                        }
                        else if (EffectType == 2)
                        {
                            effectObj.Play(EndName);
                            yield return new WaitForSeconds(transitionTime);
                        }
                        yield return new WaitForSeconds(EffectTime);
                        Debug.Log(DateTime.Now);
                        //if (isMove)
                        //{
                        //    view.Map.MovePos(oldPos.x, oldPos.y);
                        //    yield return new WaitForSeconds(MainLineEffectLoader.MoveTime);
                        //}
                    }

                }

                ReleaseEffect();
            }
        }

        public override void RecoveryState()
        {
            if (GameDocument.Instance.MainLineManager.PassCheckNode.Contains(NeedPassNodeId) && !GameDocument.Instance.MainLineManager.PassCheckNode.Contains(EndPassNodeId) ||
            GameDocument.Instance.MainLineManager.PassCheckNode.Contains(NeedPassNodeId) && EndPassNodeId == 0)
            {
                var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
                if (view != null)
                {
                    if (EffectType == 2)
                        effectObj = view.Map.CreateMapEffect(EffectName, SpinePosX, SpinePosY, isFront);
                    else
                    {
                        effectObj = view.Map.CreateMapEffect(EffectName, 0, 0, isFront);
                        if (!string.IsNullOrEmpty(Recoveryeffect))
                        {
                            effectObj.Play(Recoveryeffect);
                        }
                    }
                }
            }
        }
    }
    //指定通关后切换状态一直在
    public class PermanentEffect : MainLineEffectLoader
    {
        private int NeedPassNodeId;
        private int EndPassNodeId;
        private string EndName;
        private float EffectTime;
        private string transitionEffect;
        private float transitionTime;
        public PermanentEffect(MainLineCheckPointEvent config)
        {
            EffectName = config.effectname;
            isFront = config.isfront;
            var posParam = config.posxy.Split('|');
            if (posParam.Length == 2)
            {
                int.TryParse(posParam[0], out PosX);
                int.TryParse(posParam[1], out PosY);
            }
            var param = config.parameter.Split('|');
            if (param.Length > 0)
            {
                int.TryParse(param[0], out NeedPassNodeId);
            }
            if (param.Length > 1)
            {
                int.TryParse(param[1], out EndPassNodeId);
            }
            EndName = config.endname;
            EffectTime = config.effecttime;
            isMove = config.ismove;
            EffectType = config.effecttype;
            transitionEffect = config.transitioneffect;
            transitionTime = config.transitiontime;
            PlayTime = config.playtime;
            var spineParam = config.spinepos.Split('|');
            if (spineParam.Length == 2)
            {
                int.TryParse(spineParam[0], out SpinePosX);
                int.TryParse(spineParam[1], out SpinePosY);
            }
            PlayTime2 = config.playtime2;
        }
        public override IEnumerator CreateEffect()
        {
            if (EffectName.Length > 0)
            {
                var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
                if (view != null)
                {
                    var oldPos = Vector3.zero;
                    if (isMove)
                    {
                        oldPos = view.Map.MovePos(PosX, PosY);
                        yield return new WaitForSeconds(MainLineEffectLoader.MoveTime);
                    }
                    if (effectObj == null)
                    {
                        if (EffectType == 2)
                        {
                            effectObj = view.Map.CreateMapEffect(EffectName, SpinePosX, SpinePosY, isFront);
                        }
                        else
                        {
                            effectObj = view.Map.CreateMapEffect(EffectName, 0, 0, isFront);
                        }
                    }
                    yield return new WaitForSeconds(EffectTime);
                    //if (isMove)
                    //{
                    //    view.Map.MovePos(oldPos.x, oldPos.y);
                    //    yield return new WaitForSeconds( MainLineEffectLoader.MoveTime);
                    //}
                    //else
                    //{
                    //    yield return new WaitForSeconds(MainLineEffectLoader.MoveTime);
                    //}
                }
            }

        }
        public override void ReleaseEffect()
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
            if (view != null)
            {
                view.Map.ReleaseMapEffect(effectObj);
            }
            effectObj = null;
        }

        private void SwitchEffect()
        {
            if (effectObj != null)
            {
                ReleaseEffect();
            }
            var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
            if (view != null && effectObj == null)
            {
                effectObj = view.Map.CreateMapEffect(EndName, 0, 0, isFront);
            }
        }
        public override IEnumerator ConditonState(int index)
        {
            if (index == PlayTime && GameDocument.Instance.MainLineManager.NewPassNode.Contains(NeedPassNodeId))
            {
                // GameDocument.Instance.MainLineManager.NewPassNode.Remove(NeedPassNodeId);
                var itor = CreateEffect();
                while (itor.MoveNext()) yield return itor.Current;
            }
            if (index == PlayTime2 && GameDocument.Instance.MainLineManager.PassCheckNode.Contains(NeedPassNodeId) &&
                GameDocument.Instance.MainLineManager.NewPassNode.Contains(EndPassNodeId))
            {
                // GameDocument.Instance.MainLineManager.NewPassNode.Remove(EndPassNodeId);
                var oldPos = Vector3.zero;
                var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
                if (isMove)
                {
                    oldPos = view.Map.MovePos(PosX, PosY);
                    yield return new WaitForSeconds(MainLineEffectLoader.MoveTime);
                }
                if (effectObj != null && EffectType == 0)
                {
                    if (transitionEffect.Length > 0)
                    {
                        effectObj.Play(transitionEffect);
                        yield return new WaitForSeconds(transitionTime);
                    }
                    if (EndName.Length > 0)
                    {
                        effectObj.Play(EndName);
                    }
                }
                else if (effectObj != null && EffectType == 1)
                {
                    SwitchEffect();
                }
                else if (EffectType == 2)
                {
                    effectObj.Play(EndName);
                    yield return new WaitForSeconds(transitionTime);
                }
                yield return new WaitForSeconds(EffectTime);
                //if (isMove)
                //{
                //    view.Map.MovePos(oldPos.x, oldPos.y);
                //    yield return new WaitForSeconds(MainLineEffectLoader.MoveTime);
                //}

            }
        }

        public override void RecoveryState()
        {
            if (GameDocument.Instance.MainLineManager.PassCheckNode.Contains(NeedPassNodeId))
            {
                var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
                if (view != null)
                {
                    if (EffectType == 2)
                        effectObj = view.Map.CreateMapEffect(EffectName, SpinePosX, SpinePosY, isFront);
                    else
                    {
                        effectObj = view.Map.CreateMapEffect(EffectName, 0, 0, isFront);
                    }
                }
            }
            if (GameDocument.Instance.MainLineManager.PassCheckNode.Contains(NeedPassNodeId) &&
               GameDocument.Instance.MainLineManager.PassCheckNode.Contains(EndPassNodeId))
            {
                Debug.Log(EndName);
                if (effectObj != null && EffectType == 0)
                {
                    if (EndName.Length != 0)
                        effectObj.Play(EndName);
                    else
                    {
                        Debug.Log("结束动画是空");
                    }
                }
                else if (effectObj != null && EffectType == 1)
                {
                    SwitchEffect();
                }
                else if (EffectType == 2)
                {
                    effectObj.Play(EndName);
                }
            }

        }
    }

    public class ShakerEffect : MainLineEffectLoader
    {
        private int NeedPassNodeId;
        private float EffectTime;

        public ShakerEffect(MainLineCheckPointEvent config)
        {
            var param = config.parameter.Split('|');
            if (param.Length > 0)
            {
                int.TryParse(param[0], out NeedPassNodeId);
            }
            isMove = config.ismove;
            EffectTime = config.effecttime;
            PlayTime = config.playtime;
        }
        public override IEnumerator ConditonState(int index)
        {
            if (PlayTime == index && GameDocument.Instance.MainLineManager.NewPassNode.Contains(NeedPassNodeId))
            {
                // GameDocument.Instance.MainLineManager.NewPassNode.Remove(NeedPassNodeId);
                var itor = CreateEffect();
                while (itor.MoveNext()) yield return itor.Current;
            }

        }

        public override IEnumerator CreateEffect()
        {
            // GameDocument.Instance.UIManager.WindowShaker.Shake(EffectTime, interval, strengthX, strengthY, rotateStrenth, startDumpTime);
            GameDocument.Instance.UIManager.WindowShaker.duration = EffectTime;
            GameDocument.Instance.UIManager.WindowShaker.Shake();
            yield return new WaitForSeconds(EffectTime);
        }

        public override void RecoveryState()
        {

        }

        public override void ReleaseEffect()
        {

        }
    }

    public class ShowImageEffect : MainLineEffectLoader
    {
        private int NeedPassNodeId;
        private float ShowTime;
        private float HideTime;
        public string ImageName;
        public ShowImageEffect(MainLineCheckPointEvent config)
        {
            var param = config.parameter.Split('|');
            if (param.Length > 0)
            {
                int.TryParse(param[0], out NeedPassNodeId);
            }
            isMove = config.ismove;
            ShowTime = config.effecttime;
            HideTime = config.transitiontime;
            PlayTime = config.playtime;
            ImageName = config.effectname;

        }
        public override IEnumerator ConditonState(int index)
        {
            if (PlayTime == index && GameDocument.Instance.MainLineManager.NewPassNode.Contains(NeedPassNodeId))
            {
                // GameDocument.Instance.MainLineManager.NewPassNode.Remove(NeedPassNodeId);
                var itor = CreateEffect();
                while (itor.MoveNext()) yield return itor.Current;
            }
        }

        public override IEnumerator CreateEffect()
        {
            var view = GameDocument.Instance.UIManager.GetUIViewModel<MainLineView>();
            if (view != null)
            {
                view.EffectImage.SetSprite(ImageName);
                view.EffectImage.SetAlpha(0.01f);
                view.EffectImageGo.gameObject.SetActive(true);
                ILDotween.To(() => 0.01f, (value) =>
                         {
                             view.EffectImage.SetAlpha(value);
                         }, 1, ShowTime);
                yield return new WaitForSeconds(ShowTime + 1);
                ILDotween.To(() => 1.0f, (value) =>
                      {
                          view.EffectImage.SetAlpha(value);
                      }, 0.01f, HideTime);

                yield return new WaitForSeconds(HideTime);
                view.EffectImageGo.gameObject.SetActive(false);
            }

        }

        public override void RecoveryState()
        {

        }

        public override void ReleaseEffect()
        {

        }
    }



    public class MainLineLoadEventConfig
    {
        private MultiKeyDictionary<MainLineCheckPointEvent> EventConfig => GameDocument.Instance.ExcelLoader.GetExcelData<MainLineCheckPointEvent>();

        public Dictionary<int, List<MainLineCheckPointEvent>> mapEvents = new Dictionary<int, List<MainLineCheckPointEvent>>();

        public Dictionary<int, List<MainLineEffectLoader>> mapEffects = new Dictionary<int, List<MainLineEffectLoader>>();
        public List<Func<int, IEnumerator>> EffectActions = new List<Func<int, IEnumerator>>();
        public MainLineLoadEventConfig()
        {
            var allMission = GameDocument.Instance.MainLineManager.GetAllChapterMission();
            Dictionary<int, List<MainLineCheckPointEvent>> eventDic = new Dictionary<int, List<MainLineCheckPointEvent>>();
            List<MainLineCheckPointEvent> eventList = EventConfig.ToList();
            foreach (var pointEvent in eventList)
            {
                if (!eventDic.TryGetValue(pointEvent.mapid, out List<MainLineCheckPointEvent> list))
                {
                    list = new List<MainLineCheckPointEvent>();
                    eventDic.Add(pointEvent.mapid, list);
                }
                list.Add(pointEvent);
            }
            foreach (var item in allMission)
            {
                if (eventDic.TryGetValue(item.id, out List<MainLineCheckPointEvent> list))
                {
                    mapEvents[item.id] = list;
                }
            }
            MainlineEventDispatcher.Regist(HotfixEventId.SpecifyMainlineStageClear, SpecifyMainline);
            MainlineEventDispatcher.Regist(HotfixEventId.SpecifyMainlineStageEffect, MainlineEffect);
        }

        public void Init(int iChapterId)
        {
            if (mapEvents.ContainsKey(iChapterId) && !mapEffects.ContainsKey(iChapterId))
            {
                List<MainLineEffectLoader> loads = new List<MainLineEffectLoader>();
                foreach (var item in mapEvents[iChapterId])
                {
                    if (item.effectcondition == 1)
                    {
                        loads.Add(new OneEffect(item));
                    }
                    else if (item.effectcondition == 2)
                    {
                        loads.Add(new ConditonEffect(item));
                    }
                    else if (item.effectcondition == 3)
                    {
                        loads.Add(new PermanentEffect(item));
                    }
                    else if (item.effectcondition == 4)
                    {
                        loads.Add(new ShakerEffect(item));
                    }
                    else if (item.effectcondition == 5)
                    {
                        loads.Add(new ShowImageEffect(item));
                    }

                }
                mapEffects[iChapterId] = loads;
            }
        }
        public void SpecifyMainline(string sParam)
        {
            if (sParam.Length == 1)
            {
                int iChapterId = 0;
                int.TryParse(sParam, out iChapterId);
                if (iChapterId != 0 && mapEffects.ContainsKey(iChapterId))
                {
                    //int NodeId = 0;
                    //int.TryParse(param[1], out NodeId);
                    var effects = mapEffects[iChapterId];
                    foreach (var item in effects)
                    {
                        //if (NodeId != 0 && item is OneEffect)
                        //{
                        //    (item as OneEffect).Conditon(NodeId);
                        //}
                        //else
                        //{
                        //item.ConditonState();
                        //}
                        //else if (NodeId != 0 && item is ConditonEffect)
                        //{
                        //    (item as ConditonEffect).Conditon();
                        //}
                        //else if (NodeId != 0 && item is PermanentEffect)
                        //{
                        //    (item as PermanentEffect).Conditon();
                        //}
                    }
                }
            }
        }
        public void MainlineEffect(string sParam)
        {
            // if (sParam.Length == 3)
            {
                var iParam = sParam.Split('|');
                int iChapterId = 0;
                int.TryParse(iParam[0], out iChapterId);
                int index = -1;
                int.TryParse(iParam[1], out index);
                if (iChapterId != 0 && index != -1 && mapEffects.ContainsKey(iChapterId))
                {
                    var effects = mapEffects[iChapterId];
                    EffectActions.Clear();
                    var CurEffect = effects.Where(s => s.PlayTime == index || s.PlayTime2 == index);
                    foreach (var item in CurEffect)
                    {
                        EffectActions.Add(item.ConditonState);
                    }
                }
            }
        }

        public void LoadConditonEffect(int iChapterId)
        {
            if (iChapterId != 0 && mapEffects.ContainsKey(iChapterId))
            {
                var effects = mapEffects[iChapterId];
                foreach (var item in effects)
                {
                    item.RecoveryState();
                }
            }
        }

        public void ReleaseEffect(int iChapterId)
        {
            if (iChapterId != 0 && mapEffects.ContainsKey(iChapterId))
            {
                var effects = mapEffects[iChapterId];
                foreach (var item in effects)
                {
                    //if (item is ConditonEffect)
                    {
                        item.ReleaseEffect();
                    }
                }
            }
        }

    }
}
