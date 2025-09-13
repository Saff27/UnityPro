using DG.Tweening;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LetterC : MonoBehaviour, IClickable
{
    private Material _material;
    private MeshRenderer _meshRenderer;
    private Color _opaque;
    private Color _transparent;
    public void Onclick()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(_material.DOColor(_transparent, 1.0f));
        sequence.AppendInterval(1f);
        sequence.Append(_material.DOColor(_opaque, 1.0f));

        sequence.Play();

    }
    private void Awake()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _material = _meshRenderer.material;
        _opaque = _material.color;
        _transparent = _material.color;
        _transparent.a = 0f;
    }

}
