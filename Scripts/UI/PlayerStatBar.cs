using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;       //调用命名空间 用以创建图片相关

public class PlayerStatBar : MonoBehaviour
{
    public Image healthImage;
    public Image healthDelayImage;
    public Image powerImage;

    private void Update()
    {
        if(healthDelayImage.fillAmount > healthImage.fillAmount)    //血量减少
        {
            healthDelayImage.fillAmount -= Time.deltaTime;          //缓慢变化
        }
    }

    ///<summary>
    ///接收Health的变更百分比
    ///</summary>
    ///<param name="persentage">百分比：Current/Max</param>
    public void OnHealthChange(float persentage)
    {
        healthImage.fillAmount = persentage;        //血量值的FillAmoount(填充总数)赋值给 persentage (百分比)
    }
}
