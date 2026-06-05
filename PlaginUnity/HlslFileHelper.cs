using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace UnityShaderGraphExporter
{
    public static class HlslFileHelper
    {
        public static Dictionary<string, string> CopyTextures(string shaderGraphPath, Dictionary<string, string> sourceTexturePaths)
        {
            var textureGuids = new Dictionary<string, string>();

            string shaderDir = Path.GetDirectoryName(shaderGraphPath);
            string targetTexturesDir = Path.Combine(shaderDir, "Textures");
            if (!Directory.Exists(targetTexturesDir))
            {
                Directory.CreateDirectory(targetTexturesDir);
                Debug.Log($"  Created textures directory: {targetTexturesDir}");
            }

            foreach (var kvp in sourceTexturePaths)
            {
                string textureName = kvp.Key;
                string srcPath = kvp.Value;
                if (!File.Exists(srcPath))
                {
                    Debug.LogWarning($"  Texture source file not found: {srcPath}");
                    continue;
                }

                string fileName = Path.GetFileName(srcPath);
                string dstPath = Path.Combine(targetTexturesDir, fileName);
                string metaPath = dstPath + ".meta";

                bool needCopy = !File.Exists(dstPath) || File.GetLastWriteTime(srcPath) > File.GetLastWriteTime(dstPath);
                if (needCopy)
                {
                    File.Copy(srcPath, dstPath, true);
                    Debug.Log($"  Copied texture: {fileName}");
                }
                else
                {
                    Debug.Log($"  Texture already exists: {fileName}");
                }

                string guid = WaitForMetaAndReadGuid(metaPath, fileName);
                if (!string.IsNullOrEmpty(guid))
                {
                    textureGuids[textureName] = guid;
                    Debug.Log($"  🏷{fileName} GUID: {guid}");
                }
                else
                {
                    Debug.LogWarning($"  ⚠Could not get GUID for texture {fileName}");
                    textureGuids[textureName] = "";
                }
            }

            return textureGuids;
        }

        private static string WaitForMetaAndReadGuid(string metaPath, string fileName, int maxAttempts = 20, int delayMs = 1000)
        {
            for (int i = 0; i < maxAttempts; i++)
            {
                if (File.Exists(metaPath))
                {
                    try
                    {
                        string content = File.ReadAllText(metaPath);
                        var lines = content.Split('\n');
                        foreach (var line in lines)
                        {
                            if (line.Trim().StartsWith("guid:"))
                            {
                                string guid = line.Split(':')[1].Trim();
                                return guid;
                            }
                        }
                    }
                    catch (Exception e)
                    {
                        Debug.LogError($"Could not read .meta for {fileName}: {e.Message}");
                    }
                    break;
                }
                System.Threading.Thread.Sleep(delayMs);
                Debug.Log($"  Waiting for .meta of {fileName}... ({i + 1}/{maxAttempts})");
            }
            return null;
        }
    }
}