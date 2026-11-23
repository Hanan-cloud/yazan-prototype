
using System;
using System.Collections.Generic;
using UnityEngine;
using DG.Tweening;

[Serializable]
public class ComicImage
{
    [Header("Sprite Renderer")]
    public SpriteRenderer spriteRenderer;
}

[Serializable]
public class ComicPage
{
    [Header("Sprites (Max 10)")]
    public List<ComicImage> images = new List<ComicImage>();

    [Header("Localization")]
    [Min(0)]
    public int numberOfTexts = 1;
}

