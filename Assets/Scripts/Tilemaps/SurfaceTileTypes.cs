using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[CreateAssetMenu(fileName = "New Surface Tile", menuName = "Tiles/Surface Tile")]
public class SurfaceTile : Tile
{
    /*public enum SurfaceType
    {
        DIRT,

        DRY_LAND,
        GRASS,
        WATER,
        ROCK,
    }*/


    public enum PositionType
    {
        EdgeN, 
        EdgeNW, EdgeW, EdgeSW, 
        EdgeS, 
        EdgeSE, EdgeE, EdgeNE,
        Center,
        Lone,
    }

    public SurfaceType type = SurfaceType.DIRT;

    public PositionType pos = PositionType.Center;

}
