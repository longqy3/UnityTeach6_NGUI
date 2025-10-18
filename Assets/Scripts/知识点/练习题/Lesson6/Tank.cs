using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tank : MonoBehaviour
{
    public GameObject bullet;
    public Transform pos;

    private AudioClip clip;

    private bool isMoving = false;
    public float moveSpeed = 5;
    public float rotateSpeed = 5;
    private Vector3 moveDir;
    void Update()
    {
        if(isMoving)
        {
            transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
            transform.rotation = Quaternion.Lerp(transform.rotation, Quaternion.LookRotation(moveDir) , rotateSpeed * Time.deltaTime);
        }
    }

    public void Fire()
    {
        Instantiate(bullet,pos.position,pos.rotation);

        //  拖成预设体了,怪不得
        AudioSource source = gameObject.AddComponent<AudioSource>();
        if (clip == null)
            clip = Resources.Load<AudioClip>("Sound/CannonShoot");
        source.clip = clip;
        //  这个不能省略,不知道为什么明明默认是Player On Awake了
        source.Play();
        source.mute = !MusicData.isOpenSound;
        Destroy(source, 1);
    }

    public void Move(Vector3 dir)
    {
        moveDir.x = dir.x; 
        moveDir.z = dir.y;
        isMoving = true;
    }

    public void StopMove()
    {
        isMoving= false;
    }
}
