using UnityEngine;
using UnityEngine.UI;

public class DiapoManager : MonoBehaviour
{
    public GameObject PanelDiapo;
    public GameObject[] slides;
    public Button buttonLeft;
    public Button buttonRight;

    private int currentSlide = 0;

    void Start()
    {
        PanelDiapo.SetActive(false);
        UpdateSlides();

        buttonLeft.onClick.AddListener(PreviousSlide);
        buttonRight.onClick.AddListener(NextSlide);
    }
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            PanelDiapo.SetActive(false);
        }

        
        if (PanelDiapo.activeSelf)
        {
            if (Input.GetKeyDown(KeyCode.RightArrow))
            {
                NextSlide();
            }
            else if (Input.GetKeyDown(KeyCode.LeftArrow))
            {
                PreviousSlide();
            }
        }
    }
    public void ShowDiapo()
    {
        PanelDiapo.SetActive(true);
        currentSlide = 0;
        UpdateSlides();
    }


    void UpdateSlides()
    {
        for (int i = 0; i < slides.Length; i++)
        {
            slides[i].SetActive(i == currentSlide);
        }

        // Désactiver les boutons aux extrémités
        buttonLeft.interactable = currentSlide > 0;
        buttonRight.interactable = currentSlide < slides.Length - 1;
        if (currentSlide == slides.Length - 1)
        {
            PanelDiapo.SetActive(false);
        }
    }

    void NextSlide()
    {
        if (currentSlide < slides.Length - 1)
        {
            currentSlide++;
            UpdateSlides();
        }
    }

    void PreviousSlide()
    {
        if (currentSlide > 0)
        {
            currentSlide--;
            UpdateSlides();
        }
    }
}