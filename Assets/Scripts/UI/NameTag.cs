// =====================================================================
// NameTag.cs
// ---------------------------------------------------------------------
// The name above a customer's head. Sits on the NameTag object (a small
// world-space canvas) inside a customer prefab.
//   - Shows the Customer's name.
//   - Follows the head, so it stays above them walking and sitting.
//   - Always faces the camera.
// =====================================================================
using TMPro;
using UnityEngine;

public class NameTag : MonoBehaviour
{
    [SerializeField] private Customer customer;
    [SerializeField] private TMP_Text label;
    [Tooltip("Height of the tag above the head bone, in metres.")]
    [SerializeField] private float heightAboveHead = 0.65f;

    private Transform head;
    private Camera view;

    private void Start()
    {
        var animator = customer.GetComponent<Animator>();
        if (animator != null && animator.isHuman) head = animator.GetBoneTransform(HumanBodyBones.Head);
    }

    /// <summary>LateUpdate: runs after the walk / sit animation has moved the head.</summary>
    private void LateUpdate()
    {
        if (label.text != customer.customerName) label.text = customer.customerName;

        if (head != null) transform.position = head.position + Vector3.up * heightAboveHead;

        if (view == null) view = Camera.main;
        if (view != null) transform.rotation = view.transform.rotation;   // flat towards the screen
    }
}
