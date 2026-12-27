using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class Explosion : MonoBehaviour
{
    [Header("Explosion Properties")]
    [SerializeField] private Vector2Int explosionSize;
    [SerializeField] private List<Vector2Int> ignoreTiles;
    [Header("Camera Shake Properties")]
    [SerializeField] private float shakeAmount;
    [SerializeField] private float shakeDuration;

    private CameraShakeProperties _cameraShakeProperties;
    public CameraShakeProperties CameraShakeProperties => _cameraShakeProperties;
    private Tilemap nonColliderTilemap;
    MapGenerator mapGenerator;
    
    private void Start()
    {
        _cameraShakeProperties = new CameraShakeProperties
        {
            amount = shakeAmount,
            duration = shakeDuration
        };
        mapGenerator = FindAnyObjectByType<MapGenerator>();
        if (mapGenerator != null)
        {
            nonColliderTilemap = FindAnyObjectByType<MapGenerator>().getNonColliderMap();
        } else
        {
            StaticAreaManager sam = FindAnyObjectByType<StaticAreaManager>();
            if (sam == null)
            {
                Debug.Log("Error: Every level must have either a MapGenerator or StaticAreaManager.");
                Destroy(gameObject);
            }
            nonColliderTilemap = sam.nonColliderTilemap; 
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.TryGetComponent<Tilemap>(out Tilemap tilemap))
        {
            for (int x = -explosionSize.x; x <= explosionSize.x; x++)
            {
                for (int y = -explosionSize.y; y <= explosionSize.y; y++)
                {
                    if (ignoreTiles.Contains(new Vector2Int(x, y))) continue;
                    
                    Vector3 worldPos = transform.position;
                    worldPos.x += tilemap.cellSize.x * x;
                    worldPos.y += tilemap.cellSize.y * y;
                    Vector3Int pos = tilemap.WorldToCell(worldPos);
                    if (tilemap.GetTile(pos))
                    {
                        DestroyDependantTiles(pos, tilemap);
                        tilemap.SetTile(pos, null);
                    }
                }
            }
            
            EventBus.Instance.HandleTileMapChanged();
        }
    }

    private void DestroyDependantTiles(Vector3Int position, Tilemap colliderMap)
    {
        // destroy tile above
        Vector3Int above = new(position.x, position.y + 1);
        if ((mapGenerator == null || above != mapGenerator.exitCoords) && nonColliderTilemap.GetTile(above))
        {
            nonColliderTilemap.SetTile(above, null);
        }
        // destroy tile below if there is a space below it
        if (nonColliderTilemap.GetTile(new Vector3Int(position.x, position.y - 1)) && !colliderMap.GetTile(new Vector3Int(position.x, position.y - 2)))
        {
            nonColliderTilemap.SetTile(new Vector3Int(position.x, position.y - 1), null);
        }
    }
}
