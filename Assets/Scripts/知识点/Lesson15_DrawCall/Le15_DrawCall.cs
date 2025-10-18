using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Le15_DrawCall : MonoBehaviour
{
    void Start()
    {
        //  字面意思,绘制呼叫
        //  表示CPU通知GPU
        //  一次DrawCall就是 CPU准备好渲染数据通知 GPU渲染的这个过程
        //  因此DrawCall越多越会卡顿,需要降低DrawCall的频率

        //  在UI层面上:小图合成大图,其实也就是图集,同一个图集(但需要考虑层级关系)或没图集就DrawCall一次

        //  通过NGUI Panel上提供的DrawCall查看工具进行查看
        //  注意Label的层级关系
        //  尽量用Sprite展示图片
    }

    void Update()
    {
        
    }
}
