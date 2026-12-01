namespace WebAppSelectList.Models
{
    public class Source
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool Selected { get; set; }
        public bool Disabled { get; set; }
    }
}
