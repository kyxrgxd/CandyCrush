using System;
using System.Collections.Generic;
using UnityEngine;

public abstract class AnimatedObject : MonoBehaviour
{
    public SpriteRenderer objectRenderer;
    public List<Sprite> animationFrames;
    public float frameRate = 60f;

    private int currentFrame = 0;
    private float frameTimer = 0f;
    protected bool isAnimating = false;

    protected virtual void Start()
    {
        // Получаем материал
        if (objectRenderer == null)
        {
            Debug.LogError("Object Renderer is not assigned!");
            return;
        }

        animationFrames = new();

        if (animationFrames.Count == 0)
        {
            Debug.LogError("No animation frames assigned!");
            return;
        }
    }

    protected virtual void Update()
    {
        if (!isAnimating || animationFrames.Count == 0) return;

        float framesToAddOrSkip = frameRate * Time.deltaTime;
    
        frameTimer += framesToAddOrSkip;

        if (frameTimer >= 1f)
        {
            int framesPassed = Mathf.FloorToInt(frameTimer);
            frameTimer -= framesPassed;

            currentFrame = (currentFrame + framesPassed) % animationFrames.Count;
            objectRenderer.sprite = animationFrames[currentFrame];
        }
    }
    
    public void LoadAnimationFrames(string folderPath)
    {
        Sprite[] sprites = Resources.LoadAll<Sprite>(folderPath);
        
        Debug.Log($"Loaded {sprites.Length} sprites from folder: {folderPath}");

        if (sprites.Length == 0)
        {
            Debug.LogError($"No sprites found in folder: {folderPath}");
            return;
        }

        Array.Sort(sprites, (a, b) => string.Compare(a.name, b.name));

        animationFrames.Clear();
        animationFrames.AddRange(sprites);
        Debug.Log($"Loaded {animationFrames.Count} frames from {folderPath}");
    }

    public virtual void StartAnimation()
    {
        isAnimating = true;
    }

    public virtual void StopAnimation()
    {
        isAnimating = false;
    }

    public virtual void ResetAnimation()
    {
        currentFrame = 0;
        frameTimer = 0f;

        if (objectRenderer != null && animationFrames.Count > 0)
        {
            objectRenderer.sprite = animationFrames[0];
        }
    }
    
    public void SetAnimationFrame(int frame)
    {
        if (animationFrames.Count == 0) return;

        currentFrame = frame % animationFrames.Count;
        objectRenderer.sprite = animationFrames[currentFrame];
    }
    
    public int GetCurrentFrame()
    {
        return currentFrame;
    }
}