using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.Tilemaps;

public class ColorSwitch : MonoBehaviour
{
    public int count;


    public GameObject grid;
    public GameObject objects;
    public GameObject palallax;


    public Material BWmaterial;
    public Material ColorMaterial;

    public GameObject effect;
    public GameObject fog;

    public Light2D emvLight;
    public Light2D playerLight;

    private void Start()
    {

    }
    private void Update()
    {

        SwitchColor();
    }

    public void SwitchColor()
    {
        if (count < 5)
        {
            TilemapRenderer[] spriteRenderers = grid.GetComponentsInChildren<TilemapRenderer>();
            SpriteRenderer[] spriteRenderers2 = objects.GetComponentsInChildren<SpriteRenderer>();
            SpriteRenderer[] spriteRenderers3 = palallax.GetComponentsInChildren<SpriteRenderer>();

            foreach (TilemapRenderer renderer in spriteRenderers)
            {
                renderer.material = BWmaterial;
            }

            foreach (SpriteRenderer renderer in spriteRenderers2)
            {
                renderer.material = BWmaterial;
            }

            foreach (SpriteRenderer renderer in spriteRenderers3)
            {
                renderer.material = BWmaterial;
            }


            effect.SetActive(true);
            fog.SetActive(true);
            emvLight.intensity = 0.1f;
            playerLight.intensity = 0.9f;
        }

        if (count >= 5)
        {
            TilemapRenderer[] spriteRenderers = grid.GetComponentsInChildren<TilemapRenderer>();
            SpriteRenderer[] spriteRenderers2 = objects.GetComponentsInChildren<SpriteRenderer>();
            SpriteRenderer[] spriteRenderers3 = palallax.GetComponentsInChildren<SpriteRenderer>();

            foreach (TilemapRenderer renderer in spriteRenderers)
            {
                renderer.material = ColorMaterial;
            }
            foreach (SpriteRenderer renderer in spriteRenderers2)
            {
                renderer.material = ColorMaterial;
            }
            foreach (SpriteRenderer renderer in spriteRenderers3)
            {
                renderer.material = ColorMaterial;
            }
            effect.SetActive(false);
            fog.SetActive(false);
            emvLight.intensity = 1f;
            playerLight.intensity = 0f;
        }
    }

}
