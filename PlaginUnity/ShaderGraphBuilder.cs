using UnityEngine;
using System.Collections.Generic;
using System.Linq;
using Newtonsoft.Json.Linq;

namespace UnityShaderGraphExporter
{
    public static class ShaderGraphBuilder
    {
        public static JObject CreateEdge(string fromNodeId, int fromSlotId, string toNodeId, int toSlotId)
        {
            return new JObject
            {
                ["m_OutputSlot"] = new JObject
                {
                    ["m_Node"] = new JObject { ["m_Id"] = fromNodeId },
                    ["m_SlotId"] = fromSlotId
                },
                ["m_InputSlot"] = new JObject
                {
                    ["m_Node"] = new JObject { ["m_Id"] = toNodeId },
                    ["m_SlotId"] = toSlotId
                }
            };
        }

        public static JObject CreateCategory()
        {
            return new JObject
            {
                ["m_SGVersion"] = 0,
                ["m_Type"] = "UnityEditor.ShaderGraph.CategoryData",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Name"] = "",
                ["m_ChildObjectList"] = new JArray()
            };
        }

        public static JObject CreateUniversalLitSubtarget()
        {
            return new JObject
            {
                ["m_SGVersion"] = 2,
                ["m_Type"] = "UnityEditor.Rendering.Universal.ShaderGraph.UniversalLitSubTarget",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_WorkflowMode"] = 1,
                ["m_NormalDropOffSpace"] = 0,
                ["m_ClearCoat"] = false,
                ["m_BlendModePreserveSpecular"] = true
            };
        }

        public static JObject CreateUniversalTarget(string subtargetGuid)
        {
            return new JObject
            {
                ["m_SGVersion"] = 1,
                ["m_Type"] = "UnityEditor.Rendering.Universal.ShaderGraph.UniversalTarget",
                ["m_ObjectId"] = GuidGenerator.NewGuid(),
                ["m_Datas"] = new JArray(),
                ["m_ActiveSubTarget"] = new JObject { ["m_Id"] = subtargetGuid },
                ["m_AllowMaterialOverride"] = false,
                ["m_SurfaceType"] = 0,
                ["m_ZTestMode"] = 4,
                ["m_ZWriteControl"] = 0,
                ["m_AlphaMode"] = 0,
                ["m_RenderFace"] = 2,
                ["m_AlphaClip"] = false,
                ["m_CastShadows"] = true,
                ["m_ReceiveShadows"] = true,
                ["m_DisableTint"] = false,
                ["m_AdditionalMotionVectorMode"] = 0,
                ["m_AlembicMotionVectors"] = false,
                ["m_SupportsLODCrossFade"] = false,
                ["m_CustomEditorGUI"] = "",
                ["m_SupportVFX"] = false
            };
        }

        public static (JObject graph, string graphGuid) CreateBaseGraph(
            System.Collections.Generic.List<string> targetGuids, 
            string categoryGuid)
        {
            var graphGuid = GuidGenerator.NewGuid();
            var graph = new JObject
            {
                ["m_SGVersion"] = 3,
                ["m_Type"] = "UnityEditor.ShaderGraph.GraphData",
                ["m_ObjectId"] = graphGuid,
                ["m_Properties"] = new JArray(),
                ["m_Keywords"] = new JArray(),
                ["m_Dropdowns"] = new JArray(),
                ["m_CategoryData"] = new JArray { new JObject { ["m_Id"] = categoryGuid } },
                ["m_Nodes"] = new JArray(),
                ["m_GroupDatas"] = new JArray(),
                ["m_StickyNoteDatas"] = new JArray(),
                ["m_Edges"] = new JArray(),
                ["m_VertexContext"] = new JObject
                {
                    ["m_Position"] = new JObject { ["x"] = 0.0, ["y"] = 0.0 },
                    ["m_Blocks"] = new JArray()
                },
                ["m_FragmentContext"] = new JObject
                {
                    ["m_Position"] = new JObject { ["x"] = 0.0, ["y"] = 200.0 },
                    ["m_Blocks"] = new JArray()
                },
                ["m_PreviewData"] = new JObject
                {
                    ["serializedMesh"] = new JObject
                    {
                        ["m_SerializedMesh"] = "{\"mesh\":{\"instanceID\":0}}",
                        ["m_Guid"] = ""
                    },
                    ["preventRotation"] = false
                },
                ["m_Path"] = "Shader Graphs",
                ["m_GraphPrecision"] = 1,
                ["m_PreviewMode"] = 2,
                ["m_OutputNode"] = new JObject { ["m_Id"] = "" },
                ["m_SubDatas"] = new JArray(),
                ["m_ActiveTargets"] = new JArray(targetGuids.Select(g => new JObject { ["m_Id"] = g }))
            };
            return (graph, graphGuid);
        }

