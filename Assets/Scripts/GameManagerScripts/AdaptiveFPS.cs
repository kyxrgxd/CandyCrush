using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AdaptiveFPS : MonoBehaviour
{
    void Start()
    {
        DontDestroyOnLoad(this.gameObject);

        int refreshRate = Screen.currentResolution.refreshRate;
        Application.targetFrameRate = refreshRate;

        Debug.Log($"Установлена частота кадров: {refreshRate} Гц");
    }
}
