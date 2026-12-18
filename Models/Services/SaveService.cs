using BreakoutGame.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Text.Json;

namespace BreakoutGame.Services
{
    public class SaveService
    {

        private readonly String _filePath = Path.Combine(FileSystem.AppDataDirectory, "savedata.Json");




        public void Save(SaveData data)
        {

            try
            {
                string json = JsonSerializer.Serialize(data);
                File.WriteAllText(_filePath, json);

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Save Failed: {ex.Message}");
            }
        }

        public SaveData Load()
        {

            try
            {
                if (!File.Exists(_filePath))
                {

                    return new SaveData();
                    
                }

                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<SaveData>(json) ?? new SaveData();

            }
            catch (Exception ex)
            {
                Debug.WriteLine($"Load Failed {ex.Message}");
                return new SaveData();
            }

        }
    }
}

