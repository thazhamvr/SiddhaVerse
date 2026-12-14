using System.Collections.Generic;
using UnityEngine;

public class AnatomyCutawayLayerController : MonoBehaviour
{
    public enum LayerViewMode
    {
        AllThreeCutaway, // Skin & Muscle remain visible with a spherical cutaway window at the Varmam point
        SkinOnly,        // Full Skin visible (no hole)
        MuscleAndNerves, // Skin hidden; Muscle & Nerves visible (with optional cutaway window)
        SkeletonOnly     // Skin & Muscle hidden; Skeleton fully visible
    }

    [Header("Anatomy Layer Root GameObjects")]
    public GameObject skinLayerObject;
    public GameObject muscleAndNervesLayerObject;
    public GameObject skeletonLayerObject;

    [Header("Materials Using Custom/SkinCutaway_URP")]
    [Tooltip("Assign both the Skin material and Muscle & Nerves material here (both must use Custom/SkinCutaway_URP).")]
    public List<Material> cutawayMaterials = new List<Material>();

    [Header("Spherical Cutaway Settings")]
    public float cutoutRadius = 0.09f;
    public float cutoutFeather = 0.015f;
    [Tooltip("If true, Muscle & Nerves mode also cuts a sphere around the Varmam point so deep points/bones show through.")]
    public bool cutawayInMuscleMode = true;

    private Transform activeTarget;
    private LayerViewMode currentMode = LayerViewMode.AllThreeCutaway;

    private static readonly int CutoutCenterID = Shader.PropertyToID("_CutoutCenter");
    private static readonly int CutoutRadiusID = Shader.PropertyToID("_CutoutRadius");
    private static readonly int CutoutFeatherID = Shader.PropertyToID("_CutoutFeather");
    private static readonly int CutoutEnabledID = Shader.PropertyToID("_CutoutEnabled");

    void Start()
    {
        // Start in All Three mode with the spherical cutaway active
        ShowAllThreeCutaway();
    }

    void Update()
    {
        if (activeTarget == null) return;

        Vector3 worldPos = activeTarget.position;
        foreach (Material mat in cutawayMaterials)
        {
            if (mat == null) continue;
            mat.SetVector(CutoutCenterID, new Vector4(worldPos.x, worldPos.y, worldPos.z, 1f));
            mat.SetFloat(CutoutRadiusID, cutoutRadius);
            mat.SetFloat(CutoutFeatherID, cutoutFeather);
        }
    }

    public void SetActiveVarmamTarget(Transform target)
    {
        activeTarget = target;
        if (activeTarget != null)
        {
            Vector3 worldPos = activeTarget.position;
            foreach (Material mat in cutawayMaterials)
            {
                if (mat == null) continue;
                mat.SetVector(CutoutCenterID, new Vector4(worldPos.x, worldPos.y, worldPos.z, 1f));
            }
        }
    }

    // --- UI BUTTON METHODS ---
    public void ShowSkinOnly()
    {
        currentMode = LayerViewMode.SkinOnly;
        SetLayerObjects(skin: true, muscle: false, skeleton: false);
        SetCutawayActive(false);
    }

    public void ShowMuscleAndNerves()
    {
        currentMode = LayerViewMode.MuscleAndNerves;
        SetLayerObjects(skin: false, muscle: true, skeleton: true);
        SetCutawayActive(cutawayInMuscleMode);
    }

    public void ShowSkeletonOnly()
    {
        currentMode = LayerViewMode.SkeletonOnly;
        SetLayerObjects(skin: false, muscle: false, skeleton: true);
        SetCutawayActive(false);
    }

    public void ShowAllThreeCutaway()
    {
        currentMode = LayerViewMode.AllThreeCutaway;
        SetLayerObjects(skin: true, muscle: true, skeleton: true);
        SetCutawayActive(true);
    }

    private void SetLayerObjects(bool skin, bool muscle, bool skeleton)
    {
        if (skinLayerObject != null) skinLayerObject.SetActive(skin);
        if (muscleAndNervesLayerObject != null) muscleAndNervesLayerObject.SetActive(muscle);
        if (skeletonLayerObject != null) skeletonLayerObject.SetActive(skeleton);
    }

    private void SetCutawayActive(bool enabled)
    {
        float flag = (enabled && activeTarget != null) ? 1f : 0f;
        foreach (Material mat in cutawayMaterials)
        {
            if (mat == null) continue;
            mat.SetFloat(CutoutEnabledID, flag);
            mat.SetFloat(CutoutRadiusID, cutoutRadius);
            mat.SetFloat(CutoutFeatherID, cutoutFeather);
        }
    }

    void OnDisable()
    {
        // Reset material cutout in Editor when exiting Play Mode
        foreach (Material mat in cutawayMaterials)
        {
            if (mat != null) mat.SetFloat(CutoutEnabledID, 0f);
        }
    }
}