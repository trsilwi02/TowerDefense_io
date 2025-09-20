using UnityEngine;
using UnityEngine.UI;

public class UI : MonoBehaviour
{
    private BuildingManager buildingManager;

    public enum TowerType { Damage, Slow, Magic }
    public TowerType towerType;

    public Color normalColor;
    public Color selectedColor; // Đen xám

    private  TowerType? selectedTower = null;
    private  UI currentlySelectedUI = null;

    private Image buttonImage;

    void Start()
    {
        buildingManager = FindAnyObjectByType<BuildingManager>();
        buttonImage = GetComponent<Image>();
        UpdateColor();
    }

    public void OnButtonClick()
    {
        if (currentlySelectedUI == this)
        {
            // Bỏ chọn
            selectedTower = null;
            currentlySelectedUI = null;
            buildingManager.DontPickBuilding();
        }
        else
        {
            // Chọn tower mới
            selectedTower = towerType;
            currentlySelectedUI?.UpdateColor(); // Reset nút trước đó
            currentlySelectedUI = this;
            PickTower();
        }

        UpdateColor();
    }

    private void PickTower()
    {
        switch (towerType)
        {
            case TowerType.Damage:
                buildingManager.PickDamageTower();
                break;
            case TowerType.Slow:
                buildingManager.PickSlowTower();
                break;
            case TowerType.Magic:
                buildingManager.PickMagicTower();
                break;
        }
    }

    private void UpdateColor()
    {
        bool isSelected = (currentlySelectedUI == this);
        buttonImage.color = isSelected ? selectedColor : normalColor;
    }
}
