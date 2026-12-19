using System;
using UnityEngine;

public class CubeAnimation : MonoBehaviour
{

    public Animator anim;
    void LateUpdate()
    {
        Invoke("NpcMove", 1f);
        
    }


    public void NpcMove()
    {
        anim.SetTrigger("Rotate");
    }


    void Update()
    {
        
    }
}
