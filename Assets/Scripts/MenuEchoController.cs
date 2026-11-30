using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class MenuEchoController : MonoBehaviour
{
    public Camera menuCamera;
    public GameObject echoWavePrefab;
    public MenuStartButton startButton;

    public float echoSpeed = 12f;
    public float maxRadius = 15f;
    public float cooldownTime = 2f;
    public LayerMask echoLayer;

    public float wavePlaneDistance = 10f;

    private float nextEchoTime;
   
   
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
            return;

        Debug.Log("mouse clicked");

        Ray ray = menuCamera.ScreenPointToRay(Input.mousePosition);

        if (startButton != null && startButton.IsInteractable && startButton.WasClicked(ray))
        {
            startButton.StartGame();
            return;
        }

        TryEcho(ray);

    }

    void TryEcho(Ray ray)
    {
        if (Time.time < nextEchoTime)
            return;
        nextEchoTime = Time.time + cooldownTime;
        Vector3 origin = GetWavePosition(ray);
        if (echoWavePrefab != null)
        {
            GameObject echoWave = Instantiate(echoWavePrefab, origin, Quaternion.identity);
            EchoWaveVisual waveVisual = echoWave.GetComponent<EchoWaveVisual>();
            if (waveVisual != null)
            {
                waveVisual.expandSpeed = echoSpeed;
                waveVisual.maxRadius = maxRadius;
            }
        }
        StartCoroutine(ExpandEcho(origin));
    }

    Vector3 GetWavePosition(Ray ray)
    {
        Vector3 planePoint = menuCamera.transform.position + menuCamera.transform.forward * wavePlaneDistance;
        Plane plane = new Plane(-menuCamera.transform.forward, planePoint);

        if(plane.Raycast(ray, out float distance))
            return ray.GetPoint(distance);

        return planePoint;
    }

    IEnumerator ExpandEcho(Vector3 origin)
    {
        float radius = 0f;
        HashSet<EchoTarget> detectedTargets = new HashSet<EchoTarget>();
        while (radius < maxRadius)
        {
            radius = Mathf.Min(radius + echoSpeed * Time.deltaTime, maxRadius);
            Collider[] hits = Physics.OverlapSphere(origin, radius, echoLayer, QueryTriggerInteraction.Collide);
            
            foreach (Collider hit in hits)
            {
                EchoTarget target = hit.GetComponentInParent<EchoTarget>();
                if (target == null)
                    continue;

                if (!detectedTargets.Add(target))
                    continue;

                target.CreateEchoSnapshot();
                
                if (startButton != null && target == startButton.echoTarget)
                {
                    startButton.Reveal();
                }
            }
            yield return null;
        }
    }
}
