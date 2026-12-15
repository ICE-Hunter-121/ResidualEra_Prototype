using UnityEngine;

public class DrinkItem : MonoBehaviour
{
    [Header("直饮恢复量")]
    public float drinkAmount = 15f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            if (SurvivalStats.Instance == null)
            {
                Debug.LogError("[直饮] Player 上没挂 SurvivalStats！");
                return;
            }

            Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
            if (Physics.SphereCast(ray, 0.3f, out RaycastHit hit, 2.5f))
            {
                Debug.Log($"[直饮调试] 命中: {hit.collider.name}，距离: {hit.distance:0.0}m");

                if (hit.collider.gameObject == gameObject)
                {
                    if (SurvivalStats.Instance.thirst >= 99f)
                    {
                        Debug.Log("[状态] 现在不渴");
                        return;
                    }
                    SurvivalStats.Instance.Drink(drinkAmount);
                }
                else
                {
                    Debug.Log("[直饮调试] 命中的不是水龙头（可能是墙/地面挡住了）");
                }
            }
            else
            {
                Debug.Log("[直饮调试] 射线没命中任何东西（太远或没对准）");
            }
        }
    }
}
