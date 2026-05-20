using System.Collections;
using UnityEngine;

public class LocalPlayerManager : MonoBehaviour
{
    private const string SwordPath = "/local player/Motion/B_Pelvis/B_Spine/B_Spine1/B_Spine2/B_R_Clavicle/B_R_UpperArm/B_R_Forearm/B_R_Hand/2Hand-Sword";

    private Animator animator;
    public float showTimer = .3f;
    public float hideTimer = .45f;

    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void Unsheath()
    {
        animator.SetBool("Armed", true);
        StartCoroutine(ShowSword());
    }

    public void Sheath()
    {
        animator.SetBool("Armed", false);
        StartCoroutine(HideSword());
    }

    private IEnumerator ShowSword()
    {
        yield return new WaitForSeconds(showTimer);
        SetSwordVisible(true);
    }


    private IEnumerator HideSword()
    {
        yield return new WaitForSeconds(hideTimer);
        SetSwordVisible(false);
    }

    private static void SetSwordVisible(bool visible)
    {
        GameObject sword = GameObject.Find(SwordPath);
        if (sword == null)
            return;

        MeshRenderer swordRenderer = sword.GetComponent<MeshRenderer>();
        if (swordRenderer != null)
            swordRenderer.enabled = visible;
    }
}
