using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DisplayMultiScreensManager : MonoBehaviour
{
    [Space]
    [Header("Display Infos")]
    [SerializeField]
    List<DisplayInfo> iDisplayInfos;

    void Awake()
    {
#if (!UNITY_EDITOR)
        for (int i = 0; i < iDisplayInfos.Count; i++)
        {
            Display.displays[i].Activate();
            Screen.SetResolution(iDisplayInfos[i].iWidth, iDisplayInfos[i].iHeight, true);
        }
#endif
    }
}

[Serializable]
public class DisplayInfo
{
    public int iWidth;
    public int iHeight;
}