using Newtonsoft.Json.Linq;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace UnityShaderGraphExporter
{
    public static class ShaderGraphNodes
    {
        private static float LinearToSrgb(float linear)
        {
            if (linear <= 0.0031308f)
                return linear * 12.92f;
            return 1.055f * Mathf.Pow(linear, 1f / 2.4f) - 0.055f;
        }

        public static (JObject node, JObject slot) CreateColorNode(float posX, float posY, Color color)
        {
            Debug.Log(
                $"[ShaderGraphNodes] Creating ColorNode at ({posX}, {posY}) with color RGBA({color.r}, {color.g}, {color.b}, {color.a})");
            var nodeGuid = GuidGenerator.NewGuid();
            var srgbColor = new JObject
            {
                ["r"] = LinearToSrgb(color.r),
                ["g"] = LinearToSrgb(color.g),
                ["b"] = LinearToSrgb(color.b),
                ["a"] = color.a
            };

            var slot = ShaderGraphSlots.CreateVector4Slot(0, "Out", SlotType.Output, StageCapability.All,
                new JObject { ["x"] = 0.0, ["y"] = 0.0, ["z"] = 0.0, ["w"] = 0.0 });
            var slotGuid = slot["m_ObjectId"].Value<string>();

            var node = new JObject
            {
                ["m_SGVersion"] = 1,
                ["m_Type"] = "UnityEditor.ShaderGraph.ColorNode",
                ["m_ObjectId"] = nodeGuid,
                ["m_Group"] = new JObject { ["m_Id"] = "" },
                ["m_Name"] = "Color",
                ["m_DrawState"] = new JObject
                {
                    ["m_Expanded"] = true,
                    ["m_Position"] = new JObject
                    {
                        ["serializedVersion"] = "2",
                        ["x"] = posX,
                        ["y"] = posY,
                        ["width"] = 0.0,
                        ["height"] = 0.0
                    }
                },
                ["m_Slots"] = new JArray { new JObject { ["m_Id"] = slotGuid } },
                ["synonyms"] = new JArray { "rgba" },
                ["m_Precision"] = 0,
                ["m_PreviewExpanded"] = true,
                ["m_DismissedVersion"] = 0,
                ["m_PreviewMode"] = 0,
                ["m_CustomColors"] = new JObject { ["m_SerializableColors"] = new JArray() },
                ["m_Color"] = new JObject
                {
                    ["color"] = srgbColor,
                    ["mode"] = 0
                }
            };
            Debug.Log($"  ColorNode created, GUID: {nodeGuid}");
            return (node, slot);
        }

        public static (JObject node, JObject inputSlot, JObject outputSlot) CreateVector1Node(float posX, float posY,
            float value)
        {
            Debug.Log($"[ShaderGraphNodes] Creating Vector1Node at ({posX}, {posY}) with value = {value}");
            var nodeGuid = GuidGenerator.NewGuid();
            var inputSlot = ShaderGraphSlots.CreateVector1Slot(1, "X", SlotType.Input, StageCapability.All, value);
            var outputSlot = ShaderGraphSlots.CreateVector1Slot(0, "Out", SlotType.Output, StageCapability.All, value);
            var slotGuids = new[] { inputSlot["m_ObjectId"].Value<string>(), outputSlot["m_ObjectId"].Value<string>() };

            var node = new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.Vector1Node",
                ["m_ObjectId"] = nodeGuid,
                ["m_Group"] = new JObject { ["m_Id"] = "" },
                ["m_Name"] = "Float",
                ["m_DrawState"] = new JObject
                {
                    ["m_Expanded"] = true,
                    ["m_Position"] = new JObject
                    {
                        ["serializedVersion"] = "2",
                        ["x"] = posX,
                        ["y"] = posY,
                        ["width"] = 0.0,
                        ["height"] = 0.0
                    }
                },
                ["m_Slots"] = new JArray(slotGuids.Select(g => new JObject { ["m_Id"] = g })),
                ["synonyms"] = new JArray { "Vector 1", "1", "v1", "vec1", "scalar" },
                ["m_Precision"] = 0,
                ["m_PreviewExpanded"] = true,
                ["m_DismissedVersion"] = 0,
                ["m_PreviewMode"] = 0,
                ["m_CustomColors"] = new JObject { ["m_SerializableColors"] = new JArray() },
                ["m_Value"] = value
            };
            Debug.Log($"  Vector1Node created, GUID: {nodeGuid}");
            return (node, inputSlot, outputSlot);
        }
        
        public static (JObject node, JObject normalSlot, JObject iorSlot, JObject outSlot) 
            CreateFresnelSubGraphNode(float posX, float posY, float iorValue, string subgraphGuid)
        {
            Debug.Log($"[ShaderGraphNodes] Creating Fresnel SubGraphNode at ({posX}, {posY}) with IOR={iorValue}, subgraph GUID={subgraphGuid}");
            var nodeGuid = GuidGenerator.NewGuid();

            var normalSlot = new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.Vector3MaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = 1063541484,
                ["m_DisplayName"] = "Normal",
                ["m_SlotType"] = SlotType.Input,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = "_Normal",
                ["m_StageCapability"] = StageCapability.Fragment,
                ["m_Value"] = new JObject { ["x"] = 0.0, ["y"] = 0.0, ["z"] = 0.0 },
                ["m_DefaultValue"] = new JObject { ["x"] = 0.0, ["y"] = 0.0, ["z"] = 0.0 },
                ["m_Labels"] = new JArray()
            };

            var iorSlot = new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.Vector1MaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = -1057579624,
                ["m_DisplayName"] = "IORFresnel",
                ["m_SlotType"] = SlotType.Input,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = "_IORFresnel",
                ["m_StageCapability"] = StageCapability.Fragment,
                ["m_Value"] = iorValue,
                ["m_DefaultValue"] = iorValue,
                ["m_Labels"] = new JArray()
            };

            var outSlot = new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.Vector1MaterialSlot",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Id"] = 2,
                ["m_DisplayName"] = "Factor",
                ["m_SlotType"] = SlotType.Output,
                ["m_Hidden"] = false,
                ["m_ShaderOutputName"] = "Factor",
                ["m_StageCapability"] = StageCapability.Fragment,
                ["m_Value"] = 0.0,
                ["m_DefaultValue"] = 0.0,
                ["m_Labels"] = new JArray()
            };

            var slots = new List<JObject> { normalSlot, iorSlot, outSlot };
            var slotIds = slots.Select(s => s["m_ObjectId"].Value<string>()).ToList();

            var node = new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.SubGraphNode",
                ["m_ObjectId"] = nodeGuid,
                ["m_Group"] = new JObject { ["m_Id"] = "" },
                ["m_Name"] = "Fresnel",
                ["m_DrawState"] = new JObject
                {
                    ["m_Expanded"] = true,
                    ["m_Position"] = new JObject
                    {
                        ["serializedVersion"] = "2",
                        ["x"] = posX,
                        ["y"] = posY,
                        ["width"] = 0.0,
                        ["height"] = 0.0
                    }
                },
                ["m_Slots"] = new JArray(slotIds.Select(id => new JObject { ["m_Id"] = id })),
                ["synonyms"] = new JArray(),
                ["m_Precision"] = 0,
                ["m_PreviewExpanded"] = true,
                ["m_DismissedVersion"] = 0,
                ["m_PreviewMode"] = 0,
                ["m_CustomColors"] = new JObject { ["m_SerializableColors"] = new JArray() },
                ["m_SerializedSubGraph"] = $"{{\n    \"subGraph\": {{\n        \"fileID\": -5475051401550479605,\n        \"guid\": \"{subgraphGuid}\",\n        \"type\": 3\n    }}\n}}",
                ["m_PropertyGuids"] = new JArray
                {
                    "fc9b4b25-2489-4ee0-b0d2-00f3f0e71f7e",
                    "c96d7ad1-bd11-4dc9-9729-9018cf73c25c"
                },
                ["m_PropertyIds"] = new JArray { 1063541484, -1057579624 },
                ["m_Dropdowns"] = new JArray(),
                ["m_DropdownSelectedEntries"] = new JArray()
            };

            Debug.Log($"  Fresnel SubGraphNode created, GUID: {nodeGuid}");
            return (node, normalSlot, iorSlot, outSlot);
        }
        
        public static (JObject node, JObject inputSlot, JObject outputSlot) CreateOneMinusNode(float posX, float posY)
{
    Debug.Log($"[ShaderGraphNodes] Creating OneMinusNode at ({posX}, {posY})");
    var nodeGuid = GuidGenerator.NewGuid();

    var inputSlot = ShaderGraphSlots.CreateVector1Slot(0, "In", SlotType.Input, StageCapability.All, 0f);

    var outputSlot = ShaderGraphSlots.CreateVector1Slot(1, "Out", SlotType.Output, StageCapability.All, 0f);

    var slots = new[] { inputSlot, outputSlot };
    var slotGuids = slots.Select(s => s["m_ObjectId"].Value<string>()).ToList();

    var node = new JObject
    {
        ["m_SGVersion"] = 0,
        ["m_Type"] = "UnityEditor.ShaderGraph.OneMinusNode",
        ["m_ObjectId"] = nodeGuid,
        ["m_Group"] = new JObject { ["m_Id"] = "" },
        ["m_Name"] = "One Minus",
        ["m_DrawState"] = new JObject
        {
            ["m_Expanded"] = true,
            ["m_Position"] = new JObject
            {
                ["serializedVersion"] = "2",
                ["x"] = posX,
                ["y"] = posY,
                ["width"] = 0.0,
                ["height"] = 0.0
            }
        },
        ["m_Slots"] = new JArray(slotGuids.Select(id => new JObject { ["m_Id"] = id })),
        ["synonyms"] = new JArray { "complement", "invert", "opposite" },
        ["m_Precision"] = 0,
        ["m_PreviewExpanded"] = true,
        ["m_DismissedVersion"] = 0,
        ["m_PreviewMode"] = 0,
        ["m_CustomColors"] = new JObject { ["m_SerializableColors"] = new JArray() }
    };
    Debug.Log($"  OneMinusNode created, GUID: {nodeGuid}");
    return (node, inputSlot, outputSlot);
}

        public static (JObject node, JObject inputA, JObject inputB, JObject outputSlot) CreateMultiplyNode(float posX,
            float posY)
        {
            Debug.Log($"[ShaderGraphNodes] Creating MultiplyNode at ({posX}, {posY})");
            var nodeGuid = GuidGenerator.NewGuid();
            var inputA = ShaderGraphSlots.CreateDynamicValueSlot(0, "A", SlotType.Input, StageCapability.All);
            var inputB = ShaderGraphSlots.CreateDynamicValueSlot(1, "B", SlotType.Input, StageCapability.All);
            var output = ShaderGraphSlots.CreateDynamicValueSlot(2, "Out", SlotType.Output, StageCapability.All);
            var slots = new[] { inputA, inputB, output };

            var node = new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.MultiplyNode",
                ["m_ObjectId"] = nodeGuid,
                ["m_Group"] = new JObject { ["m_Id"] = "" },
                ["m_Name"] = "Multiply",
                ["m_DrawState"] = new JObject
                {
                    ["m_Expanded"] = true,
                    ["m_Position"] = new JObject
                    {
                        ["serializedVersion"] = "2",
                        ["x"] = posX,
                        ["y"] = posY,
                        ["width"] = 0.0,
                        ["height"] = 0.0
                    }
                },
                ["m_Slots"] = new JArray(slots.Select(s => new JObject { ["m_Id"] = s["m_ObjectId"].Value<string>() })),
                ["synonyms"] = new JArray { "multiplication", "times", "x" },
                ["m_Precision"] = 0,
                ["m_PreviewExpanded"] = true,
                ["m_DismissedVersion"] = 0,
                ["m_PreviewMode"] = 0,
                ["m_CustomColors"] = new JObject { ["m_SerializableColors"] = new JArray() }
            };
            Debug.Log($"  MultiplyNode created, GUID: {nodeGuid}");
            return (node, inputA, inputB, output);
        }

        public static (JObject node, JObject inputA, JObject inputB, JObject outputSlot) CreateAddNode(float posX,
            float posY)
        {
            Debug.Log($"[ShaderGraphNodes] Creating AddNode at ({posX}, {posY})");
            var nodeGuid = GuidGenerator.NewGuid();
            var inputA = ShaderGraphSlots.CreateDynamicValueSlot(0, "A", SlotType.Input, StageCapability.All);
            var inputB = ShaderGraphSlots.CreateDynamicValueSlot(1, "B", SlotType.Input, StageCapability.All);
            var output = ShaderGraphSlots.CreateDynamicValueSlot(2, "Out", SlotType.Output, StageCapability.All);
            var slots = new[] { inputA, inputB, output };

            var node = new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.AddNode",
                ["m_ObjectId"] = nodeGuid,
                ["m_Group"] = new JObject { ["m_Id"] = "" },
                ["m_Name"] = "Add",
                ["m_DrawState"] = new JObject
                {
                    ["m_Expanded"] = true,
                    ["m_Position"] = new JObject
                    {
                        ["serializedVersion"] = "2",
                        ["x"] = posX,
                        ["y"] = posY,
                        ["width"] = 0.0,
                        ["height"] = 0.0
                    }
                },
                ["m_Slots"] = new JArray(slots.Select(s => new JObject { ["m_Id"] = s["m_ObjectId"].Value<string>() })),
                ["synonyms"] = new JArray { "addition", "plus", "+" },
                ["m_Precision"] = 0,
                ["m_PreviewExpanded"] = true,
                ["m_DismissedVersion"] = 0,
                ["m_PreviewMode"] = 0,
                ["m_CustomColors"] = new JObject { ["m_SerializableColors"] = new JArray() }
            };
            Debug.Log($"  AddNode created, GUID: {nodeGuid}");
            return (node, inputA, inputB, output);
        }

        public static (JObject node, JObject inputA, JObject inputB, JObject outputSlot) CreateSubtractNode(float posX,
            float posY)
        {
            Debug.Log($"[ShaderGraphNodes] Creating SubtractNode at ({posX}, {posY})");
            var nodeGuid = GuidGenerator.NewGuid();
            var inputA = ShaderGraphSlots.CreateDynamicValueSlot(0, "A", SlotType.Input, StageCapability.All);
            var inputB = ShaderGraphSlots.CreateDynamicValueSlot(1, "B", SlotType.Input, StageCapability.All);
            var output = ShaderGraphSlots.CreateDynamicValueSlot(2, "Out", SlotType.Output, StageCapability.All);
            var slots = new[] { inputA, inputB, output };

            var node = new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.SubtractNode",
                ["m_ObjectId"] = nodeGuid,
                ["m_Group"] = new JObject { ["m_Id"] = "" },
                ["m_Name"] = "Subtract",
                ["m_DrawState"] = new JObject
                {
                    ["m_Expanded"] = true,
                    ["m_Position"] = new JObject
                    {
                        ["serializedVersion"] = "2",
                        ["x"] = posX,
                        ["y"] = posY,
                        ["width"] = 0.0,
                        ["height"] = 0.0
                    }
                },
                ["m_Slots"] = new JArray(slots.Select(s => new JObject { ["m_Id"] = s["m_ObjectId"].Value<string>() })),
                ["synonyms"] = new JArray { "subtraction", "minus", "-" },
                ["m_Precision"] = 0,
                ["m_PreviewExpanded"] = true,
                ["m_DismissedVersion"] = 0,
                ["m_PreviewMode"] = 0,
                ["m_CustomColors"] = new JObject { ["m_SerializableColors"] = new JArray() }
            };
            Debug.Log($"  SubtractNode created, GUID: {nodeGuid}");
            return (node, inputA, inputB, output);
        }

        public static (JObject node, JObject inputA, JObject inputB, JObject outputSlot) CreateDivideNode(float posX,
            float posY)
        {
            Debug.Log($"[ShaderGraphNodes] Creating DivideNode at ({posX}, {posY})");
            var nodeGuid = GuidGenerator.NewGuid();
            var inputA = ShaderGraphSlots.CreateDynamicValueSlot(0, "A", SlotType.Input, StageCapability.All);
            var inputB = ShaderGraphSlots.CreateDynamicValueSlot(1, "B", SlotType.Input, StageCapability.All);
            var output = ShaderGraphSlots.CreateDynamicValueSlot(2, "Out", SlotType.Output, StageCapability.All);
            var slots = new[] { inputA, inputB, output };

            var node = new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.DivideNode",
                ["m_ObjectId"] = nodeGuid,
                ["m_Group"] = new JObject { ["m_Id"] = "" },
                ["m_Name"] = "Divide",
                ["m_DrawState"] = new JObject
                {
                    ["m_Expanded"] = true,
                    ["m_Position"] = new JObject
                    {
                        ["serializedVersion"] = "2",
                        ["x"] = posX,
                        ["y"] = posY,
                        ["width"] = 0.0,
                        ["height"] = 0.0
                    }
                },
                ["m_Slots"] = new JArray(slots.Select(s => new JObject { ["m_Id"] = s["m_ObjectId"].Value<string>() })),
                ["synonyms"] = new JArray { "division", "/" },
                ["m_Precision"] = 0,
                ["m_PreviewExpanded"] = true,
                ["m_DismissedVersion"] = 0,
                ["m_PreviewMode"] = 0,
                ["m_CustomColors"] = new JObject { ["m_SerializableColors"] = new JArray() }
            };
            Debug.Log($"  DivideNode created, GUID: {nodeGuid}");
            return (node, inputA, inputB, output);
        }

        public static (JObject node, JObject inputA, JObject inputB, JObject inputT, JObject outputSlot) CreateLerpNode(
            float posX, float posY)
        {
            Debug.Log($"[ShaderGraphNodes] Creating LerpNode at ({posX}, {posY})");
            var nodeGuid = GuidGenerator.NewGuid();
            var inputA = ShaderGraphSlots.CreateDynamicVectorSlot(0, "A", SlotType.Input, StageCapability.All);
            var inputB = ShaderGraphSlots.CreateDynamicVectorSlot(1, "B", SlotType.Input, StageCapability.All);
            var inputT = ShaderGraphSlots.CreateDynamicVectorSlot(2, "T", SlotType.Input, StageCapability.All);
            var output = ShaderGraphSlots.CreateDynamicVectorSlot(3, "Out", SlotType.Output, StageCapability.All);
            var slots = new[] { inputA, inputB, inputT, output };

            var node = new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.LerpNode",
                ["m_ObjectId"] = nodeGuid,
                ["m_Group"] = new JObject { ["m_Id"] = "" },
                ["m_Name"] = "Lerp",
                ["m_DrawState"] = new JObject
                {
                    ["m_Expanded"] = true,
                    ["m_Position"] = new JObject
                    {
                        ["serializedVersion"] = "2",
                        ["x"] = posX,
                        ["y"] = posY,
                        ["width"] = 0.0,
                        ["height"] = 0.0
                    }
                },
                ["m_Slots"] = new JArray(slots.Select(s => new JObject { ["m_Id"] = s["m_ObjectId"].Value<string>() })),
                ["synonyms"] = new JArray { "mix", "blend", "linear interpolate" },
                ["m_Precision"] = 0,
                ["m_PreviewExpanded"] = true,
                ["m_DismissedVersion"] = 0,
                ["m_PreviewMode"] = 0,
                ["m_CustomColors"] = new JObject { ["m_SerializableColors"] = new JArray() }
            };
            Debug.Log($"  LerpNode created, GUID: {nodeGuid}");
            return (node, inputA, inputB, inputT, output);
        }

        

        public static (JObject node, JObject uvSlot, JObject texSlot, JObject samplerSlot,
            JObject outRGBA, JObject outR, JObject outG, JObject outB, JObject outA)
            CreateSampleTextureNode(float posX, float posY, string textureGuid = null)
        {
            Debug.Log(
                $"[ShaderGraphNodes] Creating SampleTexture2DNode at ({posX}, {posY}) with texture GUID: {(textureGuid ?? "none")}");
            var nodeGuid = GuidGenerator.NewGuid();
            var outRGBA = ShaderGraphSlots.CreateVector4Slot(0, "RGBA", SlotType.Output, StageCapability.Fragment,
                new JObject { ["x"] = 0.0, ["y"] = 0.0, ["z"] = 0.0, ["w"] = 0.0 });
            var outR = ShaderGraphSlots.CreateVector1Slot(4, "R", SlotType.Output, StageCapability.Fragment, 0f);
            var outG = ShaderGraphSlots.CreateVector1Slot(5, "G", SlotType.Output, StageCapability.Fragment, 0f);
            var outB = ShaderGraphSlots.CreateVector1Slot(6, "B", SlotType.Output, StageCapability.Fragment, 0f);
            var outA = ShaderGraphSlots.CreateVector1Slot(7, "A", SlotType.Output, StageCapability.Fragment, 0f);
            var texSlot =
                ShaderGraphSlots.CreateTexture2DInputSlot(1, "Texture", SlotType.Input, StageCapability.All,
                    textureGuid);
            var uvSlot = ShaderGraphSlots.CreateUVSlot(2, "UV", SlotType.Input, StageCapability.All, 0);
            var samplerSlot =
                ShaderGraphSlots.CreateSamplerStateSlot(3, "Sampler", SlotType.Input, StageCapability.All);
            var slots = new[] { outRGBA, outR, outG, outB, outA, texSlot, uvSlot, samplerSlot };

            var node = new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.SampleTexture2DNode",
                ["m_ObjectId"] = nodeGuid,
                ["m_Group"] = new JObject { ["m_Id"] = "" },
                ["m_Name"] = "Sample Texture 2D",
                ["m_DrawState"] = new JObject
                {
                    ["m_Expanded"] = true,
                    ["m_Position"] = new JObject
                    {
                        ["serializedVersion"] = "2",
                        ["x"] = posX,
                        ["y"] = posY,
                        ["width"] = 0.0,
                        ["height"] = 0.0
                    }
                },
                ["m_Slots"] = new JArray(slots.Select(s => new JObject { ["m_Id"] = s["m_ObjectId"].Value<string>() })),
                ["synonyms"] = new JArray { "tex2d" },
                ["m_Precision"] = 0,
                ["m_PreviewExpanded"] = true,
                ["m_DismissedVersion"] = 0,
                ["m_PreviewMode"] = 0,
                ["m_CustomColors"] = new JObject { ["m_SerializableColors"] = new JArray() },
                ["m_TextureType"] = 0,
                ["m_NormalMapSpace"] = 0,
                ["m_EnableGlobalMipBias"] = true,
                ["m_MipSamplingMode"] = 0
            };
            Debug.Log($"  SampleTexture2DNode created, GUID: {nodeGuid}");
            return (node, uvSlot, texSlot, samplerSlot, outRGBA, outR, outG, outB, outA);
        }
    }
}