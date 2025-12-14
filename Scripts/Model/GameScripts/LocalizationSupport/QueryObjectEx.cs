using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class QueryObjectEx : MonoBehaviour, ISerializationCallbackReceiver
{
    [SerializeField]
    public int id;
    [SerializeField]
    public string description;
    [SerializeField]
    private List<int> serContents = new List<int>();//二维数组转换为一维数组存放
    [SerializeField]
    private List<int> contentsSize = new List<int>();//记录每个一维数组的长度

    public List<List<int>> contents = new List<List<int>>();

    /// <summary>
    /// 序列化之前要设置serContents数组，因为该数组为转换后的一维数组，Unity只能序列化一维数组
    /// </summary>
    void ISerializationCallbackReceiver.OnBeforeSerialize()
    {
        //Debug.Log("OnBeforeSerialize");
        //Debug.Log("serContents count:" + serContents.Count);
        //Debug.Log("contentsSize count:" + contentsSize.Count);
        this.serContents.Clear();
        this.contentsSize.Clear();

        foreach (List<int> contentList in this.contents)
        {
            this.contentsSize.Add(contentList.Count);
            foreach (int content in contentList)
            {
                this.serContents.Add(content);
                //Debug.Log("add " + content);
            }
        }

    }

    /// <summary>
    /// 反序列化之后，需要把（在Inspector中）修改过的一维数组转换为二维数组，二维数组供其他模块使用
    /// </summary>
    void ISerializationCallbackReceiver.OnAfterDeserialize()
    {
        //Debug.Log("OnAfterDeserialize");
        this.contents.Clear();

        int index = 0;
        foreach (int count in this.contentsSize)//在设置serContents的时候也要设置contentsSize，不然进不去循环
        {
            //Debug.LogWarning("first loop");
            List<int> newPage = new List<int>();
            for (int i = 0; i < count; i++)
            {
                newPage.Add(this.serContents[index]);
                //Debug.LogWarning("after deserialize +" + this.serContents[index]);
                index++;
            }
            this.contents.Add(newPage);
        }

    }
}
