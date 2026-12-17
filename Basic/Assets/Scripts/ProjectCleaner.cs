#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

public class ProjectCleaner : EditorWindow
{
    [MenuItem("Tools/모든 오브젝트 및 스크립트 삭제")]
    public static void CleanAll()
    {
        if (!EditorUtility.DisplayDialog("전체 삭제 경고",
            "현재 씬의 모든 오브젝트(카메라 제외)와 생성한 스크립트 파일을 모두 삭제하시겠습니까?",
            "삭제 실행", "취소"))
        {
            return;
        }

        // 1. 씬 내 모든 게임 오브젝트 삭제 (Main Camera 제외)
        GameObject[] allObjects = FindObjectsByType<GameObject>(FindObjectsSortMode.None);
        foreach (GameObject obj in allObjects)
        {
            if (obj != null && obj.GetComponent<Camera>() == null)
            {
                DestroyImmediate(obj);
            }
        }

        // 2. 지정된 스크립트 파일 삭제
        string[] targetScripts = { "PlayerController2D.cs", "Coin.cs", "StunItem.cs" };
        foreach (string fileName in targetScripts)
        {
            string[] guids = AssetDatabase.FindAssets(Path.GetFileNameWithoutExtension(fileName));
            foreach (string guid in guids)
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (path.EndsWith(fileName))
                {
                    AssetDatabase.DeleteAsset(path);
                }
            }
        }

        AssetDatabase.Refresh();
        Debug.Log("모든 오브젝트와 지정된 클래스가 삭제되었습니다.");
    }
}
#endif
