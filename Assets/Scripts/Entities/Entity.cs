using Unity.IO.LowLevel.Unsafe;
using UnityEngine;

public class Entity : MonoBehaviour
{
    protected Rigidbody2D rb;
    protected SpriteRenderer spriteRenderer;
    protected Entity_FVX entityVfx;

    [Header("System")]
    [SerializeField] protected AudioSource destroySound;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        entityVfx = GetComponent<Entity_FVX>();
    }

    protected virtual void Start()
    {
        
    }


    protected virtual void Update()
    {
        
    }
}
