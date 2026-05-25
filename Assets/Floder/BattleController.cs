using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using DG.Tweening;
/// <summary>
/// -----------------战斗控制-----------------
/// 1.写一个but点击事件点击触发
/// 2.写一个攻击方法，点击攻击实践后按钮隐藏技能面板并且Luan进行左移
/// 3.移动到怪物跟前1米位置，获取怪物位置，获取角色位置
/// 4.引用DoTeew,使用DoLocalMove方法进行移动
/// </summary>
public class BattleController : MonoBehaviour
{
    //动画控制器
    public Animator animator;
    //怪物位置
    public Transform monsterTrans;
    //角色位置
    public Transform lunaTrans;
    //怪物局部位置
    private Vector3 monster;
    //角色局部位置
    private Vector3 luna;

    //Sprite 控制器
    public SpriteRenderer monsterSpr;
    public SpriteRenderer luanSpr;
    //技能特效对象
    public GameObject skillEffect;
    //回血特效对象
    public GameObject recoverEffect;

    /// <summary>
    /// 最先执行的方法
    /// </summary>
    private void Awake()
    {
        //获取怪物当前局部位置
        monster = monsterTrans.localPosition;
        //获取角色当前局部位置
        luna = lunaTrans.localPosition;
    }

    //攻击方法
    public void Attack()
    {
        //开始线程
        StartCoroutine(StartOrExit(false));
    }
    //打开多线程
    IEnumerator StartOrExit(bool flag)
    {
        //控制技能面板是否显示
        UImanager.instance.ShowSkillPanel(flag);
        //状态为真则向做移动
        animator.SetBool("MoveState", true);
        //向左移动
        animator.SetFloat("MoveValue", -1);
        //让Luna移动到怪物跟前
        //调用回调方法并停止移动
        //调用攻击动画
        lunaTrans.DOLocalMove(monster + new Vector3(2, 0, 0), 0.45f)
            .OnComplete(
                () =>
                {
                    //移动到怪物跟前后播放直立状态
                    animator.SetBool("MoveState", false);
                    animator.SetFloat("MoveValue", 0);
                    //CrossFade可以直接调用攻击动画 CrossFade两个参数 第一个混合树名字，第二个参数代表层级
                    animator.CrossFade("Attack", 0);
                    monsterSpr.DOFade(0.3f, 0.2f).OnComplete(() => { CoverMonsterHp(20); });
                }
            );
        //等待时间是攻击动画时间0.667 + 移动完动画时间0.45f所以是1.167f
        yield return new WaitForSeconds(1.167f);

        animator.SetBool("MoveState", true);
        animator.SetFloat("MoveValue", 0);
        //让luan返回到原来局部位置
        lunaTrans.DOLocalMove(luna, 0.25f).OnComplete(
                () =>
                {
                    //保持ldle状态 
                    animator.SetBool("MoveState", false);
                }
            );
        yield return new WaitForSeconds(1.5f);
        StartCoroutine(MonsterAttack());

    }
    /// <summary>
    /// 
    /// 怪物攻击
    /// </summary>
    /// <returns></returns>
    IEnumerator MonsterAttack()
    {
        //1.让monster移动到luna跟前
        monsterTrans.DOLocalMove(luna - new Vector3(1.5f, 0, 0), 0.25f);
        //2,停顿0.1秒
        yield return new WaitForSeconds(0.1f);
        //3,在让怪物移动到luna位置 这样形成一个冲刺效果
        monsterTrans.DOLocalMove(luna, 0.2f)
            .OnComplete(
                () =>
                {
                    //4.在让怪物回到luna跟前
                    monsterTrans.DOLocalMove(luna - new Vector3(1.5f, 0, 0), 0.25f);
                    //5.播放Luna受到伤害动画
                    animator.CrossFade("Hit", 0);
                    //6.luna收到伤害弱影弱显的效果
                    luanSpr.DOFade(0.3f, 0.2f).OnComplete(() => { luanSpr.DOFade(1, 0.2f); });
                }
             );
        //7.等待0.4秒
        yield return new WaitForSeconds(0.4f);
        //8.让怪物返回到原来局部位置
        monsterTrans.DOLocalMove(monster, 0.25f)
            .OnComplete(
                () =>
                {
                    //9.控制技能面板是否显示
                    UImanager.instance.ShowSkillPanel(true);
                }
             );
    }


