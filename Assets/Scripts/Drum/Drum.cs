using System.Collections;
using System.Collections.Generic;
using UnityEditor.ShaderGraph.Drawing.Inspector.PropertyDrawers;
using UnityEngine;
using static Unity.VisualScripting.Member;

public class Drum : MonoBehaviour
{

    public enum Type
    {
        Base, Tom1, Tom2, Snare, Floor,
        HiHat_Closed, HiHat_Open, Crash1, Crash2, Ride
        , None
    }
    public Type nowType;
    public MeshRenderer drumMesh;

    DrumCollision collision;
    Animator ani;
    AudioSource audio;
    AudioSource hihatOpenAudio;
    GameManager manager;
    Animator hihatBottomAni;

    public void Start()
    {
        manager = GameManager.Instance;
        collision = transform.GetComponentInChildren<DrumCollision>();
        ani = transform.GetComponent<Animator>();



        if(ani == null)
        {
            if(nowType == Type.HiHat_Closed)
            {
                hihatBottomAni = transform.GetChild(4).GetComponent<Animator>();    
                ani = transform.GetChild(5).GetComponent<Animator>();   
            }
            else
            {
                ani = GetComponentInChildren<Animator>();
            }
        }
        if(nowType == Drum.Type.HiHat_Closed)
        {
            AudioSource[] audioSources = GetComponents<AudioSource>();
            audio = audioSources[0];
            hihatOpenAudio = audioSources[1];
        }
        else
        {
            audio = GetComponent<AudioSource>();
        }
        collision.onCollision += Hit; 
    }


    public void Update()
    {
        if (nowType == Drum.Type.HiHat_Closed)
        {
            hihatBottomAni.SetBool("isHiHatClosed", manager.drum.isHiHatClosed);
             
        }
    }
    public void Hit()
    {
        HitEffect();
        PlaySound();
        if(nowType == Drum.Type.HiHat_Closed)
        {
            if(manager.drum.isHiHatClosed)
            {
                manager.drum.CheckInput(nowType);
            }
            else
            {
                manager.drum.CheckInput(Drum.Type.HiHat_Open);
            }
        }
        else
        {
            manager.drum.CheckInput(nowType);
        }
    }

    private void HitEffect()
    {
        if (nowType == Drum.Type.HiHat_Closed)
        {
            if (manager.drum.isHiHatClosed)
            {  
                ani.SetTrigger("isHiHat_Closed_Hit");
            }
            else
            {
                ani.SetTrigger("OnHit");
            }
        }
        else
        {
            ani.SetTrigger("OnHit");
        }
    }

    private void PlaySound()
    {
        if (nowType == Drum.Type.HiHat_Closed)
        {
            if (manager.drum.isHiHatClosed)
            {
                audio.Play();
            }
            else
            {
                hihatOpenAudio.Play();
            }
        }
        else
        {
            audio.Play();
        }
    }

    public Vector3 GetMeshWorldPosition()
    {
        if (drumMesh != null)
        {
            return drumMesh.transform.position;
        }
        return transform.position;
    }
}
