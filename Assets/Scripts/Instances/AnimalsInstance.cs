using UnityEngine;
using System.Collections;

public class AnimalsInstance : MonoBehaviour
{
    private AnimalData data;
    public AnimalType animalType;
    private SpriteRenderer spriteRenderer;
    private float speed;
    private Vector3 startPosition;
    private Vector3 targetPosition;
    private float moveRadius;
    private bool isPaused = false;
    private Animator animator; 
    private float lastX;
    public LayerMask buildingLayer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>(); 
        startPosition = transform.position;
        
        ChooseNewTarget();
        StartCoroutine(MoveAndPauseRoutine());
        lastX = transform.position.x;
    }

    public void Init(AnimalData _data)
    {
        data = _data;
        ApplyData();
    }

    private void ApplyData()
    {
        gameObject.name = data.animalName;
        speed = data.speed;
        moveRadius = data.moveRadius;
        animalType = data.animalType;
        if (animator != null)
        {
            int animalAnimation = 0;
            switch (animalType)
            {
                case AnimalType.cow:
                    animalAnimation = 0;
                    break;
                case AnimalType.chicken:
                    animalAnimation = (Random.value < 0.1f) ? 3 : 1;
                    break;
                case AnimalType.pig:
                    animalAnimation = 2;
                    break;
            }
            animator.SetInteger("animalAnimation", animalAnimation);
        }
    }

    void Update()
    {
        if (!isPaused)
            MoveRandomly();
        returnSprite();
    }

    private void MoveRandomly()
    {
        float step = speed * Time.deltaTime;
        Vector3 oldPosition = transform.position;
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, step);
        
        returnSprite();
        

        if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            ChooseNewTarget();
        }
    }

    private void returnSprite()
    {
        if (animalType == AnimalType.cow)
        {
            if (transform.position.x > lastX)
                transform.localScale = new Vector3(-10f, 10f, 1f); // Gauche
            else if (transform.position.x < lastX)
                transform.localScale = new Vector3(10f, 10f, 1f); // Droite
        }
        else if (animalType == AnimalType.pig)
        {
            if (transform.position.x > lastX)
                transform.localScale = new Vector3(-10f, 10f, 1f); // Gauche
            else if (transform.position.x < lastX)
                transform.localScale = new Vector3(10f, 10f, 1f); // Droite
        }
        else if (animalType == AnimalType.chicken)
        {
            if (transform.position.x > lastX)
                transform.localScale = new Vector3(-8f, 8f, 1f); // Gauche
            else if (transform.position.x < lastX)
                transform.localScale = new Vector3(8f, 8f, 1f); // Droite
        }
        

        lastX = transform.position.x;
    }

    private void ChooseNewTarget()
    {
        Vector2 randomCircle = Random.insideUnitCircle * moveRadius;
        targetPosition = startPosition + new Vector3(randomCircle.x, randomCircle.y, 0);
    }

    private IEnumerator MoveAndPauseRoutine()
    {
        while (true)
        {
            float moveTime = 5f;
            isPaused = false;
            yield return new WaitForSeconds(moveTime);

            float pauseTime = 5f;
       
            yield return new WaitForSeconds(pauseTime);

            ChooseNewTarget();
        }
    }
}