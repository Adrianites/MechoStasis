using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GraphicsManager : MonoBehaviour
{
    public Toggle FullscreenToggle;
    public Toggle VSyncToggle;
    public List<ResItem> resolutions = new List<ResItem>();
    private int currentResIndex;
    public TMP_Text resText;

    public void Start()
    {
        FullscreenToggle.isOn = Screen.fullScreen;

        if(QualitySettings.vSyncCount == 0)
        {
            VSyncToggle.isOn = false;
        }
        else
        {
            VSyncToggle.isOn = true;
        }

        bool foundRes = false;
        for (int i = 0; i < resolutions.Count; i++)
        {
            if (Screen.width == resolutions[i].Horizontal && Screen.height == resolutions[i].Vertical)
            {
                foundRes = true;
                currentResIndex = i;

                UpdateResText();
            }
        }

        if (!foundRes)
        {
            ResItem customRes = new ResItem();
            customRes.Horizontal = Screen.width;
            customRes.Vertical = Screen.height;
            resolutions.Add(customRes);
            currentResIndex = resolutions.Count - 1;

            UpdateResText();
        }
    }

    public void ResLeft()
    {
        currentResIndex--;
        if (currentResIndex < 0)
        {
            currentResIndex = 0;
        }

        UpdateResText();
    }

    public void ResRight()
    {
        currentResIndex++;
        if (currentResIndex > resolutions.Count - 1)
        {
            currentResIndex = resolutions.Count - 1;
        }

        UpdateResText();
    }

    public void UpdateResText()
    {
        resText.text = resolutions[currentResIndex].Horizontal.ToString() + "X" + resolutions[currentResIndex].Vertical.ToString();
    }

    public void ApplyGraphics()
    {
        if (VSyncToggle.isOn)
        {
            QualitySettings.vSyncCount = 1;
        }
        else
        {
            QualitySettings.vSyncCount = 0;
        }

        Screen.SetResolution(resolutions[currentResIndex].Horizontal, resolutions[currentResIndex].Vertical, FullscreenToggle.isOn);
    }
}

[System.Serializable]
public class ResItem
{
    public int Horizontal;
    public int Vertical;
}