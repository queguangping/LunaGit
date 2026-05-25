using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UImanager : MonoBehaviour
{
    //申明一个单列模式的类
    public static UImanager instance;
    //申明一个HPImg对象
    public Image HPImg;
    //申明一个MPImg对象
    public Image MPImg;
    //HP/MP的原始值宽度
    private float originalSize;
    //当前对象
    public GameObject panelObj;
    //在Start方法开始前执行的方法
    void Awake()
    {
        instance = this;
        //初始宽度
        originalSize = HPImg.rectTransform.rect.width;
        //SetHP(0.3f);
        //SetMP(0.3f);
        //HPImg.fillAmount = 0.4f;
    }

    /// <summary>
    /// 填充血量值
    /// </summary>
    /// <param name="fillPercent"></param>
    public void SetHP(float fillPercent)
    {
        HPImg.rectTransform.SetSizeWithCurrentAnchors( RectTransform.Axis.Horizontal,fillPercent * originalSize);
    }

    /// <summary>
    /// 填充蓝量值
    /// </summary>
    /// <param name="fillPercent"></param>
    public void SetMP(float fillPercent)
    {
        MPImg.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, fillPercent * originalSize);
    }


    /// <summary>
    ///打开或者关闭技能面板
    /// </summary>
    public void ShowSkillPanel(bool flag)
    {
        panelObj.SetActive(flag);
    }
}
