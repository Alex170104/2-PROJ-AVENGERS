using UnityEngine;
using UnityEngine.UI;

public class ButtonBackgroundChanger : MonoBehaviour
{
    public Sprite nouvelleImage;      // Image temporaire à afficher
    private Sprite imageOriginale;    // Pour stocker l’image d’origine
    public float duree = 0.2f;        // Durée d’affichage de la nouvelle image (en secondes)

    private Image image;

    private void Awake()
    {
        image = GetComponent<Image>();
        if (image != null)
        {
            imageOriginale = image.sprite; // Sauvegarde l’image de base
        }
    }

    public void AppliquerNouvelleImage()
    {
        if (image == null || nouvelleImage == null || imageOriginale == null)
            return;

        image.sprite = nouvelleImage;
        Invoke("RevenirImageOriginale", duree); // Reviens à l’image de base après un petit délai
    }

    private void RevenirImageOriginale()
    {
        image.sprite = imageOriginale;
    }
}