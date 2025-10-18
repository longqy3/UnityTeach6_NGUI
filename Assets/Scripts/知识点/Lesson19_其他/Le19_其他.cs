using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Le19_其他 : MonoBehaviour
{
    void Start()
    {
        #region 一.NGUI 事件响应,播放音效
        //  插入个PlaySound脚本就行
        #endregion

        #region 二.NGUI控件与键盘键位绑定
        //  Key binding脚本
        #endregion

        #region 三.PC端 tab快捷键切换选中
        // Key Navigation
        #endregion

        #region 四.语言本地化
        //  Localization脚本
        //  1.在Resources下创建一个txt文件  命名必须为Localization
        //  2.配置文件
        //  3.给想要切换文字的Label对象下挂载Localize 关联Key
        //  4.给用于切换语言的下拉列表添加LanguageSelection和Popup List供下拉菜单选择
        #endregion
    }

    void Update()
    {
        
    }
}
