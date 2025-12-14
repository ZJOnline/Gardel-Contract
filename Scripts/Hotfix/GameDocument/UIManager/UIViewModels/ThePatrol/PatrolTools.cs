using ETHotfix.GameManager;
using ETHotfix.Proto;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using ETHotfix.PetUtils;
using Excel;

namespace ETHotfix
{
    public static class PatrolTools
    {
        static System.Text.StringBuilder stringBuilder = new System.Text.StringBuilder();
        private static PatrolManager manager { get { return GameDocument.Instance.PatrolManager; } }
        private static StrLib strLib { get { return GameDocument.Instance.StrLib; } }
        public static List<PatrolPoint> patrolPath = new List<PatrolPoint>();
        public static string LoadPatrolMapSprite(PatrolMapEnum type)
        {
            var cfg = GameDocument.Instance.PatrolManager.GetIconByMapType(type);
            if (cfg != null)
            {
                return cfg.icon;
            }
            return string.Empty;
        }
        public static string LoadPatrolMapName(PatrolMapEnum type)
        {
            var cfg = GameDocument.Instance.PatrolManager.GetIconByMapType(type);
            if (cfg != null)
            {
                return GameDocument.Instance.StrLib[cfg.name];
            }
            return string.Empty;
        }

        /// <summary>
        /// 获取buff描述
        /// </summary>
        /// <param name="patroPoints"></param>
        /// <returns></returns>
        public static string LoadBuff(List<int> patrolBuffStatus)
        {
            stringBuilder.Clear();
            string buff;
            for (int i = 0; i < patrolBuffStatus.Count; i++)
            {
                Debug.Log(string.Format("{0}buff--》", patrolBuffStatus[i]));
                buff = SetBuffInfo(patrolBuffStatus[i]);
                stringBuilder.AppendLine(buff);
            }
            return stringBuilder.ToString();
        }
        public static string SetBuffInfo(int buffId)
        {
            Excel.BuffDisplayCfg cfg = GameDocument.Instance.PatrolManager.GetBuffDisplayCfg(buffId);
            return strLib[cfg.desc];
        }
        /// <summary>
        /// 获得周围的点
        /// </summary>
        /// <param name="patroPoint"></param>
        /// <returns></returns>
        public static List<List<PatrolPoint>> MapMove(PatrolPoint patroPoint)
        {
            List<List<PatrolPoint>> patroPoints = new List<List<PatrolPoint>>();
            for (int i = 0; i < manager.PatrolMap.Count; i++)
            {
                for (int j = 0; j < manager.PatrolMap[i].Count; j++)
                {
                    if (manager.PatrolMap[i][j].X == patroPoint.X && manager.PatrolMap[i][j].Y == patroPoint.Y)
                    {

                        if (j < manager.PatrolMap[i].Count - 1)
                        {
                            List<PatrolPoint> points = FindNexthPointPath(manager.PatrolMap[i], j);
                            if (points != null)
                            {
                                patroPoints.Add(points);
                            }
                        }
                        //获取当前点的周围点
                        //if (j != 0 && j < manager.PatrolMap[i].Count - 1)
                        {
                            //patroPoints.Add(manager.PatrolMap[i][j - 1]);                          
                            //patroPoints.Add(manager.PatrolMap[i][j + 1]);
                        }
                        //if (j == 0)
                        //{
                        //    patroPoints.Add(manager.PatrolMap[i][j + 1]);
                        //}
                        //if (j == manager.PatrolMap[i].Count - 1)
                        //{
                        //    patroPoints.Add(manager.PatrolMap[i][j - 1]);
                        //}
                    }
                }
            }
            return patroPoints;
        }
        /// <summary>
        /// 找到下一个事件点的路径(包含起点)
        /// </summary>
        /// <param name="patrolPoints"></param>
        /// <param name="startIndex"></param>
        /// <returns></returns>
        public static List<PatrolPoint> FindNexthPointPath(List<PatrolPoint> patrolPoints, int startIndex)
        {
            if (startIndex >= patrolPoints.Count)
            {
                return null;
            }
            List<PatrolPoint> pathPoints = new List<PatrolPoint>();
            for (int i = startIndex; i < patrolPoints.Count; i++)
            {
                if (i >= patrolPoints.Count)
                    break;
                pathPoints.Add(patrolPoints[i]);
                if ((i != startIndex) && (patrolPoints[i].MapEnum != PatrolMapEnum.Path))
                {
                    break;
                }
            }
            return pathPoints;
        }


