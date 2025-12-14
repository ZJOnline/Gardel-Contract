using GameClass;
using GPCommon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class OccTileView : MonoBehaviour
{
    [SerializeField]
    GroupBg groupBgDict;
    [SerializeField]
    SpriteRenderer enemyBg;
    [Header("填充顺序为从左上角开始的顺时针6条边")]
    [SerializeField]
    SpriteRenderer[] edges_Self;
    [SerializeField]
    SpriteRenderer[] edges_Friend;
    [SerializeField]
    SpriteRenderer[] edges_Enemy;

    private Dictionary<HexDirectEnum, SpriteRenderer> directEdge_Self = new Dictionary<HexDirectEnum, SpriteRenderer>();
    private Dictionary<HexDirectEnum, SpriteRenderer> directEdge_Friend = new Dictionary<HexDirectEnum, SpriteRenderer>();
    private Dictionary<HexDirectEnum, SpriteRenderer> directEdge_Enemy = new Dictionary<HexDirectEnum, SpriteRenderer>();

    private void Awake()
    {
        _initEdgeDict(directEdge_Self, edges_Self);
        _initEdgeDict(directEdge_Friend, edges_Friend);
        _initEdgeDict(directEdge_Enemy, edges_Enemy);

    }

    private void _initEdgeDict(Dictionary<HexDirectEnum, SpriteRenderer> directEdge, SpriteRenderer[] edges)
    {
        for (int i = 0; i < edges.Length; i++)
        {
            var edge = edges[i];

            switch (i)
            {
                case 0: directEdge.Add(HexDirectEnum.UpLeft, edge); break;
                case 1: directEdge.Add(HexDirectEnum.UpRight, edge); break;
                case 2: directEdge.Add(HexDirectEnum.Right, edge); break;
                case 3: directEdge.Add(HexDirectEnum.DownRight, edge); break;
                case 4: directEdge.Add(HexDirectEnum.DownLeft, edge); break;
                case 5: directEdge.Add(HexDirectEnum.Left, edge); break;
            }
        }
    }

    public void SetEdge(HexDirectEnum directFlag, int state)
    {
        Dictionary<HexDirectEnum, SpriteRenderer> targetEdgeSet = null;
        if (state == 0) targetEdgeSet = directEdge_Self;
        else if (state == 1) targetEdgeSet = directEdge_Friend;
        else targetEdgeSet = directEdge_Enemy;

        edges_Self[0].transform.parent.gameObject.SetActiveEx(state == 0);
        edges_Friend[0].transform.parent.gameObject.SetActiveEx(state == 1);
        edges_Enemy[0].transform.parent.gameObject.SetActiveEx(state == 2);

        SetEdge(targetEdgeSet, HexDirectEnum.UpLeft, directFlag);
        SetEdge(targetEdgeSet, HexDirectEnum.UpRight, directFlag);
        SetEdge(targetEdgeSet, HexDirectEnum.Right, directFlag);
        SetEdge(targetEdgeSet, HexDirectEnum.DownRight, directFlag);
        SetEdge(targetEdgeSet, HexDirectEnum.DownLeft, directFlag);
        SetEdge(targetEdgeSet, HexDirectEnum.Left, directFlag);
    }

    private void SetEdge(Dictionary<HexDirectEnum, SpriteRenderer> directEdge, HexDirectEnum direct, HexDirectEnum flag)
    {
        directEdge[direct].gameObject.SetActive(!flag.HasFlag(direct));
    }

    public void SetEnemyBg(string bgKey)
    {
        if (string.IsNullOrEmpty(bgKey) || !groupBgDict.TryGetValue(bgKey, out Sprite value))
            enemyBg.enabled = false;
        else
        {
            enemyBg.enabled = true;
            enemyBg.sprite = value;
        }
    }

    [Flags]
    public enum HexDirectEnum
    {
        UpLeft = 1,
        UpRight = 2,
        Right = 4,
        DownRight = 8,
        DownLeft = 16,
        Left = 32
    }

    [Serializable]
    public class GroupBg : SerializableDictionary<string, Sprite>
    {

    }
}

