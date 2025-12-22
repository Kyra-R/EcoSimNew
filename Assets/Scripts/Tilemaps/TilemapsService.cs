using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;


public class TilemapsService : MonoBehaviour
{
    public Tilemap tilemap;

     public TileBase rockTileCenter;

     public TileBase rockTileLone;

     public TileBase rockTileCornerNE;
     public TileBase rockTileCornerSE;
     public TileBase rockTileCornerSW;
     public TileBase rockTileCornerNW; //rename according to pattern

                
     public TileBase rockTileEdgeN;
     public TileBase rockTileEdgeS;
     public TileBase rockTileEdgeE;
     public TileBase rockTileEdgeW;

     public TileBase dirtTileCenter;

     public TileBase dryLandTileCenter;

     public TileBase testBiomes;

     public bool biomesOn = true;

    public int radius = 100; // в ячейках
    public float scale = 0.05f;
    public float dirtScale = 0.02f;
    public float threshold = 0.7f; // чем выше — меньше камней

    public int randModifier = 1000;
    public int randModifierDirt = 200;


    //public float innerRadius = 20f;

    public float biomeThreshold = 0.4f;
    public int randBiomeModifier = 1500;

    public float biomeScale = 0.01f;

    public TileBase ChooseBiomeAndTerrain(float warmth, float level){
        int type = 0;
        if(level > threshold){
            type = 0; 
        } 
        else if (level > threshold - 0.1f) //base
        {
            type = 2;
        } 
        else if(level > threshold - 0.4f) //dirt
        {
            type = 3;
        }

        if(warmth > biomeThreshold && type != 0 && biomesOn){
            type--;
        }

        if(type == 0) //switch?
        {
            return rockTileCenter;
        } else
        if(type == 1)
        {
            return dryLandTileCenter; //
        } else
        if(type == 2)
        {
            return null; //do base later
        } else
        if(type == 3)
        {
            return dirtTileCenter;
        }
        return testBiomes;
    }

    public void GeneratePerlinRocks(float worldBorder){
        tilemap.ClearAllTiles();

        if(radius > worldBorder)
        {
            radius = (int)worldBorder;
        }

        for (int x = -radius; x <= radius; x++){
            for (int y = -radius; y <= radius; y++){
                Vector3Int cell = new Vector3Int(x,y,0);
                Vector3 worldPos = tilemap.CellToWorld(cell) + new Vector3(0.5f,0.5f,0); 
                if (worldPos.magnitude > radius) continue; 

                float rockNoise = Mathf.PerlinNoise((x + randModifier)*scale, (y + randModifier)*scale);
                float dirtNoise = Mathf.PerlinNoise((x + randModifierDirt) * dirtScale, (y + randModifierDirt) * dirtScale);
                float combined = rockNoise - 0.25f * dirtNoise;

                float biomeNoise =  Mathf.PerlinNoise((x + randBiomeModifier)*biomeScale, (y + randBiomeModifier)*biomeScale);

                if(ChooseBiomeAndTerrain(biomeNoise, combined) != null){
                    tilemap.SetTile(cell, ChooseBiomeAndTerrain(biomeNoise, combined));
                }
        
        /*  
                //if(biomeNoise <= biomeThreshold){

                    if (combined > threshold) //this part through ChooseBiomeAndTerrain instead!
                    {
                        tilemap.SetTile(cell, rockTileCenter); 
                    } else if (combined > threshold - 0.1f) //orig 0.1f
                    {

                    } else if(combined > threshold - 0.4f)
                    {
                        tilemap.SetTile(cell, dirtTileCenter); //instead do function like ChooseCorrectLandDrynessTile
                    }

                //} else {
                if(biomesOn && biomeNoise > biomeThreshold)
                {
                    tilemap.SetTile(cell, testBiomes);
                }
                //}

            */


                
                // else if (n > threshold - 0.05){
                //    tilemap.SetTile(cell, edgeRockTile);
                //}
            }
        }

        /*for (int x = -radius; x <= radius; x++){
            for (int y = -radius; y <= radius; y++){
                Vector3Int cell = new Vector3Int(x,y,0);
                Vector3 worldPos = tilemap.CellToWorld(cell) + new Vector3(0.5f,0.5f,0); 
                if (worldPos.magnitude > radius) continue; 

                float n = Mathf.PerlinNoise((x + randModifier + 500)*scale, (y + randModifier + 500)*scale);
                if (!IsRock(x, y) && n > threshold){
                    tilemap.SetTile(cell, dirtTileCenter);
                }// else if (n > threshold - 0.05){
                //    tilemap.SetTile(cell, edgeRockTile);
                //}
            }
        }*/
        PolishRockEdges();
        
    }


    bool IsRock(int x, int y){
        TileBase tile = tilemap.GetTile(new Vector3Int(x, y, 0));
        if (tile is SurfaceTile sTile && sTile.type == SurfaceTile.SurfaceType.ROCK){
            return true;
        }
        return false;

    }


   void PolishRockEdges()
    {
        
        for (int x = -radius; x <= radius; x++)
        {
            for (int y = -radius; y <= radius; y++)
            {
                Vector3Int cell = new Vector3Int(x, y, 0);

                
                TileBase current = tilemap.GetTile(cell);
                if (current != rockTileCenter) 
                    continue;

                
                bool hasN  = IsRock(x, y+1);
                bool hasS  = IsRock(x, y-1);
                bool hasE  = IsRock(x+1, y);
                bool hasW  = IsRock(x-1, y);

                bool hasNE = IsRock(x+1, y+1);
                bool hasNW = IsRock(x-1, y+1);
                bool hasSE = IsRock(x+1, y-1);
                bool hasSW = IsRock(x-1, y-1);

                
                TileBase chosen = ChooseRockTile(hasN, hasS, hasE, hasW, hasNE, hasNW, hasSE, hasSW, cell);

                
                tilemap.SetTile(cell, chosen);
            }
        }
    }


