using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class TrickDisplay : MonoBehaviour
{
    public GameObject arrowPrefab; // El prefab que te dije en el otro archivo
    public Transform container;    // Un HBox (Horizontal Layout Group) donde se pondrán las flechas 
    // Sprites de las flechas
    public Sprite upSprite, downSprite, leftSprite, rightSprite;
    private List<Image> spawnedArrows = new List<Image>();
    public void DisplayPattern(List<TrickManager.TrickInput> pattern)
    {
        foreach (Transform child in container) Destroy(child.gameObject);
        spawnedArrows.Clear();
        foreach (var input in pattern)
        {
            GameObject newArrow = Instantiate(arrowPrefab, container);
            Image arrowImg = newArrow.GetComponent<Image>();
            switch (input)
            {
                case TrickManager.TrickInput.Up: arrowImg.sprite = upSprite; break;
                case TrickManager.TrickInput.Down: arrowImg.sprite = downSprite; break;
                case TrickManager.TrickInput.Left: arrowImg.sprite = leftSprite; break;
                case TrickManager.TrickInput.Right: arrowImg.sprite = rightSprite; break;
            }
            spawnedArrows.Add(arrowImg);
        }
    }
    public void HighlightArrow(int index)
    {
        if (index < spawnedArrows.Count)
        {
            spawnedArrows[index].color = Color.green;
        }
    }
    public void ClearDisplay()
    {
        foreach (Transform child in container) Destroy(child.gameObject);
        spawnedArrows.Clear();
    }
}