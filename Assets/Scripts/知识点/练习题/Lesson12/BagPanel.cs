using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BagPanel : MonoBehaviour
{
    private static BagPanel instance;
    public static BagPanel Instance => instance;

    public UIButton closeBtn;
    public UIScrollView sv;

    public BagPanel() { }
    private void Awake()
    {
        instance = this;
    }

    void Start()
    {
        closeBtn.onClick.Add(new EventDelegate(() =>
        {
            gameObject.SetActive(false);
        }));

        for(int i = 0; i < 80; i++)
        {
            GameObject obj = Instantiate(Resources.Load<GameObject>("Item"));
            obj.transform.SetParent(sv.transform, false);
            obj.transform.localPosition = new Vector3(120 * (i%5), 120 * (i/5), 0);
        }

        //  通过sv动态改变滑动条的长度
        sv.UpdateScrollbars();

        gameObject.SetActive(false);
    }

}
