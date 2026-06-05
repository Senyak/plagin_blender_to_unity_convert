using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace UnityShaderGraphExporter
{
    public static class UnityShaderGraphExporter
    {
        public static void ExportBaseShaderGraph(string filePath)
        {
            Debug.Log("\n" + new string('=', 70));
            Debug.Log("EXPORTING BASE UNITY SHADER GRAPH");
            Debug.Log(new string('=', 70));

            Debug.Log("[1/4] Creating category...");
            var category = ShaderGraphBuilder.CreateCategory();
            string categoryGuid = category["m_ObjectId"].Value<string>();
            Debug.Log($"Category GUID: {categoryGuid}");

            Debug.Log("[2/4] Creating Universal Lit Subtarget and Target...");
            var litSubtarget = ShaderGraphBuilder.CreateUniversalLitSubtarget();
            var target = ShaderGraphBuilder.CreateUniversalTarget(litSubtarget["m_ObjectId"].Value<string>());
            var targetGuids = new List<string> { target["m_ObjectId"].Value<string>() };
            Debug.Log($"Subtarget GUID: {litSubtarget["m_ObjectId"]}, Target GUID: {target["m_ObjectId"]}");

            Debug.Log("[3/4] Creating standard blocks...");
            var (blockObjects, blockGuids, vertexBlocks, fragmentBlocks) = ShaderGraphBuilder.CreateStandardBlocks();
            Debug.Log($"Created {blockObjects.Count} block objects");

            Debug.Log("[4/4] Building GraphData...");
            var (graph, graphGuid) = ShaderGraphBuilder.CreateBaseGraph(targetGuids, categoryGuid);
            graph["m_VertexContext"]["m_Blocks"] = vertexBlocks;
            graph["m_FragmentContext"]["m_Blocks"] = fragmentBlocks;

            foreach (var blockGuid in blockGuids.Values)
            {
                ((JArray)graph["m_Nodes"]).Add(new JObject { ["m_Id"] = blockGuid });
            }
            Debug.Log($"GraphData created, GUID: {graphGuid}");

            var allObjects = new List<JObject> { graph, category, litSubtarget, target };
            allObjects.AddRange(blockObjects);

            WriteToFile(filePath, allObjects);
        }

        public static void ExportFullShaderGraph(string filePath, string blenderJsonPath)
        {
            string logFilePath = Path.ChangeExtension(filePath, ".log");
            FileLogger.Initialize(logFilePath);

            FileLogger.Log("\n" + new string('=', 70));
            FileLogger.Log("🚀 EXPORTING FULL UNITY SHADER GRAPH FROM BLENDER JSON");
            FileLogger.Log(new string('=', 70));

            if (string.IsNullOrEmpty(blenderJsonPath) || !File.Exists(blenderJsonPath))
            {
                FileLogger.LogError("Blender JSON file not found or not specified.");
                FileLogger.Close();
                return;
            }

            FileLogger.Log("[0/4] Parsing Blender graph JSON...");
            var graphData = BlenderGraphParser.ParseFromJson(blenderJsonPath);
            if (graphData == null)
            {
                FileLogger.LogError("Failed to parse Blender graph, aborting.");
                FileLogger.Close();
                return;
            }
            FileLogger.Log($"Parsed material: '{graphData.MaterialName}', nodes: {graphData.NodesById.Count}");

            FileLogger.Log("[1/4] Creating base structures...");
            var category = ShaderGraphBuilder.CreateCategory();
            string categoryGuid = category["m_ObjectId"].Value<string>();

            var litSubtarget = ShaderGraphBuilder.CreateUniversalLitSubtarget();
            var target = ShaderGraphBuilder.CreateUniversalTarget(litSubtarget["m_ObjectId"].Value<string>());
            var targetGuids = new List<string> { target["m_ObjectId"].Value<string>() };

            var (blockObjects, blockGuids, vertexBlocks, fragmentBlocks) = ShaderGraphBuilder.CreateStandardBlocks();

            var (graph, graphGuid) = ShaderGraphBuilder.CreateBaseGraph(targetGuids, categoryGuid);
            graph["m_VertexContext"]["m_Blocks"] = vertexBlocks;
            graph["m_FragmentContext"]["m_Blocks"] = fragmentBlocks;

            FileLogger.Log("[2/4] Creating Unity nodes from Blender nodes...");
            var unityNodes = new List<JObject>();
            var unitySlots = new List<JObject>();
            var edges = new List<JObject>();

            var blenderToUnityGuid = new Dictionary<long, string>();
            var blenderSocketToUnitySlot = new Dictionary<(long nodeId, string socketName, bool isOutput), (string nodeGuid, int slotId)>();
            
            Vector2 ConvertPosition(float x, float y) => new Vector2(x, -y + 150f);
            foreach (var kvp in graphData.NodesById)
            {
                var blNode = kvp.Value;
                if (blNode.Type == "OUTPUT_MATERIAL") continue;
                if (blNode.Type == "BSDF_PRINCIPLED") continue;

                FileLogger.Log($"    Processing node: '{blNode.Name}' ({blNode.Type}) at ({blNode.Location.x}, {blNode.Location.y})");

                JObject unityNode = null;
                List<JObject> slots = new List<JObject>();
                
                
                Vector2 pos;
                switch (blNode.Type)
                {
                    case "RGB":
                        if (blNode.ColorValue.HasValue)
                        {
                            pos = ConvertPosition(blNode.Location.x, blNode.Location.y);
                            var (node, slot) = ShaderGraphNodes.CreateColorNode(pos.x, pos.y, blNode.ColorValue.Value);
                            unityNode = node;
                            slots.Add(slot);
                            blenderSocketToUnitySlot[(blNode.Id, "Color", true)] = (node["m_ObjectId"].Value<string>(), slot["m_Id"].Value<int>());
                        }
                        break;

                    case "VALUE":
                        float val = blNode.FloatValue ?? 0f;
                        FileLogger.Log($"      Creating Value node with value = {val}");
                        pos = ConvertPosition(blNode.Location.x, blNode.Location.y);
                        var (valNode, valInSlot, valOutSlot) = ShaderGraphNodes.CreateVector1Node(pos.x, pos.y, blNode.FloatValue ?? 0f);
                        unityNode = valNode;
                        slots.Add(valInSlot);
                        slots.Add(valOutSlot);
                        blenderSocketToUnitySlot[(blNode.Id, "Value", true)] = (valNode["m_ObjectId"].Value<string>(), valOutSlot["m_Id"].Value<int>());
                        break;

                    case "FRESNEL":
                        float ior = 1.5f; 
                        if (blNode.Inputs.TryGetValue("IOR", out var iorSocket) && 
                            iorSocket.DefaultValue is JValue jVal && jVal.Type == JTokenType.Float)
                        {
                            ior = (float)jVal;
                        }
                        FileLogger.Log($"      Creating Fresnel SubGraphNode with IOR = {ior}");

                        string fresnelSubgraphGuid = "1f3dcc487dbf89c46a987b82fef73363";

                        var posFres = ConvertPosition(blNode.Location.x, blNode.Location.y);
                        var (fresNode, normalSlot, iorSlot, outSlotFres) = 
                            ShaderGraphNodes.CreateFresnelSubGraphNode(posFres.x, posFres.y, ior, fresnelSubgraphGuid);
    
                        unityNode = fresNode;
                        slots.Add(normalSlot);
                        slots.Add(iorSlot);
                        slots.Add(outSlotFres);
    
                        blenderSocketToUnitySlot[(blNode.Id, "Factor", true)] = (fresNode["m_ObjectId"].Value<string>(), outSlotFres["m_Id"].Value<int>());
                        break;

                    default:
                        FileLogger.LogWarning($"      Unsupported node type '{blNode.Type}', skipping");
                        continue;
                }

                if (unityNode != null)
                {
                    unityNodes.Add(unityNode);
                    unitySlots.AddRange(slots);
                    blenderToUnityGuid[blNode.Id] = unityNode["m_ObjectId"].Value<string>();
                    FileLogger.Log($"        Created Unity node GUID: {blenderToUnityGuid[blNode.Id]}");
                }
            }

            FileLogger.Log("[3/4] Mapping Principled BSDF inputs to Surface blocks...");
            var bsdfNode = graphData.NodesById.Values.FirstOrDefault(n => n.Type == "BSDF_PRINCIPLED");
            if (bsdfNode != null)
            {
                var inputToBlock = new Dictionary<string, string>
                {
                    ["Base Color"] = "SurfaceDescription.BaseColor",
                    ["Metallic"] = "SurfaceDescription.Metallic",
                    ["Roughness"] = "SurfaceDescription.Smoothness",
                    ["Normal"] = "SurfaceDescription.NormalTS",
                    ["Emission Color"] = "SurfaceDescription.Emission"
                };

                foreach (var input in bsdfNode.Inputs.Values)
                {
                    if (!input.IsLinked) continue;
                    if (!inputToBlock.TryGetValue(input.Name, out string blockName)) continue;

                    var link = graphData.Links.FirstOrDefault(l => l.ToNode == bsdfNode && l.ToInput == input.Name);
                    if (link == null) continue;

                    if (!blenderToUnityGuid.TryGetValue(link.FromNode.Id, out var fromGuid))
                    {
                        FileLogger.LogWarning($"    Source node {link.FromNode.Id} not created for input {input.Name}");
                        continue;
                    }
                    if (!blenderSocketToUnitySlot.TryGetValue((link.FromNode.Id, link.FromOutput, true), out var fromSlot))
                    {
                        FileLogger.LogWarning($"    Source socket {link.FromNode.Id}.{link.FromOutput} not mapped for input {input.Name}");
                        continue;
                    }

                    string blockGuid = blockGuids[blockName];
                    
                    if (input.Name == "Roughness")
                    {
                        var pos = ConvertPosition(link.FromNode.Location.x + 50, link.FromNode.Location.y);
                        var (oneMinusNode, oneInSlot, oneOutSlot) = ShaderGraphNodes.CreateOneMinusNode(pos.x, pos.y);
                        unityNodes.Add(oneMinusNode);
                        unitySlots.Add(oneInSlot);
                        unitySlots.Add(oneOutSlot);
                        string oneMinusGuid = oneMinusNode["m_ObjectId"].Value<string>();
                        int oneInSlotId = oneInSlot["m_Id"].Value<int>();
                        int oneOutSlotId = oneOutSlot["m_Id"].Value<int>();

                        var edgeToInvert = ShaderGraphBuilder.CreateEdge(fromGuid, fromSlot.slotId, oneMinusGuid, oneInSlotId);
                        edges.Add(edgeToInvert);
                        
                        var edgeToBlock = ShaderGraphBuilder.CreateEdge(oneMinusGuid, oneOutSlotId, blockGuid, 0);
                        edges.Add(edgeToBlock);
                        FileLogger.Log($"      Inverted roughness: {link.FromNode.Name}.{link.FromOutput} -> OneMinus -> {blockName}");
                    }
                    else
                    {
                        var edgeToBlock = ShaderGraphBuilder.CreateEdge(fromGuid, fromSlot.slotId, blockGuid, 0);
                        edges.Add(edgeToBlock);
                        FileLogger.Log($"      🔗 {link.FromNode.Name}.{link.FromOutput} -> {blockName}");
                    }
                }
            }
            else
            {
                FileLogger.LogWarning("  No Principled BSDF node found, cannot map surface inputs.");
            }

            FileLogger.Log("[4/4] Adding nodes and edges to GraphData...");
            foreach (var node in unityNodes)
                ((JArray)graph["m_Nodes"]).Add(new JObject { ["m_Id"] = node["m_ObjectId"].Value<string>() });
            foreach (var blockGuid in blockGuids.Values)
                ((JArray)graph["m_Nodes"]).Add(new JObject { ["m_Id"] = blockGuid });
            foreach (var edge in edges)
                ((JArray)graph["m_Edges"]).Add(edge);

            FileLogger.Log($"      Graph now contains {((JArray)graph["m_Nodes"]).Count} nodes and {((JArray)graph["m_Edges"]).Count} edges");

            var allObjects = new List<JObject> { graph, category, litSubtarget, target };
            allObjects.AddRange(blockObjects);
            allObjects.AddRange(unitySlots);
            allObjects.AddRange(unityNodes);

            WriteToFile(filePath, allObjects);
            FileLogger.Log(new string('=', 70));
            FileLogger.Close();
        }

        private static void WriteToFile(string filePath, List<JObject> objects)
        {
            try
            {
                using (var writer = new StreamWriter(filePath))
                using (var jsonWriter = new JsonTextWriter(writer) { Formatting = Formatting.Indented })
                {
                    for (int i = 0; i < objects.Count; i++)
                    {
                        objects[i].WriteTo(jsonWriter);
                        if (i < objects.Count - 1)
                            jsonWriter.WriteRaw("\n\n");
                        else
                            jsonWriter.WriteRaw("\n");
                    }
                }
                Debug.Log($"\n Successfully exported to: {filePath}");
            }
            catch (Exception e)
            {
                Debug.LogError($"\n Error exporting: {e.Message}");
            }
        }

    }
}