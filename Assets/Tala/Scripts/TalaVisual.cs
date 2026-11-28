using System;
using System.Collections.Generic;
using UnityEngine;
namespace Tideshift {
public sealed class TalaVisual:MonoBehaviour {
    [Serializable] public struct Frame {public Sprite sprite; public Vector2 offset;public bool sourceFacesLeft; public float groundedOffsetY;}
    public Frame[] frames;
    public TalaPlayer player;
    readonly Dictionary<Sprite,Frame> lookup=new Dictionary<Sprite,Frame>();
    SpriteRenderer sr;
    void Awake(){sr=GetComponent<SpriteRenderer>();foreach(var f in frames)if(f.sprite!=null)lookup[f.sprite]=f;}
    void LateUpdate(){if(sr.sprite==null || !lookup.TryGetValue(sr.sprite,out var f))return;bool flip=f.sourceFacesLeft==player.FacingRight;sr.flipX=flip;transform.localPosition=new Vector3(f.offset.x*(flip?-1:1),(!player.InWater && player.Grounded)?f.groundedOffsetY:f.offset.y,0);}
}
}
