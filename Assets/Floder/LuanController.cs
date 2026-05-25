using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.UIElements;

public class LuanController : MonoBehaviour
{
    //申明一个刚体对象
    public Rigidbody2D rigidbody2d;
    //动画组件
    public Animator animator;
    //设定玩家当前方向默认值
    Vector2 lookDirection = new Vector2(0,-1);
    //申明一个Vector接收xy值
    private Vector2 move;
    


    // Start is called before the first frame update
    void Start()
    {
        //获取animation动画控制器
        animator = GetComponent<Animator>();
        //获取刚体碰撞器
        rigidbody2d = GetComponent<Rigidbody2D>();
        //按30针速度开始
        //Application.targetFrameRate = 30;
        //currentHp = maxCurrentHp;
        GameManager.instanceGm.MaxCurrentHp = 5;
    }

    // Update is called once per frame
    void Update()
    {
        //获取y水平输入坐标 GetAxis方法小数值GetAxisRaw的方法没有小数值分别是 1 0 -1
        GameManager.instanceGm.Horizontal = Input.GetAxisRaw("Horizontal");
        //获取x垂直输入坐标
        GameManager.instanceGm.Vertical = Input.GetAxisRaw("Vertical");

        move = new Vector2(GameManager.instanceGm.Horizontal, GameManager.instanceGm.Vertical);

        animator.SetFloat("MoveValue",0);
        //判断玩家有没有控制输入方向，有一方不等于0表示在进行方向控制
        if (!Mathf.Approximately(move.x, 0) || !Mathf.Approximately(move.y,0))
        {
            //给输入的坐标赋值
            lookDirection.Set(move.x,move.y);
            //把控制输入的小数值給标准化
            //输入的值通常是小数点所以需要标准化
            lookDirection.Normalize();
        }
        //动画控制Look_X
        animator.SetFloat("Look_X", lookDirection.x);
        animator.SetFloat("Look_Y", lookDirection.y);
        //判断move是否输入的有值
        if (move.magnitude > 0) 
        {
            if (Input.GetKey(KeyCode.LeftShift))
            {
                GameManager.instanceGm.MoveScale = 2;
                GameManager.instanceGm.MoveSleep = 3;

            }
            else
            {
                GameManager.instanceGm.MoveScale = 1;
                //走的速度
                GameManager.instanceGm.MoveSleep = 1;
            }
        }
        animator.SetFloat("MoveValue", GameManager.instanceGm.MoveScale);
       
    }

    //这个方法可以优化物理相关的代码让他没那么卡
    private void FixedUpdate()
    {
        //拿到transform的xy轴
        Vector2 postion = transform.position;
        //Time.deltaTime 上一针到当前的间隔
        //postion.x = postion.x + moveSleep * horizontal * Time.fixedDeltaTime;
        //postion.y = postion.y + moveSleep * vertical * Time.fixedDeltaTime;
        //上面两句优化后代码
        postion = postion + GameManager.instanceGm.MoveSleep * move * Time.fixedDeltaTime;
        //transform.position = postion;
        //移除碰撞拉扯
        rigidbody2d.MovePosition(postion);
    }

    //攀爬方法
    public void GetClimb(bool climb)
    {
        animator.SetBool("Climb", climb);
    }

    public void JumpStart(bool start)
    {
        animator.SetBool("Jump", start);
        rigidbody2d.simulated = !start;
    }
}