    TileBase ChooseRockTile(bool N, bool S, bool E, bool W,
                        bool NE, bool NW, bool SE, bool SW, Vector3Int cell)
    {
          if(!N && !S && !E && !W)
        {
           // Debug.Log("====" + N + S + E + W);
            return rockTileLone;
        } 
        
        if (!N && !E) return ChooseRockVariation(SurfaceTile.PositionType.EdgeNE, cell);
        if (!E && !S) return ChooseRockVariation(SurfaceTile.PositionType.EdgeSE, cell);
        if (!S && !W) return ChooseRockVariation(SurfaceTile.PositionType.EdgeSW, cell);
        if (!W && !N) return ChooseRockVariation(SurfaceTile.PositionType.EdgeNW, cell);

        
        if (!N) return ChooseRockVariation(SurfaceTile.PositionType.EdgeN, cell);
        if (!S) return ChooseRockVariation(SurfaceTile.PositionType.EdgeS, cell);
        if (!E) return ChooseRockVariation(SurfaceTile.PositionType.EdgeE, cell);
        if (!W) return ChooseRockVariation(SurfaceTile.PositionType.EdgeW, cell);

           // Debug.Log("" + N + S + E + W);
        return rockTileCenter;

    }


   /* TileBase ChooseRockVariation(SurfaceTile.PositionType type, Vector3Int cell)
    {
        int rand = Random.Range(0, 4);
        if (type == SurfaceTile.PositionType.EdgeN){
            if(rand == 0){
                return rockTileEdgeN;
            } else if(rand < 2){
                tilemap.SetTransformMatrix(cell, Matrix4x4.Rotate(Quaternion.Euler(0, 0, 90)));
                return rockTileEdgeE;
            } else {
                tilemap.SetTransformMatrix(cell, Matrix4x4.Rotate(Quaternion.Euler(0, 0, 270)));
                return rockTileEdgeW;
            }
        } 

        if (type == SurfaceTile.PositionType.EdgeS){
            if(rand == 0){
                return rockTileEdgeS;
            } else {
                TileBase tempTile = ChooseRockVariation(SurfaceTile.PositionType.EdgeN, cell, 180);
                //tilemap.SetTransformMatrix(cell, Matrix4x4.Rotate(Quaternion.Euler(0, 0, 180)));
                return tempTile;
            }
        } 

        return rockTileCenter;
    } */

    TileBase ChooseRockVariation(SurfaceTile.PositionType type, Vector3Int cell, int baseRotation = 0)
    {
        int rand = Random.Range(0, 4);
        if (type == SurfaceTile.PositionType.EdgeN){
            if(rand == 0){
                tilemap.SetTransformMatrix(cell, Matrix4x4.Rotate(Quaternion.Euler(0, 0, baseRotation)));
                return rockTileEdgeN;
            } else if(rand == 1){
                tilemap.SetTransformMatrix(cell, Matrix4x4.Rotate(Quaternion.Euler(0, 0, 90 + baseRotation)));
                return rockTileEdgeE;
            } else  if(rand == 2){
                tilemap.SetTransformMatrix(cell, Matrix4x4.Rotate(Quaternion.Euler(0, 0, 270 + baseRotation)));
                return rockTileEdgeW;
            } else {
                tilemap.SetTransformMatrix(cell, Matrix4x4.Rotate(Quaternion.Euler(0, 0, 180 + baseRotation)));
                return rockTileEdgeS;
            }
        } 


        if (type == SurfaceTile.PositionType.EdgeNE){
            if(rand == 0){
                tilemap.SetTransformMatrix(cell, Matrix4x4.Rotate(Quaternion.Euler(0, 0, baseRotation)));
                return rockTileCornerNE;
            } else if(rand == 1){
                tilemap.SetTransformMatrix(cell, Matrix4x4.Rotate(Quaternion.Euler(0, 0, 270 + baseRotation)));
                return rockTileCornerNW;
            } else  if(rand == 2){
                tilemap.SetTransformMatrix(cell, Matrix4x4.Rotate(Quaternion.Euler(0, 0, 90 + baseRotation)));
                return rockTileCornerSE;
            } else {
                tilemap.SetTransformMatrix(cell, Matrix4x4.Rotate(Quaternion.Euler(0, 0, 180 + baseRotation)));
                return rockTileCornerSW;
            }
        }

        if (type == SurfaceTile.PositionType.EdgeS){
                TileBase tempTile = ChooseRockVariation(SurfaceTile.PositionType.EdgeN, cell, 180);
                return tempTile;
        }


        if (type == SurfaceTile.PositionType.EdgeW){
                TileBase tempTile = ChooseRockVariation(SurfaceTile.PositionType.EdgeN, cell, 90);
                return tempTile;
        }


        if (type == SurfaceTile.PositionType.EdgeE){
                TileBase tempTile = ChooseRockVariation(SurfaceTile.PositionType.EdgeN, cell, 270);
                return tempTile;
        }

        //--------------------


        if (type == SurfaceTile.PositionType.EdgeNW){
                TileBase tempTile = ChooseRockVariation(SurfaceTile.PositionType.EdgeNE, cell, 90);
                return tempTile;
        }


        if (type == SurfaceTile.PositionType.EdgeSE){
                TileBase tempTile = ChooseRockVariation(SurfaceTile.PositionType.EdgeNE, cell, 270);
                return tempTile;
        }


        if (type == SurfaceTile.PositionType.EdgeSW){
                TileBase tempTile = ChooseRockVariation(SurfaceTile.PositionType.EdgeNE, cell, 180);
                return tempTile;
        }

        return rockTileCenter;
    }

}
