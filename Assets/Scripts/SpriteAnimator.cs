using UnityEngine;

public class SpriteAnimator : MonoBehaviour
{
    public Sprite[] idleFrames;
    public Sprite[] walkFrames;
    public float fps = 8f;

    SpriteRenderer sr;
    float lastX;
    float timer;
    int frame;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
    }

    void Start()
    {
        lastX = transform.position.x;
    }

    void Update()
    {
        float moveX = transform.position.x - lastX;
        lastX = transform.position.x;

        Sprite[] frames = idleFrames;
        if (moveX != 0 && walkFrames.Length > 0)
        {
            frames = walkFrames;
            sr.flipX = moveX < 0;
        }

        if (frames.Length == 0) return;

        timer += Time.deltaTime;
        if (timer >= 1f / fps)
        {
            timer = 0f;
            frame++;
        }

        sr.sprite = frames[frame % frames.Length];
    }
}