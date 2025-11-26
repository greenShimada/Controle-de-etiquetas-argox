using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

namespace ImpressoraArgox
{
    public class TemplateItem
    {
        public string Name { get; set; } = "";
        public string Content { get; set; } = "";
    }

    public class Templates
    {
        public static string templatePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "templates.json");
        private static List<TemplateItem> templates = new List<TemplateItem>();

        static Templates()
        {
            templates = LoadTemplatesDisco();
        }

        public static bool IsEmpty()
        {
            if (templates.Count == 0) return true;
            return false;
        }
        public static List<TemplateItem> GetAllTemplatesItems()
        {
            return templates;
        }

        public static IEnumerable<string> GetAllTemplateNames()
        {
            return templates.Select(t => t.Name);
        }
        public static bool TemplateExist(string name)
        {
            if (name == null) return false;
            return templates.Any(t => string.Equals(t.Name, name, StringComparison.Ordinal));
        }

        public static bool AddTemplate(string name, string content)
        {
            if (string.IsNullOrWhiteSpace(name)) return false;
            if (TemplateExist(name)) return false;

            templates.Add(new TemplateItem { Name = name, Content = content ?? "" });
            return true;
        }

        public static bool SetTemplateContent(string name, string content)
        {
            var item = templates.FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.Ordinal));
            if (item == null) return false;
            item.Content = content ?? "";
            return true;
        }

        public static string? GetTemplateContent(string name)
        {
            var item = templates.FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.Ordinal));
            return item?.Content;
        }

        public static bool ChangeTemplateName(string newName, string oldName)
        {
            if (string.IsNullOrWhiteSpace(newName)) return false;
            if (!TemplateExist(oldName)) return false;
            if (TemplateExist(newName)) return false; 

            var item = templates.First(t => string.Equals(t.Name, oldName, StringComparison.Ordinal));
            item.Name = newName;
            return true;
        }
        public static bool DeleteTemplate(string name)
        {
            var item = templates.FirstOrDefault(t => string.Equals(t.Name, name, StringComparison.Ordinal));
            if (item == null) return false;
            templates.Remove(item);
            return true;
        }
        public static List<TemplateItem> LoadTemplatesDisco()
        {
            try
            {
                if (!File.Exists(templatePath))
                {
                    CreateTemplateFileExample();
                }

                string json = File.ReadAllText(templatePath);
                var list = JsonSerializer.Deserialize<List<TemplateItem>>(json);
                return list ?? new List<TemplateItem>();
            }
            catch
            {
                return new List<TemplateItem>();
            }
        }

        public static void OverrideWithDiskData()
        {
            templates = LoadTemplatesDisco();
        }

        public static void CreateTemplateFileExample()
        {
            templates = new List<TemplateItem>
            {
                new TemplateItem { Name = "Exemplo", Content = "Texto padrão de exemplo para impressão." }
            };
            SaveTemplates();
        }

        public static void Salvar()
        {
            SaveTemplates();
        }

        private static void SaveTemplates()
        {
            try
            {
                string json = JsonSerializer.Serialize(templates, new JsonSerializerOptions { WriteIndented = true });
                File.WriteAllText(templatePath, json);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Erro ao Salvar templates: " + ex.Message);
            }
        }
        public static bool CompareTemplates()
        {
            var templatesDisco = LoadTemplatesDisco();

            if (templatesDisco.Count != templates.Count)
                return false;

            // comparar por nome e conteúdo (nomes únicos)
            var sortMem = templates.OrderBy(t => t.Name).ToList();
            var sortDisk = templatesDisco.OrderBy(t => t.Name).ToList();

            for (int i = 0; i < sortMem.Count; i++)
            {
                if (!string.Equals(sortMem[i].Name, sortDisk[i].Name, StringComparison.Ordinal))
                    return false;
                if (!string.Equals(sortMem[i].Content, sortDisk[i].Content, StringComparison.Ordinal))
                    return false;
            }

            return true;
        }

        public static void UpdateTemplateName(string oldName, string newName)
        {
            if (string.IsNullOrWhiteSpace(newName))
                return;

            if (templates.Any(t => t.Name.Equals(newName, StringComparison.OrdinalIgnoreCase)))
                return;

            var template = templates.FirstOrDefault(t => t.Name == oldName);
            if (template != null)
            {
                template.Name = newName;
             
            }
        }

        public static void UpdateTemplateContent(string name, string newContent)
        {
            var template = templates.FirstOrDefault(t => t.Name == name);
            if (template != null)
            {
                template.Content = newContent;
                
            }
        }
    }
}
