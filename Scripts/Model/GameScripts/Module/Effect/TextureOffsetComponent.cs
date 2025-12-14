using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class TextureOffsetComponent : MonoBehaviour
{
    public Vector2 textureTiling;
    public Vector2 textureOffset;

    private Vector2 _preTiling;
    private Vector2 _preOffset;

    private Renderer _renderer;

    void Start()
    {
        _renderer = GetComponent<Renderer>();
        textureTiling = _renderer.material.GetTextureScale("_MainTex");
        textureOffset = _renderer.material.GetTextureOffset("_MainTex");
        _preTiling = textureTiling;
        _preOffset = textureOffset;
    }

    // Update is called once per frame
    void Update()
    {
        if (_preTiling != textureTiling)
        {
            _preTiling = textureTiling;
            _renderer.material.SetTextureScale("_MainTex", textureTiling);
        }
        if (_preOffset != textureOffset)
        {
            _preOffset = textureOffset;
            _renderer.material.SetTextureOffset("_MainTex", textureOffset);
        }
    }
}
