using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpdateGameObject : MonoBehaviour {

    public void ToggleActive()
    {
        this.gameObject.SetActive(!gameObject.activeSelf);
    }
}
