using UnityEngine;

public interface IAvatarEffectHandler
{
    Transform GetPoint(int pointID);
    bool IsFashionEffectShow();
    bool IsStatusEffectShow();
}