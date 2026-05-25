using JetBrains.Annotations;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TiggerController : MonoBehaviour
{

    public GameObject effectGo;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (GameManager.instanceGm.CurrentHp < GameManager.instanceGm.MaxCurrentHp)
        {
            //吃到血药
            GameManager.instanceGm.ChangeHeath(1);
            //生成特效函数Instantiate
            Instantiate(effectGo, transform.position, Quaternion.identity);
            //销毁物品
            Destroy(gameObject);

        }

    }

    //private void OnTriggerStay2D(Collider2D collision)
    //{

    //}
    //private void OnTriggerExit2D(Collider2D collision)
    //{

    //}
}
