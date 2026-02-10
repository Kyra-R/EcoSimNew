using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class PlantVisual : MonoBehaviour
{
    public Sprite normalSprite;
    public Sprite[] biomeSprites; 

    SpriteRenderer sr;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    public void ApplyVisual(SurfaceType surface)
    {
        if (surface == SurfaceType.DIRT)
        {
            sr.sprite = biomeSprites[0];
        } else if (surface == SurfaceType.DRY_LAND){
            sr.sprite = biomeSprites[1];
        }
        else
        {
            sr.sprite = normalSprite;
        }
    }
}
