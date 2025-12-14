using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

public class NewBeeGuideStepConfig : MonoBehaviour
{
    public List<string> BehaviourJsonStr;
    public string GuideStepJsonStr=string.Empty;
}


[AttributeUsage(AttributeTargets.Field)]
public class EnumLabelAttribute : PropertyAttribute
{
    /// <summary> 枚举名称 </summary>
    public string name;

    public EnumLabelAttribute(string name)
    {
        this.name = name;
    }

}