        public static List<PatrolPoint> FindPath(PatrolPoint startPoint, PatrolPoint endPoint)
        {
            patrolPath.Clear();
            if (startPoint == null)
            {
                patrolPath.Add(endPoint);
                return patrolPath;
            }
            if (startPoint.Equal(endPoint))
                return patrolPath;

            List<PatrolPoint> patrolPoints = manager.PatrolMap.FirstOrDefault((it) =>
            {
                int count = it.Where((item) => (item.Equal(startPoint) || item.Equal(endPoint))).Count();
                return count == 2;
            });//找到两个点在哪个主枝线里
            if (patrolPoints == null)
            {//不在任意一个主支线上，跨线
                List<PatrolPoint> startPath = manager.PatrolMap.FirstOrDefault((it) => it.FirstOrDefault((item) => (item.Equal(startPoint))) != null); //开始点所在集合
                List<PatrolPoint> endPath = manager.PatrolMap.FirstOrDefault((it) => it.FirstOrDefault((item) => (item.Equal(endPoint))) != null); //结束所在集合
                                                                                                                                                   //开始点所在支线与主线的交点
                PatrolPoint startIntersect = manager.PatrolMap[0] == startPath ? startPoint : startPath[0];//如果在主线上交点即为自己 支线上则为支线的第一个点
                                                                                                           //结束点所在支线与主线的交点
                PatrolPoint endIntersect = manager.PatrolMap[0] == endPath ? endPoint : endPath[0];//如果在主线上交点即为自己 支线上则为支线的第一个点

                int startIntersectIndex = manager.PatrolMap[0].FindIndexEx((it) => it.Equal(startIntersect));
                int endIntersectIndex = manager.PatrolMap[0].FindIndexEx((it) => it.Equal(endIntersect));

                int startMainIndex = Mathf.Min(startIntersectIndex, endIntersectIndex);
                int count = Mathf.Abs(startIntersectIndex - endIntersectIndex) + 1;
                List<PatrolPoint> mainLineList = manager.PatrolMap[0].GetRange(startMainIndex, count);
                if (startIntersectIndex > endIntersectIndex)
                {
                    mainLineList.Reverse();//取出从开始到结束经过的主线点
                }
                List<PatrolPoint> startBranch = null;
                if (manager.PatrolMap[0] != startPath)
                {//取出从开始点到主线的点
                    startBranch = new List<PatrolPoint>();
                    int startPathIndex = startPath.FindIndexEx((it) => it.Equal(startPoint));
                    if (startPathIndex >= 1)
                    {
                        for (int i = startPathIndex; i > 0; i--)//不包含交点，交点已包含在主线中
                        {
                            startBranch.Add(startPath[i]);
                        }
                    }
                }
                List<PatrolPoint> endBranch = null;
                if (manager.PatrolMap[0] != endPath)
                {//取出从主线的点到结束点
                    endBranch = new List<PatrolPoint>();
                    if (endPath.Count > 1)
                    {
                        int endPathIndex = endPath.FindIndexEx((it) => it.Equal(endPoint));
                        endBranch = endPath.GetRange(1, endPathIndex); //不包含交点，交点已包含在主线中
                    }
                }
                if (startBranch != null)
                {
                    AddPatrolList(startBranch);
                }
                AddPatrolList(mainLineList);
                if (endBranch != null)
                    AddPatrolList(endBranch);
            }
            else
            {
                int startIndex = patrolPoints.FindIndexEx((it) => it.Equal(startPoint));
                int endIndex = patrolPoints.FindIndexEx((it) => it.Equal(endPoint));
                int step = endIndex > startIndex ? 1 : -1;
                for (int i = startIndex; endIndex > startIndex ? i <= endIndex : i >= endIndex; i += step)//取出从start到end范围内的点
                {
                    if (!patrolPath.Contains(patrolPoints[i]))
                        patrolPath.Add(patrolPoints[i]);
                }
            }
            return patrolPath;

        }
        private static void AddPatrolList(List<PatrolPoint> startBranch)
        {
            patrolPath.AddRange(startBranch);
            //foreach (var it in startBranch)
            //{
            //    if (patrolPath.Find((point) => point.Equal(it)) == null)
            //        patrolPath.Add(it);
            //}
        }
        public static bool Equal(this PatrolPoint current, PatrolPoint target)
        {
            bool isequal = current.X == target.X && current.Y == target.Y;
            return isequal;
        }
        public static int CompareThis(this PatrolPoint current, PatrolPoint target)
        {
            if (current.X > target.X)
            {
                return -1;
            }
            else if (current.X == target.X)
            {
                if (current.Y > target.Y)
                {
                    return -1;
                }
                else if (current.Y == target.Y)
                {
                    return 0;
                }
            }
            return 1;
        }
    }
    public enum ExploreEventClose
    {
        Close,
        NotClose
    }
}