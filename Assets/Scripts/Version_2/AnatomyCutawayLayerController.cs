using System.Collections.Generic;
using UnityEngine;

public class AnatomyCutawayLayerController : MonoBehaviour
{
    public enum LayerViewMode
    {
        AllThreeCutaway, // Stepped cutaway: Skin (larger hole) -> Muscle (smaller hole) -> Skeleton
        SkinOnly,        // Full Skin visible (no hole)
        MuscleAndNerves, // Skin & Skeleton hidden; full Muscle & Nerves visible
        SkeletonOnly     // Skin & Muscle hidden; Skeleton fully visible
    }

    [Header("Anatomy Layer Root GameObjects")]
    public GameObject skinLayerObject;
    public GameObject muscleAndNervesLayerObject;
    public GameObject skeletonLayerObject;

    [Header("Separate Material Lists (Custom/SkinCutaway_URP)")]
    public List<Material> skinCutawayMaterials = new List<Material>();
    public List<Material> muscleCutawayMaterials = new List<Material>();

    [Header("Stepped Cutaway Settings (All Three Mode)")]
    [Tooltip("Outer hole radius for Skin.")]
    public float skinCutoutRadius = 0.09f;
    [Tooltip("Inner hole radius for Muscle & Nerves (keep smaller than Skin so a ring of muscle shows).")]
    public float muscleCutoutRadius = 0.045f;
    public float cutoutFeather = 0.015f;

    [Header("Muscle & Nerves Standalone Mode")]
    [Tooltip("Leave false so Muscle & Nerves shows solid without exposing the skeleton.")]
    public bool showSkeletonInMuscleMode = false;

    private Transform activeTarget;
    private LayerViewMode currentMode = LayerViewMode.AllThreeCutaway;

    private static readonly int CutoutCenterID = Shader.PropertyToID("_CutoutCenter");
    private static readonly int CutoutRadiusID = Shader.PropertyToID("_CutoutRadius");
    private static readonly int CutoutFeatherID = Shader.PropertyToID("_CutoutFeather");
    private static readonly int CutoutEnabledID = Shader.PropertyToID("_CutoutEnabled");

    void Start()
    {
        ShowAllThreeCutaway();
    }

    void Update()
    {
        if (activeTarget == null) return;

        Vector3 worldPos = activeTarget.position;
        Vector4 center = new Vector4(worldPos.x, worldPos.y, worldPos.z, 1f);

        foreach (Material mat in skinCutawayMaterials)
        {
            if (mat == null) continue;
            mat.SetVector(CutoutCenterID, center);
            mat.SetFloat(CutoutRadiusID, skinCutoutRadius);
            mat.SetFloat(CutoutFeatherID, cutoutFeather);
        }

        foreach (Material mat in muscleCutawayMaterials)
        {
            if (mat == null) continue;
            mat.SetVector(CutoutCenterID, center);
            mat.SetFloat(CutoutRadiusID, muscleCutoutRadius);
            mat.SetFloat(CutoutFeatherID, cutoutFeather);
        }
    }

    public void SetActiveVarmamTarget(Transform target)
    {
        activeTarget = target;
        if (activeTarget == null) return;

        Vector3 worldPos = activeTarget.position;
        Vector4 center = new Vector4(worldPos.x, worldPos.y, worldPos.z, 1f);

        foreach (Material mat in skinCutawayMaterials)
            if (mat != null) mat.SetVector(CutoutCenterID, center);

        foreach (Material mat in muscleCutawayMaterials)
            if (mat != null) mat.SetVector(CutoutCenterID, center);
    }

    // --- UI BUTTON METHODS ---
    public void ShowSkinOnly()
    {
        currentMode = LayerViewMode.SkinOnly;
        SetLayerObjects(skin: true, muscle: false, skeleton: false);
        SetCutawayActive(skinEnabled: false, muscleEnabled: false);
    }

    public void ShowMuscleAndNerves()
    {
        currentMode = LayerViewMode.MuscleAndNerves;
        SetLayerObjects(skin: false, muscle: true, skeleton: showSkeletonInMuscleMode);
        SetCutawayActive(skinEnabled: false, muscleEnabled: showSkeletonInMuscleMode);
    }

    public void ShowSkeletonOnly()
    {
        currentMode = LayerViewMode.SkeletonOnly;
        SetLayerObjects(skin: false, muscle: false, skeleton: true);
        SetCutawayActive(skinEnabled: false, muscleEnabled: false);
    }

    public void ShowAllThreeCutaway()
    {
        currentMode = LayerViewMode.AllThreeCutaway;
        SetLayerObjects(skin: true, muscle: true, skeleton: true);
        SetCutawayActive(skinEnabled: true, muscleEnabled: true);
    }

    private void SetLayerObjects(bool skin, bool muscle, bool skeleton)
    {
        if (skinLayerObject != null) skinLayerObject.SetActive(skin);
        if (muscleAndNervesLayerObject != null) muscleAndNervesLayerObject.SetActive(muscle);
        if (skeletonLayerObject != null) skeletonLayerObject.SetActive(skeleton);
    }

    private void SetCutawayActive(bool skinEnabled, bool muscleEnabled)
    {
        float skinFlag = (skinEnabled && activeTarget != null) ? 1f : 0f;
        float muscleFlag = (muscleEnabled && activeTarget != null) ? 1f : 0f;

        foreach (Material mat in skinCutawayMaterials)
        {
            if (mat == null) continue;
            mat.SetFloat(CutoutEnabledID, skinFlag);
            mat.SetFloat(CutoutRadiusID, skinCutoutRadius);
            mat.SetFloat(CutoutFeatherID, cutoutFeather);
        }

        foreach (Material mat in muscleCutawayMaterials)
        {
            if (mat == null) continue;
            mat.SetFloat(CutoutEnabledID, muscleFlag);
            mat.SetFloat(CutoutRadiusID, muscleCutoutRadius);
            mat.SetFloat(CutoutFeatherID, cutoutFeather);
        }
    }

    void OnDisable()
    {
        foreach (Material mat in skinCutawayMaterials)
            if (mat != null) mat.SetFloat(CutoutEnabledID, 0f);

        foreach (Material mat in muscleCutawayMaterials)
            if (mat != null) mat.SetFloat(CutoutEnabledID, 0f);
    }
}