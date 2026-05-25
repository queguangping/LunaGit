using System.Collections;
using System.Collections.Generic;
using UnityEngine;
/// <summary> 
/// ----------------------1.怪物移动，并设置计时器后反向移动--------------------
/// 怪物轴向控制
/// 怪物移动速度
/// 怪物方向控制
/// 方向时间间隔
/// 计时器
/// 刚体引用为了使刚体进行移动
/// 动画控制组件引用，为了播放动画
/// 使用FixedUpdate优化物理相关的代码
/// 在FixedUpdate判断怪物是水平轴方向移动还是垂直方向移动
/// 在FixedUpdate获取怪物刚体的位置
/// 用布尔值判定true或者flase进行X/Y的位移
/// pos.y+怪物移动速度(speed)*怪物方向控制(direction)*时间间隔(fixedDeltaTime)
/// 拿到pos坐标后给刚体的moveposstion()设置位移
/// 在update()方法把计时器 -=间隔时间(Time.DeltaTime)--相当于每秒-1的效果
/// 在update()方法里面判断一下计时器如果小于0
/// 我们吧方向改变一下direction = -direction后开始反方向移动
/// 在重置一下计时器timer = changTime;
/// 添加设置动画控制
/// 在怪物轴向里面设置animator X的动画和Y的
/// 如果轴向是X那么设置Y的值为0，那么Moster_X的值就是怪物方向的值（direction）
/// 如果轴向是Y那么设置X的值为0，那么Moster_Y的值就是怪物方向的值（direction）
/// ----------------------2.定义一个碰撞检测方法----------------------
/// 碰撞检测方法OnCollisionEnter2D
/// 在方法里面判断一下如果是Luna则打开游戏面板
/// </summary>
public class MonsterController : MonoBehaviour
{
    //怪物轴向控制
    public bool vertical;
    //怪物移动速度
    public int speed = 5;
    //怪物方向控制
    public float direction = 1;
    //方向时间间隔
    public float changTime = 5;
    //计时器
    private float timer;
    //刚体引用
    private Rigidbody2D rigidbody2d;
    //动画控制引用
    private Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        //获取当前脚本挂在的刚体对象，赋值给引用
        rigidbody2d = GetComponent<Rigidbody2D>();
        //获取当前脚本挂在的动画对象，赋值给引用
        animator = GetComponent<Animator>();
        //设置计时时间
        timer = changTime;
    }

    // Update is called once per frame
    void Update()
    {
        // 在update()方法把计时器 -=间隔时间(Time.deltaTime)--相当于每秒-1的效果
        timer -= Time.deltaTime;//相当于每间隔一次time计时器 -1  这样不会导致减的过快影响效果
        // 在update()方法里面判断一下计时器如果小于0
        if (timer < 0)
        {
            // 我们吧方向改变一下direction = -direction后开始反方向移动
            direction = -direction;
            // 在重置一下计时器timer = changTime;
            timer = changTime;
        }


    }
    /// <summary>
    /// 对当前怪物的位置进行修改
    /// 1.拿到当前怪物的位置
    /// 2.判断当前的怪物是垂直轴向还是水平轴向
    /// </summary>
    private void FixedUpdate()
    {
        //1.拿到当前怪物的位置
        Vector3 pos = rigidbody2d.position;
        //2.判断当前的怪物轴向
        if (vertical)
        {
            animator.SetFloat("Moster_X", 0);
            animator.SetFloat("Moster_Y", direction);
            //垂直轴向移动 -- y
            //pos.y+怪物移动速度(speed)*怪物方向控制(direction)*时间间隔(fixedDeltaTime)
            pos.y = pos.y + speed * direction * Time.fixedDeltaTime;
            //给动画控制器的X值
            
        }
        else
        {
            animator.SetFloat("Moster_Y", 0);
            animator.SetFloat("Moster_X", direction);
            //水平轴向移动 -- 
            pos.x = pos.x + speed * direction * Time.fixedDeltaTime;
        }
        //拿到pos坐标后给刚体moveposstion()设置位移
        rigidbody2d.MovePosition(pos);
    }

    /// <summary>
    /// 怪物碰撞检测方法
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        //判断是否碰撞的是Luan
        if (collision.transform.CompareTag("Luna"))
        {
            //打开战斗场景
            GameManager.instanceGm.EnterOrExitBattle();
        }
    }
}
