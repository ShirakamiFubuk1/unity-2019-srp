using UnityEngine;
using UnityEditor;
using System.IO;
using System.Collections.Generic;

public class GUIDReplacerSelectedFolder : EditorWindow
{
    private string oldGuid = "";
    private string newGuid = "";

    // 在顶部菜单栏创建入口
    [MenuItem("Tools/GUID 文件夹局部替换器")]
    public static void ShowWindow()
    {
        GetWindow<GUIDReplacerSelectedFolder>("GUID 局部替换");
    }

    private void OnGUI()
    {
        GUILayout.Space(10);
        GUILayout.Label("在【当前选中的文件夹】中查找并替换 GUID", EditorStyles.boldLabel);
        GUILayout.Space(5);

        // 动态获取当前选中的文件夹
        List<string> selectedFolders = GetSelectedFolders();
        if (selectedFolders.Count == 0)
        {
            EditorGUILayout.HelpBox("请先在 Project 窗口中选中至少一个文件夹！", MessageType.Warning);
        }
        else
        {
            EditorGUILayout.HelpBox($"已选中 {selectedFolders.Count} 个文件夹作为替换范围。", MessageType.Info);
            // 可选：展示选中的文件夹路径
            foreach (string folder in selectedFolders)
            {
                EditorGUILayout.LabelField("- " + folder, EditorStyles.miniLabel);
            }
        }

        GUILayout.Space(10);

        oldGuid = EditorGUILayout.TextField("旧 GUID (要被替换的):", oldGuid);
        newGuid = EditorGUILayout.TextField("新 GUID (目标 GUID):", newGuid);

        GUILayout.Space(15);

        // 如果没有选中文件夹，禁用执行按钮
        GUI.backgroundColor = Color.red;
        EditorGUI.BeginDisabledGroup(selectedFolders.Count == 0);
        
        if (GUILayout.Button("开始局部替换 (不可逆，请先备份！)", GUILayout.Height(30)))
        {
            if (string.IsNullOrEmpty(oldGuid) || string.IsNullOrEmpty(newGuid))
            {
                EditorUtility.DisplayDialog("错误", "旧 GUID 和新 GUID 都不能为空！", "确定");
                return;
            }

            if (oldGuid == newGuid)
            {
                EditorUtility.DisplayDialog("错误", "新旧 GUID 相同，无需替换！", "确定");
                return;
            }

            if (EditorUtility.DisplayDialog("最终确认", 
                $"确定要在选中的 {selectedFolders.Count} 个文件夹内，\n将所有:\n{oldGuid}\n替换为:\n{newGuid}\n\n此操作不可逆！", "执行替换", "取消"))
            {
                ExecuteReplacement(oldGuid, newGuid, selectedFolders);
            }
        }
        
        EditorGUI.EndDisabledGroup();
        GUI.backgroundColor = Color.white;
    }

    // 获取 Project 窗口中当前选中的所有文件夹路径
    private List<string> GetSelectedFolders()
    {
        List<string> folders = new List<string>();
        // 获取选中的所有资产的 GUID
        foreach (string guid in Selection.assetGUIDs)
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            // 判断该路径是否为文件夹
            if (AssetDatabase.IsValidFolder(path))
            {
                folders.Add(path);
            }
        }
        return folders;
    }

    private void ExecuteReplacement(string oldG, string newG, List<string> targetFolders)
    {
        List<string> filesToProcess = new List<string>();

        // 收集选中文件夹内的所有文件
        foreach (string folderPath in targetFolders)
        {
            // Unity 中的路径是 Assets/... 格式，直接用于 Directory 是可以的
            filesToProcess.AddRange(Directory.GetFiles(folderPath, "*.*", SearchOption.AllDirectories));
        }

        int replacedCount = 0;

        try
        {
            for (int i = 0; i < filesToProcess.Count; i++)
            {
                string filePath = filesToProcess[i];

                // 显示进度条
                if (EditorUtility.DisplayCancelableProgressBar("正在扫描替换", filePath, (float)i / filesToProcess.Count))
                {
                    Debug.LogWarning("GUID 替换已手动取消。部分文件可能已被修改。");
                    break;
                }

                // 过滤掉不需要扫描的二进制文件
                if (IsTextSerializedAsset(filePath))
                {
                    string content = File.ReadAllText(filePath);
                    
                    if (content.Contains(oldG))
                    {
                        content = content.Replace(oldG, newG);
                        File.WriteAllText(filePath, content);
                        replacedCount++;
                        Debug.Log($"[已替换] {filePath}");
                    }
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            AssetDatabase.Refresh();
            EditorUtility.DisplayDialog("完成", $"局部 GUID 替换完毕！\n共修改了 {replacedCount} 个文件。", "确定");
        }
    }

    private bool IsTextSerializedAsset(string path)
    {
        string lowerPath = path.ToLower();
        return lowerPath.EndsWith(".meta") || 
               lowerPath.EndsWith(".prefab") || 
               lowerPath.EndsWith(".unity") || 
               lowerPath.EndsWith(".mat") || 
               lowerPath.EndsWith(".asset") || 
               lowerPath.EndsWith(".anim") || 
               lowerPath.EndsWith(".controller") ||
               lowerPath.EndsWith(".overridecontroller");
    }
}