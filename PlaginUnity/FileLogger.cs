using System;
using System.IO;
using UnityEngine;

namespace UnityShaderGraphExporter
{
    public static class FileLogger
    {
        private static StreamWriter _writer;
        private static string _logFilePath;

        public static void Initialize(string logFilePath)
        {
            _logFilePath = logFilePath;
            try
            {
                string directory = Path.GetDirectoryName(logFilePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                    Directory.CreateDirectory(directory);

                _writer = new StreamWriter(logFilePath, false) { AutoFlush = true };
                Log($"Log initialized at {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                Log($"Log file: {logFilePath}");
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to initialize file logger: {e.Message}");
                _writer = null;
            }
        }

        public static void Log(string message)
        {
            Debug.Log(message);
            _writer?.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
        }

        public static void LogWarning(string message)
        {
            Debug.LogWarning(message);
            _writer?.WriteLine($"[{DateTime.Now:HH:mm:ss}] WARNING: {message}");
        }

        public static void LogError(string message)
        {
            Debug.LogError(message);
            _writer?.WriteLine($"[{DateTime.Now:HH:mm:ss}] ERROR: {message}");
        }

        public static void Close()
        {
            if (_writer != null)
            {
                Log("Closing log file.");
                _writer.Close();
                _writer = null;
            }
        }
    }
}