using Scripts;
using Scripts.PRODUCTION_Buildings;
using UnityEngine;

public static class JobFactory
{
    public static IJobBehaviour AttachJobBehaviourToBuilding(BuildingInstance buildingInstance)
    {
        BuildingType type = buildingInstance.building.type;

        if (JobRegistry.JobBehavioursByType.TryGetValue(type, out var jobType))
        {
            if (typeof(MonoBehaviour).IsAssignableFrom(jobType))
            {
                return (IJobBehaviour)buildingInstance.gameObject.AddComponent(jobType);
            }
            else
            {
                Debug.LogError($"Le type {jobType.Name} n'est pas un MonoBehaviour.");
            }
        }
        else
        {
            Debug.LogWarning($"Aucun job défini pour le type de bâtiment {type}");
        }

        return null;
    }
}