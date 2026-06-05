using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;
using System.IO;
using System.Linq;

namespace UnityShaderGraphExporter
{
    [Serializable]
    public class BlenderGraphJson
    {
        public BlenderMaterial material;
        public List<BlenderNode> nodes;
        public List<BlenderLink> links;
    }

    [Serializable]
    public class BlenderMaterial
    {
        public string name;
        public bool use_nodes;
        public string blend_method;
        public object shadow_method;
        public bool use_backface_culling;
        public bool use_screen_refraction;
        public int pass_index;
    }

    [Serializable]
    public class BlenderNode
    {
        public long id;
        public string name;
        public string type; 
        public string bl_idname;
        public string label;
        public List<float> color;
        public List<float> location;
        public float width;
        public float height;
        public bool mute;
        public bool select;
        public List<string> tree_path;
        public List<BlenderSocket> inputs;
        public List<BlenderSocket> outputs;
        public JObject properties; 
        public string image;  
    }

    [Serializable]
    public class BlenderSocket
    {
        public string name;
        public string type;
        public bool is_linked;
        public bool hide_value;
        public JToken default_value; 
    }

    [Serializable]
    public class BlenderLink
    {
        public long from_id;
        public string from_output_name;
        public long to_id;
        public string to_input_name;
    }
    
    public class ParsedBlenderNode
    {
        public long Id;
        public string Name;
        public string Type;  
        public Vector2 Location;
        public Dictionary<string, ParsedSocket> Inputs = new Dictionary<string, ParsedSocket>();
        public Dictionary<string, ParsedSocket> Outputs = new Dictionary<string, ParsedSocket>();
        public JObject Properties; 
        public string ImagePath;
        public Color? ColorValue;   
        public float? FloatValue; 
        public string MathOperation; 
        public bool UseClamp; 
        public string BlendType;   
    }

    public class ParsedSocket
    {
        public string Name;
        public string Type; 
        public object DefaultValue;
        public bool IsLinked;
        public ParsedBlenderNode LinkedFromNode;
        public string LinkedFromOutput;
    }

    public class ParsedLink
    {
        public ParsedBlenderNode FromNode;
        public string FromOutput;
        public ParsedBlenderNode ToNode;
        public string ToInput;
    }

    public class BlenderGraphData
    {
        public string MaterialName;
        public Dictionary<long, ParsedBlenderNode> NodesById = new Dictionary<long, ParsedBlenderNode>();
        public List<ParsedLink> Links = new List<ParsedLink>();
        public ParsedBlenderNode OutputNode;
    }
    
