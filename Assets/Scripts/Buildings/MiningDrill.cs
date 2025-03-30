using System.Collections;
using UnityEngine;

public class MiningDrill : Building
{
    private BuildSystem buildSystem;

    public GameObject itemPrefab;
    public GameObject currentItem;

    private Conveyor connectedConveyor;

    public float drillDelay = 4f; // 1 item per 4 seconds

    public AudioClip drillSound;
    private AudioSource audioSource;
    private Camera mainCamera;
    public float maxDistance = 10f;
    public float minVolume = 0.1f;
    public float maxVolume = 1.0f;

    private void Start()
    {
        base.Start();
        LoadAnimationFrames("Animations/MiningDrill");

        SetBuildSystem();

        audioSource = gameObject.AddComponent<AudioSource>();
        if (drillSound != null)
        {
            audioSource.clip = drillSound;
            audioSource.loop = true;
            audioSource.playOnAwake = false;
            audioSource.spatialBlend = 0.0f;
            audioSource.volume = maxVolume;
        }
        else
        {
            Debug.LogError("drillSound не назначен!");
        }

        mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogWarning("Main Camera not found!");
        }

        GameTime.Instance.StartTickCoroutine(this, DrillCycle());
        GameTime.Instance.StartTickCoroutine(this, UpdateVolume());
    }

    private void Update()
    {
        base.Update();
    }

    IEnumerator DrillCycle()
    {
        while (true)
        {
            MiningSpot miningSpot = GetMiningSpotUnderDrill();
            if (miningSpot != null)
            {
                StartAnimation();
                yield return new WaitForSeconds(drillDelay);
                StopAnimation();

                GameObject prefabToMine = miningSpot.GetRandomResource();
                if (prefabToMine != null)
                {
                    currentItem = Instantiate(prefabToMine, transform.position + Vector3.down, Quaternion.identity);
                }

                while (connectedConveyor == null)
                {
                    SetOutputConveyor();
                    yield return null;
                }
                while (!connectedConveyor.AcceptItem(currentItem))
                {
                    yield return null;
                }
                currentItem = null;
            }
            else
            {
                yield return null;
            }
        }
    }

    private MiningSpot GetMiningSpotUnderDrill()
    {
        Vector3 boxSize = new Vector3(2f, 1f, 2f);
        Collider[] hits = Physics.OverlapBox(transform.position, boxSize / 2, Quaternion.identity);
    
        foreach (Collider hit in hits)
        {
            MiningSpot spot = hit.GetComponent<MiningSpot>();
            if (spot != null)
            {
                return spot;
            }
        }
        return null;
    }

    private IEnumerator UpdateVolume()
    {
        while (true)
        {
            yield return new WaitForSeconds(0.05f);
            if (mainCamera != null)
            {
                float distance = Vector3.Distance(transform.position, mainCamera.transform.position);

                float volume = Mathf.Lerp(maxVolume, minVolume, distance / maxDistance);
                volume = Mathf.Clamp(volume, minVolume, maxVolume);

                audioSource.volume = volume;
            }
        }
    }

    private void SetBuildSystem()
    {
        GameObject buildSystem = GameObject.Find("BuildSystem");
        if (buildSystem == null)
        {
            Debug.LogError("BuildSystem not found!");
            return;
        }

        this.buildSystem = buildSystem.GetComponent<BuildSystem>();
        if (this.buildSystem == null)
        {
            Debug.LogError("BuildSystem component not found!");
        }
    }

    private void SetOutputConveyor()
    {
        GameObject outputObject = buildSystem.GetObjectBackward(gameObject, 2);
        if (outputObject == null)
        {
            connectedConveyor = null;
            return;
        }

        Conveyor foundOutputConveyor = outputObject.GetComponentInChildren<Conveyor>();
        if (foundOutputConveyor == null)
        {
            connectedConveyor = null;
            return;
        }

        connectedConveyor = foundOutputConveyor;
    }

    private void PlayDrillSound()
    {
        if (audioSource != null && drillSound != null)
        {
            if (!audioSource.isPlaying)
            {
                audioSource.volume = maxVolume;
                audioSource.Play();
            }
        }
        else
        {
            Debug.LogError("AudioSource or drillSound not found!");
        }
    }

    private void StopDrillSound()
    {
        if (audioSource != null && audioSource.isPlaying)
        {
            audioSource.Stop();
        }
    }

    public override void RotateBuilding()
    {
        transform.Rotate(Vector3.up, 90f);
        SetOutputConveyor();
    }

    public override void DestroyBuilding()
    {
        if (currentItem != null) Destroy(currentItem);
        Destroy(gameObject);
    }
}