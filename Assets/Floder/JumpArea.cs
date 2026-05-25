using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;
using Unity.VisualScripting;
public class JumpArea : MonoBehaviour
{
    public LuanController luanController;
    public Transform JumpPointA;
    public Transform JumpPointB;
    //接收离luna最近的点
    Transform target;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Luna"))
        {
            luanController = collision.transform.GetComponent<LuanController>();
            luanController.JumpStart(true);

            //判断下luna离那个点的距离进
            float disA = Vector3.Distance(collision.transform.position, JumpPointA.position);
            float disB = Vector3.Distance(collision.transform.position, JumpPointB.position);
            //使用三元运算符返回最近的距离点
            target = disA > disB ? JumpPointA : JumpPointB;
            luanController.transform.DOMove(target.position,0.5f).SetEase(Ease.InOutSine).OnComplete(() => { EndJump(luanController); });
            
            //跳跃思路 在父对象跳跃的时候 设置子对象的Y值进行拉申 让跳跃更真实
            //没有子对象暂不做Y值跳跃
            //LuanController luanTran = luanController.transform.GetComponent<LuanController>();
            //////跳跃动作太僵硬使用队列按顺序进行
            //DG.Tweening.Sequence sequence = DOTween.Sequence();
            ////y跳的动作 加入SetEase方法效果前半部分加速后半部分缓慢见降落
            //sequence.Append(luanTran.transform.DOLocalMoveY(0.65f, 0.25f).SetEase(Ease.InOutSine));
            //////y降落的动作
            //sequence.Append(luanTran.transform.DOLocalMoveY(-0.88f, 0.25f).SetEase(Ease.InOutSine));
            ////播放动画序列
            //sequence.Play();

        }
    }

    private void EndJump(LuanController luanController)
    {
        luanController.JumpStart(false);
    }

}