    public static class BlenderGraphParser
    {
        public static BlenderGraphData ParseFromJson(string jsonFilePath)
        {
            Debug.Log($"[BlenderGraphParser] Loading JSON from: {jsonFilePath}");
            if (!File.Exists(jsonFilePath))
            {
                Debug.LogError($"JSON file not found: {jsonFilePath}");
                return null;
            }

            string jsonContent = File.ReadAllText(jsonFilePath);
            var jsonData = JsonConvert.DeserializeObject<BlenderGraphJson>(jsonContent);
            if (jsonData == null)
            {
                Debug.LogError("Failed to deserialize JSON");
                return null;
            }
            
            FileLogger.Log($"Nodes count: {jsonData.nodes.Count}");
            foreach (var node in jsonData.nodes)
            {
                FileLogger.Log($"  Node: id={node.id}, name='{node.name}', type='{node.type}'");
            }

            FileLogger.Log($"Links count: {jsonData.links.Count}");
            foreach (var link in jsonData.links)
            {
                FileLogger.Log($"  Link: {link.from_id} -> {link.to_id} ({link.from_output_name} -> {link.to_input_name})");
            }

            var graphData = new BlenderGraphData();
            graphData.MaterialName = jsonData.material?.name ?? "Unknown";

            Debug.Log($"[BlenderGraphParser] Found {jsonData.nodes.Count} nodes in JSON");

            foreach (var blNode in jsonData.nodes)
            {
                Debug.Log($"  Node: id={blNode.id}, name='{blNode.name}', type='{blNode.type}'");
                var parsed = new ParsedBlenderNode
                {
                    Id = blNode.id,
                    Name = blNode.name,
                    Type = blNode.type,
                    Location = blNode.location != null && blNode.location.Count >= 2
                        ? new Vector2(blNode.location[0], blNode.location[1])
                        : Vector2.zero,
                    Properties = blNode.properties,
                    ImagePath = blNode.image
                };

                if (blNode.inputs != null)
                {
                    foreach (var socket in blNode.inputs)
                    {
                        parsed.Inputs[socket.name] = new ParsedSocket
                        {
                            Name = socket.name,
                            Type = socket.type,
                            DefaultValue = socket.default_value,
                            IsLinked = socket.is_linked
                        };
                    }
                }
                if (blNode.outputs != null)
                {
                    foreach (var socket in blNode.outputs)
                    {
                        parsed.Outputs[socket.name] = new ParsedSocket
                        {
                            Name = socket.name,
                            Type = socket.type,
                            DefaultValue = socket.default_value,
                            IsLinked = socket.is_linked
                        };
                    }
                }

                ExtractNodeParameters(parsed, blNode);

                graphData.NodesById[blNode.id] = parsed;

                if (blNode.type == "OUTPUT_MATERIAL")
                    graphData.OutputNode = parsed;
                
                Debug.Log($"    Inputs: {blNode.inputs?.Count ?? 0}, Outputs: {blNode.outputs?.Count ?? 0}");
            }

            foreach (var link in jsonData.links)
            {
                if (!graphData.NodesById.TryGetValue(link.from_id, out var fromNode))
                {
                    Debug.LogWarning($"Link from unknown node id {link.from_id}");
                    continue;
                }
                if (!graphData.NodesById.TryGetValue(link.to_id, out var toNode))
                {
                    Debug.LogWarning($"Link to unknown node id {link.to_id}");
                    continue;
                }

                var parsedLink = new ParsedLink
                {
                    FromNode = fromNode,
                    FromOutput = link.from_output_name,
                    ToNode = toNode,
                    ToInput = link.to_input_name
                };
                graphData.Links.Add(parsedLink);

                if (toNode.Inputs.TryGetValue(link.to_input_name, out var toSocket))
                {
                    toSocket.IsLinked = true;
                    toSocket.LinkedFromNode = fromNode;
                    toSocket.LinkedFromOutput = link.from_output_name;
                }
                if (fromNode.Outputs.TryGetValue(link.from_output_name, out var fromSocket))
                {
                    fromSocket.IsLinked = true;
                }
            }

            Debug.Log($"[BlenderGraphParser] Parsed {graphData.NodesById.Count} nodes, {graphData.Links.Count} links");
            return graphData;
        }

        private static void ExtractNodeParameters(ParsedBlenderNode parsed, BlenderNode source)
        {
            switch (parsed.Type)
            {
                case "RGB":
                    var colorSocket = source.outputs?.FirstOrDefault(s => s.name == "Color");
                    Color? extractedColor = null;
                    if (colorSocket?.default_value is JArray arr && arr.Count >= 3)
                    {
                        extractedColor = new Color(
                            (float)arr[0], (float)arr[1], (float)arr[2],
                            arr.Count > 3 ? (float)arr[3] : 1f
                        );
                    }
                    else if (colorSocket?.default_value is JValue jVal && jVal.Type == JTokenType.String)
                    {
                        FileLogger.LogWarning($"  RGB node '{parsed.Name}' has non-numeric default_value, using white color.");
                        extractedColor = Color.white;
                    }
                    else
                    {
                        extractedColor = Color.white;
                    }
                    if (extractedColor.HasValue)
                        parsed.ColorValue = extractedColor.Value;
                    break;

                case "VALUE":
                    if (source.outputs != null)
                    {
                        var valSocket = source.outputs.FirstOrDefault(s => s.name == "Value");
                        if (valSocket?.default_value != null)
                        {
                            parsed.FloatValue = Convert.ToSingle(valSocket.default_value);
                        }
                    }
                    break;

                case "MATH":
                    if (source.properties != null)
                    {
                        var op = source.properties["operation"];
                        if (op != null) parsed.MathOperation = op.ToString();
                        var clamp = source.properties["use_clamp"];
                        if (clamp != null) parsed.UseClamp = clamp.Value<bool>();
                    }
                    break;

                case "MIX_RGB":
                    if (source.properties != null)
                    {
                        var blend = source.properties["blend_type"];
                        if (blend != null) parsed.BlendType = blend.ToString();
                    }
                    break;

                case "TEX_IMAGE":
                    if (!string.IsNullOrEmpty(source.image))
                        parsed.ImagePath = source.image;
                    break;

            }
        }
    }
}