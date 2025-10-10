using GymManagementSystem.DAL.Entities;
using System.Text.Json;

namespace GymManagementSystem.DAL.Data
{
    public class AppDbContextSeeding
    {
        public static bool SeesData(AppDbContext context)
        {
            bool hasPlan = context.Plans.Any();
            bool hasCategory = context.Categories.Any();
            if (hasCategory && hasPlan)
                return false;

            if (!hasPlan)
            {
                var plans = LoadDataFromJsonFile<Plan>("plans.json");
                if (plans.Any())
                    context.AddRange(plans);
            }
            if (!hasCategory)
            {
                var Categories = LoadDataFromJsonFile<Category>("categories.json");
                if (Categories.Any())
                    context.AddRange(Categories);
            }
            return context.SaveChanges() > 0;
        }

        public static List<T> LoadDataFromJsonFile<T>(string fileName)
        {
            var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot\\Files", fileName);
            if (!File.Exists(filePath))
                throw new FileNotFoundException();

            var data = File.ReadAllText(filePath);
            return JsonSerializer.Deserialize<List<T>>(data, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            }) ?? new List<T>();
        }
    }
}
