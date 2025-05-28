using UnityEngine;
using System.Collections.Generic;

public class AnimalsManager : MonoBehaviour
{
    public List<AnimalData> animalDatas;
    public GameObject animalPrefab;

    public void SpawnAnimalByIndexAtPosition(int index, Vector3 position)
    {
        if (animalDatas.Count == 0 || animalPrefab == null || index < 0 || index >= animalDatas.Count)
            return;

        AnimalData data = animalDatas[index];
        GameObject animalGO = Instantiate(animalPrefab, position, Quaternion.identity);
        if (animalDatas[index].animalType == AnimalType.cow)
        {
            animalGO.transform.localScale = new Vector3(10f, 10f, 1f);
        }
        else if (animalDatas[index].animalType == AnimalType.chicken)
        {
            animalGO.transform.localScale = new Vector3(8f, 8f, 1f);
        }
        else if (animalDatas[index].animalType == AnimalType.pig)
        {
            animalGO.transform.localScale = new Vector3(10f, 10f, 1f);
        }

        AnimalsInstance instance = animalGO.GetComponent<AnimalsInstance>();
        if (instance != null)
        {
            instance.Init(data);
        }
    }
}



