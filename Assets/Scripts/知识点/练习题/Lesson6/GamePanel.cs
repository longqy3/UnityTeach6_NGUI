using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePanel : MonoBehaviour
{
    public Tank tank;
    public UIButton butFire;

    public UIToggle togSound;

    public UIButton btnChange;

    public UIButton btnBag;

    public UISprite move;
    void Start()
    {
        butFire.onClick.Add(new EventDelegate(() =>
        {
            tank.Fire();
        }));

        togSound.onChange.Add(new EventDelegate(() =>
        {
            MusicData.isOpenSound = togSound.value;
        }));

        btnChange.onClick.Add(new EventDelegate(() =>
        {

        }));

        btnBag.onClick.Add(new EventDelegate(() =>
        {
            BagPanel.Instance.gameObject.SetActive(true);
        }));

        //  移动
        UIEventListener listener = UIEventListener.Get(move.gameObject);
        //  拖曳移动
        listener.onDrag = (obj, vector) =>
        {
            move.transform.localPosition += new Vector3(vector.x, vector.y, 0);
            if(move.transform.localPosition.magnitude > 130)
            {
                move.transform.localPosition = move.transform.localPosition.normalized * 130;
            }
            tank.Move(move.transform.localPosition.normalized);
        };
        //  拖曳回位
        listener.onDragEnd = (obj) =>
        {
            obj.transform.localPosition = Vector3.zero;
            tank.StopMove();
        };
    }
}
