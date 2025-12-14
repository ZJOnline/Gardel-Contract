using ETModel;
using GameClass;
using System.Collections.Generic;
using UnityEngine;

public class ShaderManager
{
    #region shader名称
    public static readonly string SHADER_SKELETON_GRAYSCALE = "Spine/Special/Skeleton Grayscale";
    public static readonly string SHADER_SKELETON = "Spine/Skeleton";
    public static readonly string SHADER_SKELETON_TINT = "Spine/Skeleton Tint";
    #endregion

    #region shader keyword
    public static readonly string SHADER_KEYWORD_BRIGHTZ_ON = "_BRIGHTZ_ON";
    #endregion

    #region shader属性
    private static readonly string SHADER_PROPERTY_COLOR = "_Color";
    private static readonly string SHADER_PROPERTY_BRIGHTZ_ON = "_BrightZ_On";
    private static readonly string SHADER_PROPERTY_BRIGHTZ = "_BrightZ";
    #endregion

    #region shader属性ID
    public int SHADER_PROPERTY_ID_COLOR { get; private set; }
    public int SHADER_PROPERTY_ID_BRIGHTZ_ON { get; private set; }
    public int SHADER_PROPERTY_ID_BRIGHTZ { get; private set; }
    #endregion

    private Dictionary<string, Shader> m_kShaderlDic = new Dictionary<string, Shader>();
    private static ShaderManager instance;
    public static ShaderManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = new ShaderManager();
            }
            return instance;
        }
    }

    public ShaderManager()
    {
        var resources = Game.Scene.GetComponent<ResourcesComponent>();
        //Debug.Log(resources);
        if (resources != null)
        {
            resources.LoadBundle(ProjectStringConfig.BUNDLE_NAME_SHADER);
            var abDic = Game.Scene.GetComponent<ResourcesComponent>().GetAssets(ProjectStringConfig.BUNDLE_NAME_SHADER);
            //Debug.Log("shader数量：" + abDic.Count);
            ShaderCallBack(abDic);
        }
    }

    private void ShaderCallBack(Dictionary<string, UnityEngine.Object> abDic)
    {
        foreach (var shd in abDic.Values)
        {
            if (shd is Shader)
            {
                if (!m_kShaderlDic.ContainsKey(shd.name))
                {
                    //Debug.Log(shd.name);
                    m_kShaderlDic[shd.name] = shd as Shader;
                }
            }
            else
            {
                //Debug.LogError(shd.name + "不是Shader");
            }
        }
        SHADER_PROPERTY_ID_COLOR = Shader.PropertyToID(SHADER_PROPERTY_COLOR);
        SHADER_PROPERTY_ID_BRIGHTZ_ON = Shader.PropertyToID(SHADER_PROPERTY_BRIGHTZ_ON);
        SHADER_PROPERTY_ID_BRIGHTZ = Shader.PropertyToID(SHADER_PROPERTY_BRIGHTZ);
    }

    public Shader Find(string shaderName)
    {
        if (Application.isEditor)
        {
            return Shader.Find(shaderName);
        }
        else
        {
            if (m_kShaderlDic.TryGetValue(shaderName, out Shader shader))
            {
                return shader;
            }
            else
            {
                Log.Error("shader缺失：{0}", shaderName);
                return Shader.Find("Legacy Shaders/Diffuse");
            }
        }
    }

    public void RefreshShader(GameObject go)
    {
#if UNITY_EDITOR && !LOAD_ASSET_IN_EDITOR
        var renderers = go.GetComponentsInChildren<Renderer>();
        for (var i = 0; i < renderers.Length; i++)
        {
            for (var j = 0; j < renderers[i].sharedMaterials.Length; j++)
            {
                var mat = renderers[i].sharedMaterials[j];
                if (mat != null)
                {
                    mat.shader = Shader.Find(mat.shader.name);
                }
            }
        }
#endif
    }
}
