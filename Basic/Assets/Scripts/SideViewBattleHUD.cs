using UnityEngine;

public class SideViewBattleHUD : MonoBehaviour
{
    private PlayerActionAnimator player;
    private SideViewMonster[] monsters;

    private void Start()
    {
        GameObject p = GameObject.FindGameObjectWithTag("Player");
        if (p != null)
            player = p.GetComponent<PlayerActionAnimator>();
    }

    private void OnGUI()
    {
        GUIStyle boxStyle = new GUIStyle(GUI.skin.box);
        boxStyle.fontSize = 15;
        boxStyle.alignment = TextAnchor.UpperLeft;

        string hpText = player != null
            ? $"Player HP: {player.CurrentHealth} / {player.MaxHealth}" + (player.IsDead ? " [DEAD]" : "")
            : "Player Not Found";

        GUI.Box(new Rect(15, 15, 340, 85),
            $"{hpText}\n조작: A / D 이동 | F 공격 | G 홀드 가드\n몬스터가 노란색으로 빛날 때 G를 누르면 가드!",
            boxStyle);

        monsters = FindObjectsByType<SideViewMonster>(FindObjectsSortMode.None);
        Camera cam = Camera.main;
        if (cam == null) return;

        GUIStyle monsterStyle = new GUIStyle(GUI.skin.label);
        monsterStyle.fontSize = 13;
        monsterStyle.fontStyle = FontStyle.Bold;
        monsterStyle.alignment = TextAnchor.MiddleCenter;
        monsterStyle.normal.textColor = Color.white;

        foreach (SideViewMonster m in monsters)
        {
            if (m == null) continue;
            Vector3 screenPos = cam.WorldToScreenPoint(m.transform.position + Vector3.up * 1.2f);
            if (screenPos.z > 0)
            {
                float guiY = Screen.height - screenPos.y;
                GUI.Label(new Rect(screenPos.x - 60, guiY - 15, 120, 25),
                    $"Monster: {m.CurrentHealth}/{m.MaxHealth}", monsterStyle);
            }
        }
    }
}
