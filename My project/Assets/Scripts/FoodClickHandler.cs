using UnityEngine;

public class FoodClickHandler : MonoBehaviour
{
    private void OnMouseDown()
    {
        FoodInfo info = GetComponent<FoodInfo>();

        FoodManager manager =
            FindFirstObjectByType<FoodManager>();

        manager.ShowFoodInfo(
            info.foodName,
            info.nutritionInfo
        );
    }
}