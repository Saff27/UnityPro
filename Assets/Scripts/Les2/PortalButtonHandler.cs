using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PortalButtonHandler : MonoBehaviour, IClickable
{
    [SerializeField] private GameObject _objectToActivate;
    public void Onclick()
    {
        _objectToActivate.SetActive(true);
    }
}
