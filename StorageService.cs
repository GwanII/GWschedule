using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;

namespace GWschedule
{
    public static class StorageService
    {
        private static readonly string FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "schedules.json");

        public static void Save(Dictionary<DateTime, List<TodoItem>> data)
        {
            string json = JsonConvert.SerializeObject(data, Formatting.Indented);
            File.WriteAllText(FilePath, json);
        }

        public static Dictionary<DateTime, List<TodoItem>> Load()
        {
            if (File.Exists(FilePath))
            {
                string json = File.ReadAllText(FilePath);
                return JsonConvert.DeserializeObject<Dictionary<DateTime, List<TodoItem>>>(json) ?? new Dictionary<DateTime, List<TodoItem>>();
            }
            return new Dictionary<DateTime, List<TodoItem>>();
        }
    }
}