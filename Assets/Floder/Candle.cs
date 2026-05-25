using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Candle : MonoBehaviour
{
    public GameObject effectGo;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //生成特效函数Instantiate
        Instantiate(effectGo, transform.position, Quaternion.identity);
        //销毁物品
        Destroy(gameObject);

    }

}
