using UnityEngine;

public class VisualUtil
{
    private const string SPRITE_FOLDER_PATH = "Assets/Res/UISprite/Fight/";
    private const string SPRITE_SUFFIX = ".png";

    private const string SPRITE_NAME_RING = "ring";
    private const string SPRITE_NAME_CIRCLE = "circle";
    private const string SPRITE_NAME_SQUARE = "square";

    public static SpriteRenderer CreateRing()
    {
        return CreateSprite(SPRITE_NAME_RING);
    }

    public static SpriteRenderer CreateCircle()
    {
        return CreateSprite(SPRITE_NAME_CIRCLE);
    }

    public static SpriteRenderer CreateSquare()
    {
        return CreateSprite(SPRITE_NAME_SQUARE);
    }
    public static SpriteRenderer CreateSprite(string spriteName)
    {
#if UNITY_EDITOR

        GameObject go = new GameObject();
        SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(SPRITE_FOLDER_PATH + spriteName + SPRITE_SUFFIX);
        sr.color = new Color(1, 1, 1, 0.5f);
        return sr;
#else
        return null;
#endif
    }
}
