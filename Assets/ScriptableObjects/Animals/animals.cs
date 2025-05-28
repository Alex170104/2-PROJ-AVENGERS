using UnityEngine;

[CreateAssetMenu(fileName = "NewAnimal", menuName = "Animals/Animal Data")]
public class AnimalData : ScriptableObject
{
    public string animalName;
    public Sprite animalSprite;
    public AnimalType animalType;
    public float speed;
    public float moveRadius ; 
   
}