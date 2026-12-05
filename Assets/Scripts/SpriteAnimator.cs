using UnityEngine;

public class SpriteAnimator : MonoBehaviour
{
    public Sprite[] idleFrames;
    public Sprite[] walkFrames;
    public float fps = 8f;

    SpriteRenderer sr;
    Rigidbody2D rb;
    float timer;
    int frame;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        rb = GetComponentInParent<Rigidbody2D>();
    }

    void Update()
    {
        Sprite[] frames = idleFrames;
        if(rb != null && Mathf.Abs(rb.linearVelocityX) > 0.1f && walkFrames.Length > 0)
            frames = walkFrames;
        
        if (frames.Length == 0) return;

        timer += Time.deltaTime;
        if (timer>= 1f /fps)
        {
            timer = 0f;
            frame++;
        }
        
        sr.sprite = frames[frame % frames.Length];

    }
}
