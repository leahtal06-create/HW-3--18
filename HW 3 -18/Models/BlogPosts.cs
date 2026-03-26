using System.Xml.Linq;

namespace HW_3__18.Models
{
    public class BlogPosts
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Content { get; set; }
        public DateTime CreatedDate { get; set; }
        public List<Comment> Comments { get; set; } = new();
    }
    public class Comment
    {
        public int Id { get; set; }
        public string CommenterName { get; set; }
        public string Text { get; set; }
        public int BlogPostId { get; set; }
    }
}
