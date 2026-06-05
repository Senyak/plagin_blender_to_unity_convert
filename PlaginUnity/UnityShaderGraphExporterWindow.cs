#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;

namespace UnityShaderGraphExporter
{
    public class UnityShaderGraphExporterWindow : EditorWindow
    {
        [MenuItem("Tools/Shader Graph Exporter/Export Base Graph")]
        static void ExportBase()
        {
            string path = EditorUtility.SaveFilePanel("Save Base Shader Graph", "Assets", "base_shader", "shadergraph");
            if (!string.IsNullOrEmpty(path))
                UnityShaderGraphExporter.ExportBaseShaderGraph(path);
        }

        [MenuItem("Tools/Shader Graph Exporter/Export Full Graph from JSON")]
        static void ExportFullFromJson()
        {
            string jsonPath = EditorUtility.OpenFilePanel("Select Blender Graph JSON", "", "json");
            if (string.IsNullOrEmpty(jsonPath)) return;

            string shaderPath = EditorUtility.SaveFilePanel("Save Shader Graph", "Assets", "converted", "shadergraph");
            if (string.IsNullOrEmpty(shaderPath)) return;

            UnityShaderGraphExporter.ExportFullShaderGraph(shaderPath, jsonPath);
        }
    }
}
#endif