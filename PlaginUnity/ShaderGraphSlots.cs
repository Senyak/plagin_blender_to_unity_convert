using UnityEngine;
using Newtonsoft.Json.Linq;
using System.Collections.Generic;

namespace UnityShaderGraphExporter
{
    public static class ShaderGraphSlots
    {
        public static JObject CreateVector1Slot(int slotId, string displayName, int slotType, int stageCapability, float defaultValue)
        {
            return new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.Vector1MaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = slotId,
                ["m_DisplayName"] = displayName,
                ["m_SlotType"] = slotType,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = displayName.Replace(" ", ""),
                ["m_StageCapability"] = stageCapability,
                ["m_Value"] = defaultValue,
                ["m_DefaultValue"] = defaultValue,
                ["m_Labels"] = new JArray()
            };
        }
        
        public static JObject CreateVector3Slot(int slotId, string displayName, int slotType, int stageCapability, JObject defaultValue)
        {
            return new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.Vector3MaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = slotId,
                ["m_DisplayName"] = displayName,
                ["m_SlotType"] = slotType,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = displayName.Replace(" ", ""),
                ["m_StageCapability"] = stageCapability,
                ["m_Value"] = defaultValue,
                ["m_DefaultValue"] = defaultValue,
                ["m_Labels"] = new JArray()
            };
        }

        public static JObject CreateVector4Slot(int slotId, string displayName, int slotType, int stageCapability, JObject defaultValue)
        {
            return new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.Vector4MaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = slotId,
                ["m_DisplayName"] = displayName,
                ["m_SlotType"] = slotType,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = displayName.Replace(" ", ""),
                ["m_StageCapability"] = stageCapability,
                ["m_Value"] = defaultValue,
                ["m_DefaultValue"] = defaultValue,
                ["m_Labels"] = new JArray()
            };
        }

        public static JObject CreateUVSlot(int slotId, string displayName, int slotType, int stageCapability, int channel = 0)
        {
            return new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.UVMaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = slotId,
                ["m_DisplayName"] = displayName,
                ["m_SlotType"] = slotType,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = displayName.Replace(" ", ""),
                ["m_StageCapability"] = stageCapability,
                ["m_Value"] = new JObject { ["x"] = 0.0, ["y"] = 0.0 },
                ["m_DefaultValue"] = new JObject { ["x"] = 0.0, ["y"] = 0.0 },
                ["m_Labels"] = new JArray(),
                ["m_Channel"] = channel
            };
        }

        public static JObject CreateSamplerStateSlot(int slotId, string displayName, int slotType, int stageCapability)
        {
            return new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.SamplerStateMaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = slotId,
                ["m_DisplayName"] = displayName,
                ["m_SlotType"] = slotType,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = displayName.Replace(" ", ""),
                ["m_StageCapability"] = stageCapability,
                ["m_BareResource"] = false
            };
        }

        public static JObject CreateDynamicVectorSlot(int slotId, string displayName, int slotType, int stageCapability)
        {
            return new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.DynamicVectorMaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = slotId,
                ["m_DisplayName"] = displayName,
                ["m_SlotType"] = slotType,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = displayName.Replace(" ", ""),
                ["m_StageCapability"] = stageCapability,
                ["m_Value"] = new JObject { ["x"] = 0.0, ["y"] = 0.0, ["z"] = 0.0, ["w"] = 0.0 },
                ["m_DefaultValue"] = new JObject { ["x"] = 0.0, ["y"] = 0.0, ["z"] = 0.0, ["w"] = 0.0 }
            };
        }

        public static JObject CreateDynamicValueSlot(int slotId, string displayName, int slotType, int stageCapability)
        {
            return new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.DynamicValueMaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = slotId,
                ["m_DisplayName"] = displayName,
                ["m_SlotType"] = slotType,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = displayName.Replace(" ", ""),
                ["m_StageCapability"] = stageCapability,
                ["m_Value"] = Matrix4x4.identity.ToJObject(),
                ["m_DefaultValue"] = Matrix4x4.identity.ToJObject()
            };
        }

        public static JObject CreateTexture2DInputSlot(int slotId, string displayName, int slotType, int stageCapability, string textureGuid = null)
        {
            var slot = new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.Texture2DInputMaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = slotId,
                ["m_DisplayName"] = displayName,
                ["m_SlotType"] = slotType,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = displayName.Replace(" ", ""),
                ["m_StageCapability"] = stageCapability,
                ["m_BareResource"] = false,
                ["m_Texture"] = new JObject
                {
                    ["m_SerializedTexture"] = string.IsNullOrEmpty(textureGuid) ? "" : $"{{\"texture\":{{\"fileID\":2800000,\"guid\":\"{textureGuid}\",\"type\":3}}}}",
                    ["m_Guid"] = textureGuid ?? ""
                },
                ["m_DefaultType"] = 0
            };
            return slot;
        }

        public static JObject CreatePositionSlot(int slotId, string displayName, int slotType, int stageCapability, int space)
        {
            return new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.PositionMaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = slotId,
                ["m_DisplayName"] = displayName,
                ["m_SlotType"] = slotType,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = displayName.Replace(" ", ""),
                ["m_StageCapability"] = stageCapability,
                ["m_Value"] = new JObject { ["x"] = 0.0, ["y"] = 0.0, ["z"] = 0.0 },
                ["m_DefaultValue"] = new JObject { ["x"] = 0.0, ["y"] = 0.0, ["z"] = 0.0 },
                ["m_Labels"] = new JArray(),
                ["m_Space"] = space
            };
        }

        public static JObject CreateNormalSlot(int slotId, string displayName, int slotType, int stageCapability, int space, string shaderOutputName = null)
        {
            return new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.NormalMaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = slotId,
                ["m_DisplayName"] = displayName,
                ["m_SlotType"] = slotType,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = shaderOutputName ?? displayName.Replace(" ", ""),
                ["m_StageCapability"] = stageCapability,
                ["m_Value"] = new JObject { ["x"] = 0.0, ["y"] = 0.0, ["z"] = 0.0 },
                ["m_DefaultValue"] = new JObject { ["x"] = 0.0, ["y"] = 0.0, ["z"] = 0.0 },
                ["m_Labels"] = new JArray(),
                ["m_Space"] = space
            };
        }

        public static JObject CreateTangentSlot(int slotId, string displayName, int slotType, int stageCapability, int space)
        {
            return new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.TangentMaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = slotId,
                ["m_DisplayName"] = displayName,
                ["m_SlotType"] = slotType,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = displayName.Replace(" ", ""),
                ["m_StageCapability"] = stageCapability,
                ["m_Value"] = new JObject { ["x"] = 0.0, ["y"] = 0.0, ["z"] = 0.0 },
                ["m_DefaultValue"] = new JObject { ["x"] = 0.0, ["y"] = 0.0, ["z"] = 0.0 },
                ["m_Labels"] = new JArray(),
                ["m_Space"] = space
            };
        }

        public static JObject CreateColorRGBSlot(int slotId, string displayName, int slotType, int stageCapability, Vector3 defaultColor, int colorMode = 0)
        {
            return new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.ColorRGBMaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = slotId,
                ["m_DisplayName"] = displayName,
                ["m_SlotType"] = slotType,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = displayName.Replace(" ", ""),
                ["m_StageCapability"] = stageCapability,
                ["m_Value"] = new JObject { ["x"] = defaultColor.x, ["y"] = defaultColor.y, ["z"] = defaultColor.z },
                ["m_DefaultValue"] = new JObject { ["x"] = defaultColor.x, ["y"] = defaultColor.y, ["z"] = defaultColor.z },
                ["m_Labels"] = new JArray(),
                ["m_ColorMode"] = colorMode,
                ["m_DefaultColor"] = new JObject { ["r"] = defaultColor.x, ["g"] = defaultColor.y, ["b"] = defaultColor.z, ["a"] = 1.0 }
            };
        }
    }

    internal static class MatrixExtensions
    {
        public static JObject ToJObject(this Matrix4x4 m)
        {
            return new JObject
            {
                ["e00"] = m.m00, ["e01"] = m.m01, ["e02"] = m.m02, ["e03"] = m.m03,
                ["e10"] = m.m10, ["e11"] = m.m11, ["e12"] = m.m12, ["e13"] = m.m13,
                ["e20"] = m.m20, ["e21"] = m.m21, ["e22"] = m.m22, ["e23"] = m.m23,
                ["e30"] = m.m30, ["e31"] = m.m31, ["e32"] = m.m32, ["e33"] = m.m33
            };
        }
    }
}