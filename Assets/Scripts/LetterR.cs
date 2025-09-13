using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LetterR : MonoBehaviour, IClickable
{
    private Material _material;
    private MeshRenderer _meshRenderer;
    public void Onclick()
    {
        Sequence sequence = DOTween.Sequence();

        sequence.Append(_material.DOColor(Color.cyan, 1f));
        sequence.AppendInterval(1f);
        sequence.Append(_material.DOColor(Color.white, 1f));

        sequence.Play();

    }

    // Start is called before the first frame update
    void Start()
    {
        _meshRenderer = GetComponent<MeshRenderer>();
        _material = _meshRenderer.material;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
