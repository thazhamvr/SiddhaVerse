using UnityEngine;

public class AnatomyCutawayLayerController : MonoBehaviour
{
    public enum LayerMode { Skin, MusclesAndNerves, Skeleton, AllThreeCutaway }

    [Header("3D Anatomy Layer Groups (100% Opaque Quality)")]
    public GameObject skinLayerObject;
    public GameObject musclesAndNervesObject;
    public GameObject skeletonObject;

    [Header("Skin Cutaway Material & Settings")]
    public Material skinCutawayMaterial;
    [Range(0.05f, 0.40f)]
    public float cutawayRadius = 0.16f;

    [Header("Optional VR Camera Near-Clip Adjustment")]
    public Camera vrMainCamera;
    public float normalNearClip = 0.15f;
    public float inspectionNearClip = 0.05f;

    private Transform currentFocusPoint;
    private LayerMode currentMode = LayerMode.Skin;

    private static readonly int CutoutEnabledID = Shader.PropertyToID("_CutoutEnabled");
    private static readonly int CutoutCenterID = Shader.PropertyToID("_CutoutCenter");
    private static readonly int CutoutRadiusID = Shader.PropertyToID("_CutoutRadius");

    void Start()
    {
        SetSkinMode();
    }

    void Update()
    {
        // Keep the cutaway window locked onto the active Varmam point
        if (currentMode == LayerMode.AllThreeCutaway && skinCutawayMaterial != null && currentFocusPoint != null)
        {
            skinCutawayMaterial.SetVector(CutoutCenterID, currentFocusPoint.position);
        }
    }

    // Called automatically whenever a Varmam point is selected or cycled with Next/Previous
    public void SetActiveVarmamTarget(Transform pointTransform)
    {
        currentFocusPoint = pointTransform;

        if (currentMode == LayerMode.AllThreeCutaway && skinCutawayMaterial != null && currentFocusPoint != null)
        {
            skinCutawayMaterial.SetVector(CutoutCenterID, currentFocusPoint.position);
        }
    }

    // --- 4 BOTTOM BUTTON METHODS ---

    public void SetSkinMode()
    {
        currentMode = LayerMode.Skin;
        SetObjectsActive(skin: true, muscles: false, skeleton: false);
        SetCutawayEnabled(false);
        SetCameraNearClip(normalNearClip);
    }

    public void SetMusclesAndNervesMode()
    {
        currentMode = LayerMode.MusclesAndNerves;
        SetObjectsActive(skin: false, muscles: true, skeleton: false);
        SetCutawayEnabled(false);
        SetCameraNearClip(inspectionNearClip);
    }

    public void SetSkeletonMode()
    {
        currentMode = LayerMode.Skeleton;
        SetObjectsActive(skin: false, muscles: false, skeleton: true);
        SetCutawayEnabled(false);
        SetCameraNearClip(inspectionNearClip);
    }

    public void SetAllThreeCutawayMode()
    {
        currentMode = LayerMode.AllThreeCutaway;
        SetObjectsActive(skin: true, muscles: true, skeleton: true);
        SetCutawayEnabled(true);
        SetCameraNearClip(inspectionNearClip);
    }

    private void SetObjectsActive(bool skin, bool muscles, bool skeleton)
    {
        if (skinLayerObject != null) skinLayerObject.SetActive(skin);
        if (musclesAndNervesObject != null) musclesAndNervesObject.SetActive(muscles);
        if (skeletonObject != null) skeletonObject.SetActive(skeleton);
    }

    private void SetCutawayEnabled(bool enabled)
    {
        if (skinCutawayMaterial == null) return;

        skinCutawayMaterial.SetFloat(CutoutEnabledID, enabled ? 1f : 0f);
        skinCutawayMaterial.SetFloat(CutoutRadiusID, cutawayRadius);

        if (enabled && currentFocusPoint != null)
        {
            skinCutawayMaterial.SetVector(CutoutCenterID, currentFocusPoint.position);
        }
    }

    private void SetCameraNearClip(float clipValue)
    {
        if (vrMainCamera != null)
        {
            vrMainCamera.nearClipPlane = clipValue;
        }
    }
}