    /// <summary>
    /// 防御
    /// </summary>
    /// <returns></returns>
    IEnumerator DefenseLogic()
    {
        //点击防御隐藏面板
        UImanager.instance.ShowSkillPanel(false);
        //1.播放Luna防御动画
        animator.SetBool("Defense", true);
        //2.让monster移动到luna跟前
        monsterTrans.DOLocalMove(luna - new Vector3(1.5f, 0, 0), 0.25f);
        //3,停顿0.5秒
        yield return new WaitForSeconds(0.5f);
       
        //4,在让怪物移动到luna位置 这样形成一个冲刺效果
        monsterTrans.DOLocalMove(luna, 0.2f)
            .OnComplete(
                () =>
                {
                    //5.在让怪物回到luna跟前
                    monsterTrans.DOLocalMove(luna - new Vector3(1.5f, 0, 0), 0.25f);
                    //6.luna受到伤害后,后移1米
                    lunaTrans.DOLocalMove(luna + new Vector3(1, 0, 0), 0.2f).OnComplete(
                       //7.让Luna回到初始位置
                       () => {lunaTrans.DOLocalMove(luna, 0.2f);}
                     );
                    animator.SetBool("Defense", false);

                }
             );
        //7.等待0.4秒
        yield return new WaitForSeconds(0.4f);
        //8.让怪物返回到原来局部位置
        monsterTrans.DOLocalMove(monster, 0.25f)
            .OnComplete(
                () =>
                {
                    //9.控制技能面板是否显示
                    UImanager.instance.ShowSkillPanel(true);
                }
             );
    }

    /// <summary>
    /// 注册到点击事件中去
    /// </summary>
    public void LunaDefense() 
    {
        StartCoroutine(DefenseLogic());
    }
    /// <summary>
    /// 伤害值value
    /// </summary>
    private void CoverMonsterHp(int value)
    {
        monsterSpr.DOFade(1,0.2f);
    }

    /// <summary>
    /// 使用技能
    /// </summary>
    public void useSkills()
    {
        //判断当前蓝量是否足够
        if (!GameManager.instanceGm.isOrUseMp(30))
        {
            Debug.Log("当前蓝量不足");
            return;
        }
        StartCoroutine(skillLogic());
    }
    /// <summary>
    /// 技能释放逻辑
    /// </summary>
    /// <returns></returns>
    IEnumerator skillLogic()
    {
        //1.关闭技能面板
        UImanager.instance.ShowSkillPanel(false);
        //2.播放技能动画
        animator.CrossFade("Skills", 0);
        //3.蓝量消耗设定
        GameManager.instanceGm.LanLiangMp(50);
        //4.等待时间设定
        yield return new WaitForSeconds(0.1f);
        //5.在怪物面前生成使用技能的特效
        //GameObject objEffect = Instantiate(skillEffect,lunaTrans);
        ////rest重置对象到父节点下，才能对应到怪物身上
        //objEffect.transform.localPosition = Vector3.zero;
        //设置等待时间
        yield return new WaitForSeconds(0.4f);
        //8.怪物显现效果
        monsterSpr.DOFade(0.3f, 0.2f).OnComplete(
               //9.扣除怪物血量
               () =>  CoverMonsterHp(40)
            );
        //10.设定等待时间
        yield return new WaitForSeconds(0.4f);
        //11.开启怪物攻击
        StartCoroutine(MonsterAttack());
    }

    /// <summary>
    /// 恢复血量技能
    /// </summary>
    public void useRecoverHP()
    {
        //判断当前蓝量是否足够
        if (!GameManager.instanceGm.isOrUseMp(30))
        {
            return;
        }
        //开启回血协程方法
        StartCoroutine(recoverLogic());
        
    }

    /// <summary>
    /// 回血逻辑
    /// </summary>
    /// <returns></returns>
    IEnumerator recoverLogic()
    {

        //扣除蓝量
        GameManager.instanceGm.LanLiangMp(50);
        //1.关闭技能面板
        UImanager.instance.ShowSkillPanel(false);
        //2.播放回血动画
        animator.CrossFade("RecoverHP", 0);
        //3.生成特效对象到luna人物上
        GameObject recoverObj = Instantiate(recoverEffect, lunaTrans);
        //4.重置局部对象路径
        recoverObj.transform.localPosition = Vector3.zero;
        //回复血量
        GameManager.instanceGm.xueLiangHp(40);
        yield return new WaitForSeconds(0.5f);
        StartCoroutine(MonsterAttack());

    }
}
