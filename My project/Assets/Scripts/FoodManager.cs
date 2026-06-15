using TMPro;
using UnityEngine;

public class FoodManager : MonoBehaviour
{
    public TextMeshProUGUI foodTitle;
    public TextMeshProUGUI foodDescription;

    public void ShowFoodInfo(
        string title,
        string description
    )
    {
        foodTitle.text = title;
        foodDescription.text = description;
    }
}