        public static (List<JObject> objects, Dictionary<string, string> blockGuids, JArray vertexBlocks, JArray fragmentBlocks) CreateStandardBlocks()
        {
            var objects = new List<JObject>();
            var blockGuids = new Dictionary<string, string>();
            var vertexBlocks = new JArray();
            var fragmentBlocks = new JArray();

            var blocksInfo = new[]
            {
                ("VertexDescription.Position", (System.Func<JObject>)(() => ShaderGraphSlots.CreatePositionSlot(0, "Position", SlotType.Input, StageCapability.Vertex, Space.Object)), 1),
                ("VertexDescription.Normal", () => ShaderGraphSlots.CreateNormalSlot(0, "Normal", SlotType.Input, StageCapability.Vertex, Space.Object), 1),
                ("VertexDescription.Tangent", () => ShaderGraphSlots.CreateTangentSlot(0, "Tangent", SlotType.Input, StageCapability.Vertex, Space.Object), 1),
                ("SurfaceDescription.BaseColor", () => ShaderGraphSlots.CreateColorRGBSlot(0, "Base Color", SlotType.Input, StageCapability.Fragment, new Vector3(0.5f, 0.5f, 0.5f)), 2),
                ("SurfaceDescription.NormalTS", () => ShaderGraphSlots.CreateNormalSlot(0, "Normal (Tangent Space)", SlotType.Input, StageCapability.Fragment, Space.Tangent, "NormalTS"), 2),
                ("SurfaceDescription.Metallic", () => ShaderGraphSlots.CreateVector1Slot(0, "Metallic", SlotType.Input, StageCapability.Fragment, 0f), 2),
                ("SurfaceDescription.Smoothness", () => ShaderGraphSlots.CreateVector1Slot(0, "Smoothness", SlotType.Input, StageCapability.Fragment, 0.5f), 2),
                ("SurfaceDescription.Emission", () => ShaderGraphSlots.CreateColorRGBSlot(0, "Emission", SlotType.Input, StageCapability.Fragment, Vector3.zero, 1), 2),
                ("SurfaceDescription.Occlusion", () => ShaderGraphSlots.CreateVector1Slot(0, "Occlusion", SlotType.Input, StageCapability.Fragment, 1f), 2)
            };

            foreach (var (blockName, slotCreator, stage) in blocksInfo)
            {
                var slot = slotCreator();
                var slotGuid = slot["m_ObjectId"].Value<string>();
                objects.Add(slot);

                var block = new JObject
                {
                    ["m_SGVersion"] = 0,
                    ["m_Type"] = "UnityEditor.ShaderGraph.BlockNode",
                    ["m_ObjectId"] = GuidGenerator.NewGuid(),
                    ["m_Group"] = new JObject { ["m_Id"] = "" },
                    ["m_Name"] = blockName,
                    ["m_DrawState"] = new JObject
                    {
                        ["m_Expanded"] = true,
                        ["m_Position"] = new JObject
                        {
                            ["serializedVersion"] = "2",
                            ["x"] = 0.0,
                            ["y"] = 0.0,
                            ["width"] = 0.0,
                            ["height"] = 0.0
                        }
                    },
                    ["m_Slots"] = new JArray { new JObject { ["m_Id"] = slotGuid } },
                    ["synonyms"] = new JArray(),
                    ["m_Precision"] = 0,
                    ["m_PreviewExpanded"] = true,
                    ["m_DismissedVersion"] = 0,
                    ["m_PreviewMode"] = 0,
                    ["m_CustomColors"] = new JObject { ["m_SerializableColors"] = new JArray() },
                    ["m_SerializedDescriptor"] = blockName
                };
                var blockGuid = block["m_ObjectId"].Value<string>();
                objects.Add(block);
                blockGuids[blockName] = blockGuid;

                if (stage == 1)
                    vertexBlocks.Add(new JObject { ["m_Id"] = blockGuid });
                else
                    fragmentBlocks.Add(new JObject { ["m_Id"] = blockGuid });
            }

            return (objects, blockGuids, vertexBlocks, fragmentBlocks);
        }
    }
}