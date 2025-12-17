using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ExplosionSpellSpawner : MonoBehaviour
{
    public Transform cameraTransformReference;
    public GameObject spellPrefab;

    public float spellCooldown = 5f;

    public AudioClip explosionSpellClip;
    private float _spellCooldownCounter;

    private void Start()
    {
        _spellCooldownCounter = 0f;
    }

    void Update()
    {
        _spellCooldownCounter -= Time.deltaTime;
        if (_spellCooldownCounter >= 0f)
            return;

        if (Input.GetKeyDown(KeyCode.G))
        {            
            Debug.DrawRay(cameraTransformReference.position, cameraTransformReference.forward * 30f, Color.red);
            if(Physics.Raycast(cameraTransformReference.position,
                cameraTransformReference.forward,
                out RaycastHit hitInfo, 
                Mathf.Infinity,
                LayerMask.GetMask("Ground"))
                )
            {
                Instantiate(spellPrefab, hitInfo.point, Quaternion.identity);
                SoundManager.instance.PlaySFX(explosionSpellClip);
                _spellCooldownCounter = spellCooldown;
            }
        }
    }

    //Getter para utilizar en "ExplosionSpellUICooldown"
    public float CurrentCooldown => _spellCooldownCounter;
}
