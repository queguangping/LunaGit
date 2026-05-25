using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary>
/// ----------------------Luan碰到怪物后显示战斗面板----------------------
/// 定义一个进入战斗或者退出战斗的方法 EnterOrExitBattle(bool enter)
/// 定义GameObject obj
/// 设置obj.SetActive(true)把战斗面板打开
/// 把战斗场景显示出来
/// </summary>
public class GameManager : MonoBehaviour
{
    //单列模式
    public static GameManager instanceGm;
    //定义最大生命值
    private int maxCurrentHp;
    //定义当前生命值
    private int currentHp;

    //最大蓝量
    private int maxMp;
    //当前蓝量
    private int currentMp;
    //默认移动速度
    private int moveSleep;
    //设置跑的速度
    private float moveScale;
    //获取y水平输入坐标
    private float horizontal;
    //获取x垂直输入坐标
    private float vertical;
    //定义GameObject
    public GameObject battleGo;

    public int CurrentHp { get => currentHp; set => currentHp = value; }
    public int MaxCurrentHp { get => maxCurrentHp; set => maxCurrentHp = value; }
    public float Horizontal { get => horizontal; set => horizontal = value; }
    public float Vertical { get => vertical; set => vertical = value; }
    public int MoveSleep { get => moveSleep; set => moveSleep = value; }
    public float MoveScale { get => moveScale; set => moveScale = value; }

    private void Awake()
    {
        instanceGm = this;

        maxCurrentHp =  currentHp = 100;
        currentMp = maxMp = 100;
        
    }

    public void ChangeHeath(int amount)
    {
        //限定最小值和最大值
        GameManager.instanceGm.CurrentHp = Mathf.Clamp(GameManager.instanceGm.CurrentHp + amount, 0, GameManager.instanceGm.MaxCurrentHp);
    }

    /// <summary>
    /// 定义进入战斗的方法
    /// enter等于true表示进入战斗场景
    /// </summary>
    /// <param name="enter"></param>
    public void EnterOrExitBattle(bool enter = true)
    {
        battleGo.SetActive(enter);
    }

    /// <summary>
    /// 计算血量
    /// </summary>
    public void xueLiangHp(int hp)
    {
        //当前血量加上参数血量等于现在血量
        currentHp += hp;
        //判断一下当前血量是否大于最大血量
        //如果大于最大血量，就等于最大血量限定
        if (currentHp >= maxCurrentHp)
        {
            currentHp = maxCurrentHp;
        }
        if (currentHp <= 0)
        {
            currentHp = 0;
        }
        //给血量图片填充效果
        UImanager.instance.SetHP((float)currentHp / maxCurrentHp);
    }

    /// <summary>
    /// 计算蓝量
    /// </summary>
    /// <param name="mp"></param>
    public void LanLiangMp(int mp)
    {

        //当前蓝量加上参数蓝量等于现在蓝量
        currentMp -= mp;
        //判断一下当前蓝量是否大于最大蓝量
        //如果大于最大蓝量，就等于最大蓝量限定
        if (currentMp >= maxMp)
        {
            currentMp = maxMp;
        }
        if (currentMp <= 0)
        {
            currentMp = 0;
        }
        //给血量图片填充效果
        UImanager.instance.SetMP((float)currentMp / maxMp);
    }

    /// <summary>
    /// 技能是否可以使用蓝量
    /// </summary>
    /// <param name="isOrUseMp"></param>
    public bool isOrUseMp(int isOrUseMp)
    {
        Debug.Log(currentMp);
        //如果当前蓝量大于输入的值则为true否则为false
        return currentMp >= isOrUseMp;
    }

}
