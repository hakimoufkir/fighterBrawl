using System.Collections;
using UnityEngine;

public class Shake : MonoBehaviour
{
    public float duration = .5f, posMagnitude = .1f, rotMagnitude = 5;
    private bool shaking = false;

    public void ShakeCam()
    {
        if (shaking)
            return;
        shaking = true;
        StartCoroutine(Shaking(posMagnitude, rotMagnitude, 0));
    }

    public void ShakeCam(float delay)
    {
        if (shaking)
            return;
        shaking = true;
        StartCoroutine(Shaking(posMagnitude, rotMagnitude, delay));
    }

    public void ShakeCam(float posMag, float rotMag)
    {
        if (shaking)
            return;
        shaking = true;
        StartCoroutine(Shaking(posMag, rotMag, 0));
    }

    private IEnumerator Shaking(float posMag, float rotMag, float delay)
    {
        yield return new WaitForSeconds(delay);
        Vector3 previousPosition = transform.localPosition;
        Vector3 previousRotation = transform.localEulerAngles;
        float startTime = Time.time;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            Vector3 positionOffset = new Vector3(
                Random.Range(-1f, 1f) * posMag,
                Random.Range(-1f, 1f) * posMag,
                Random.Range(-1f, 1f) * posMag);
            Vector3 rotationOffset = new Vector3(
                Random.Range(-1f, 1f) * rotMag,
                Random.Range(-1f, 1f) * rotMag,
                Random.Range(-1f, 1f) * rotMag);

            transform.localPosition = previousPosition + positionOffset;
            transform.localEulerAngles = previousRotation + rotationOffset;
            elapsed = Time.time - startTime;
            yield return null;
        }

        transform.localPosition = previousPosition;
        transform.localEulerAngles = previousRotation;
        shaking = false;
    }
}
