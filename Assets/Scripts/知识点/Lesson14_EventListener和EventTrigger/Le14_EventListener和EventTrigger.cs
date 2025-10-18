using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Le14_EventListener和EventTrigger : MonoBehaviour
{
    void Start()
    {
        //  NGUI自带的添加事件有一定局限性,比如按钮的按住和抬起等的就没有
        //  可以只用Collider去监听事件,方法和参数类型必须要合规
        //  例如OnPress(bool a)   OnHover(bool a)

        //  UIEventListener和UIEventTrigger的区别
        //  1.Listener更适合代码监听,Trigger适合拖拽对象添加监听
        //  2.Listener传入的参数更具体,Trigger就不会传入参数  我们需要在函数中去判断处理逻辑
    }

    void Update()
    {
        
    }
}
