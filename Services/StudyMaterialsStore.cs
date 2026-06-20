using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using PlacementAI.API.Models;

namespace PlacementAI.API.Services
{
    public class StudyMaterialsStore
    {
        private static readonly object LockObj = new object();
        private static readonly string FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "study_materials.json");

        private static List<StudyMaterial> LoadFromFile()
        {
            lock (LockObj)
            {
                if (!File.Exists(FilePath))
                {
                    // Seed defaults if empty
                    var defaults = new List<StudyMaterial>
                    {
                        new StudyMaterial
                        {
                            Id = Guid.NewGuid(),
                            Title = "Quantitative Aptitude Formulas Cheat Sheet",
                            Module = "Aptitude",
                            Category = "Formula Sheets",
                            FilePath = "/uploads/materials/Aptitude_Formulas_Cheat_Sheet.pdf",
                            FileName = "Aptitude_Formulas_Cheat_Sheet.pdf",
                            FileSize = 120450,
                            UploadedAt = DateTime.UtcNow.AddDays(-10)
                        },
                        new StudyMaterial
                        {
                            Id = Guid.NewGuid(),
                            Title = "TCS NQT Quant Previous Year Solved Paper (2024)",
                            Module = "Aptitude",
                            Category = "Previous Papers",
                            FilePath = "/uploads/materials/TCS_NQT_Quant_2024.pdf",
                            FileName = "TCS_NQT_Quant_2024.pdf",
                            FileSize = 890300,
                            UploadedAt = DateTime.UtcNow.AddDays(-5)
                        },
                        new StudyMaterial
                        {
                            Id = Guid.NewGuid(),
                            Title = "Dynamic Programming Patterns & Cheat Sheet",
                            Module = "Coding",
                            Category = "Formula Sheets",
                            FilePath = "/uploads/materials/DP_Patterns_Cheat_Sheet.pdf",
                            FileName = "DP_Patterns_Cheat_Sheet.pdf",
                            FileSize = 345000,
                            UploadedAt = DateTime.UtcNow.AddDays(-8)
                        },
                        new StudyMaterial
                        {
                            Id = Guid.NewGuid(),
                            Title = "Google OA LeetCode Medium Solved Solutions",
                            Module = "Coding",
                            Category = "Company Prep",
                            FilePath = "/uploads/materials/Google_OA_Solved_2025.pdf",
                            FileName = "Google_OA_Solved_2025.pdf",
                            FileSize = 1450200,
                            UploadedAt = DateTime.UtcNow.AddDays(-2)
                        },
                        new StudyMaterial
                        {
                            Id = Guid.NewGuid(),
                            Title = "SQL Indexing & Query Tuning Guide",
                            Module = "Technical",
                            Category = "Formula Sheets",
                            FilePath = "/uploads/materials/SQL_Indexing_Guide.pdf",
                            FileName = "SQL_Indexing_Guide.pdf",
                            FileSize = 450120,
                            UploadedAt = DateTime.UtcNow.AddDays(-6)
                        },
                        new StudyMaterial
                        {
                            Id = Guid.NewGuid(),
                            Title = "Operating Systems & Memory Management Notes",
                            Module = "Technical",
                            Category = "Formula Sheets",
                            FilePath = "/uploads/materials/OS_Memory_Management.pdf",
                            FileName = "OS_Memory_Management.pdf",
                            FileSize = 720300,
                            UploadedAt = DateTime.UtcNow.AddDays(-1)
                        }
                    };
                    File.WriteAllText(FilePath, JsonSerializer.Serialize(defaults));
                    return defaults;
                }

                try
                {
                    var json = File.ReadAllText(FilePath);
                    return JsonSerializer.Deserialize<List<StudyMaterial>>(json) ?? new List<StudyMaterial>();
                }
                catch
                {
                    return new List<StudyMaterial>();
                }
            }
        }

        private static void SaveToFile(List<StudyMaterial> list)
        {
            lock (LockObj)
            {
                File.WriteAllText(FilePath, JsonSerializer.Serialize(list));
            }
        }

        public List<StudyMaterial> GetByModule(string module)
        {
            var list = LoadFromFile();
            return list.Where(m => m.Module.Equals(module, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public void Add(StudyMaterial material)
        {
            var list = LoadFromFile();
            list.Add(material);
            SaveToFile(list);
        }

        public bool Delete(Guid id)
        {
            var list = LoadFromFile();
            var target = list.FirstOrDefault(m => m.Id == id);
            if (target != null)
            {
                list.Remove(target);
                SaveToFile(list);
                
                // Also clean up local file if it exists
                try
                {
                    string webRootPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "wwwroot");
                    string fullPath = Path.Combine(webRootPath, target.FilePath.TrimStart('/'));
                    if (File.Exists(fullPath))
                    {
                        File.Delete(fullPath);
                    }
                }
                catch { }

                return true;
            }
            return false;
        }
    }
}
