using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Le18_NGUI中的模型和特效 : MonoBehaviour
{
    void Start()
    {
        //  NGUI中显示3D模型
        //  方法一:
        //  使用UI摄像机渲染3D模型
        //  1.改变NGUI的整体层级为UI层
        //  2.改变主摄像机和NGUI摄像机的渲染层级
        //  3.将想要被UI摄像机渲染的对象层级改为UI层
        //  4.调整模型和UI控件的z轴距离
        //  其实就是放在一起然后改z轴距离
        
        //  方法二:
        //  使用多摄像机渲染 Render Texture

        //  主要是3D模型在UI面板中可以改变显示方式,避免了和面板UI的摄像机只能用正交模式的单调性
    }

    void Update()
    {
        
    }
}
