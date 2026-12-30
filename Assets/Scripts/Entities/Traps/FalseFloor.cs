using Unity.Mathematics;
using Unity.VisualScripting;
using UnityEditor.PackageManager;
using UnityEngine;
using UnityEngine.Tilemaps;

public class FalseFloor : MonoBehaviour
{
    [SerializeField] AudioClip breakingSound;
    [SerializeField] AudioClip[] crackingSounds;
    [SerializeField] float audioDelayForVolumeControl = 0.1f;
    [SerializeField] TemporaryEffect breakEffect;
    [SerializeField] TemporaryEffect crackEffect;
    [SerializeField] SpriteRenderer spriteRenderer;
    [SerializeField] Sprite crackedFloorSprite;
    [SerializeField] Hurtbox hurtbox;
    readonly float crackSFXVolume = 0.2f;
    readonly string playerFeetTag = "Stomp";
    Tilemap colliderTilemap;
    Tilemap nonColliderTilemap;
    float maxDurability;
    float durability = 0.5f;
    bool crumbling = false;

    void Start()
    {
        maxDurability = durability;
        hurtbox.OnDamageTaken += OnHit;
        MapGenerator mapGenerator = FindAnyObjectByType<MapGenerator>();
        if (mapGenerator != null)
        {
            colliderTilemap = FindAnyObjectByType<MapGenerator>().getColliderMap();
            nonColliderTilemap = FindAnyObjectByType<MapGenerator>().getNonColliderMap();
        } else
        {
            StaticAreaManager sam = FindAnyObjectByType<StaticAreaManager>();
            if (sam == null)
            {
                Debug.Log("Error: Every level must have either a MapGenerator or StaticAreaManager.");
                Destroy(gameObject);
            }
            colliderTilemap = sam.colliderTilemap;
            nonColliderTilemap = sam.nonColliderTilemap; 
        }
    }

    void Update()
    {
        if (crumbling)
        {
            if (durability == maxDurability || durability == maxDurability / 1.8f)
            {
                spriteRenderer.sprite = crackedFloorSprite;
                if (AudioManager.instance != null)
                    AudioManager.instance.PlayRandomClipFromAt(crackingSounds, transform, crackSFXVolume);
                else Debug.Log("No AudioManager found");
                Instantiate(crackEffect, transform.position, quaternion.identity);
            }
            durability -= Time.deltaTime;
            // if full or half broken, add cracks and dust effect, crack SFX
            if (durability <= 0.0f)
            {
                crumbling = false;
                Break();
            }
        }
        
    }

    private void OnHit(DamageProperties damageProperties)
    {
        durability -= damageProperties.amount;
        if (durability <= 0.0f)
        {
            crumbling = false;
            Break();
        } else
        {
            spriteRenderer.sprite = crackedFloorSprite;
            if (AudioManager.instance != null)
                AudioManager.instance.PlayRandomClipFromAt(crackingSounds, transform, crackSFXVolume);
            else Debug.Log("No AudioManager found");
            Instantiate(crackEffect, transform.position, quaternion.identity);
        }
        // play effects
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag(playerFeetTag))
        {
            crumbling = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag(playerFeetTag))
        {
            crumbling = false;
        }
    }

    private void Break()
    {
        spriteRenderer.enabled = false;
        Vector3 worldPos = transform.position;
        Vector3Int pos = colliderTilemap.WorldToCell(worldPos);
        Instantiate(breakEffect, transform.position, quaternion.identity);
        if (AudioManager.instance != null)
            AudioManager.instance.PlayAudio(breakingSound, audioDelayForVolumeControl, crackSFXVolume);
        else Debug.Log("No AudioManager found");
        if (colliderTilemap.GetTile(pos))
        {
            DestroyDependantTiles(pos);
            // I guess this 'destroys' the object
            colliderTilemap.SetTile(pos, null);
        }
        
        EventBus.Instance.HandleTileMapChanged();
        //Destroy(gameObject);
    }

    private void DestroyDependantTiles(Vector3Int position)
    {
        // destroy tile above
        if (nonColliderTilemap.GetTile(new Vector3Int(position.x, position.y + 1)))
        {
            nonColliderTilemap.SetTile(new Vector3Int(position.x, position.y + 1), null);
        }
        // destroy tile below if there is a space below it
        if (nonColliderTilemap.GetTile(new Vector3Int(position.x, position.y - 1)) && !colliderTilemap.GetTile(new Vector3Int(position.x, position.y - 2)))
        {
            nonColliderTilemap.SetTile(new Vector3Int(position.x, position.y - 1), null);
        }
    }
}
