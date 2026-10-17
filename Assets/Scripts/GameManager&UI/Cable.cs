using UnityEngine;
using UnityEngine.U2D;

public class Cable : MonoBehaviour
{
    public bool isActive = false;
    public SpriteShapeRenderer sprite;
    public Color normalColor;

    private void OnValidate()
    {
        normalColor.a = 0.2f;
        sprite.color = normalColor;
    }

    private void Update()
    {
        Active();
    }

    public void Active() 
    {
        if (isActive && GameManager.Instance.isGhostMode)
        {
            Color spriteColor = sprite.color;
            spriteColor.a = 100f;
            sprite.color = spriteColor;
        }
        else if (!isActive && GameManager.Instance.isGhostMode) 
        {
            Color newColor = sprite.color;
            newColor.a = 0.2f;
            sprite.color = newColor;
        }
        else if (!GameManager.Instance.isGhostMode)
        {
            sprite.color = normalColor;
        }

    }

}
