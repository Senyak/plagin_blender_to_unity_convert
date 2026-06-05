using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using UnityEngine;

namespace UnityShaderGraphExporter
{
    public static class GuidGenerator
    {
        public static string NewGuid() => Guid.NewGuid().ToString("N");
    }

    public static class SlotType
    {
        public const int Input = 0;
        public const int Output = 1;
    }

    public static class StageCapability
    {
        public const int Vertex = 1;
        public const int Fragment = 2;
        public const int All = 3;
    }

    public static class Space
    {
        public const int Object = 0;
        public const int World = 1;
        public const int Tangent = 3;
    }
}