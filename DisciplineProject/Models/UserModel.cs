using System.Text.Json.Serialization;

namespace DisciplineProject.Models
{
    public class UserModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Login { get; set; }
        public string Password { get; set; }
        public DateTime Created_at { get; set; }
        public DateTime Updated_at { get; set; }
        [JsonIgnore] // Diretiva para ignorar a propriedade Tasks na serialização JSON
        public ICollection<TaskModel> Tasks { get; set; }
    }
}
