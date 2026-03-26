using Microsoft.Data.SqlClient;

namespace HW_3__18.Models
{
    public class BlogPostManager
    {
        private readonly string _connectionString;

        public BlogPostManager(string connectionString)
        {
            _connectionString = connectionString;
        }
        public List<BlogPosts> GetAllPosts()
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "Select * from BlogPosts";
            conn.Open();
            List<BlogPosts> posts = new List<BlogPosts>();
            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                posts.Add(new BlogPosts
                {
                    Id = (int)reader["Id"],
                    Title = (string)reader["Title"],
                    Content = (string)reader["Text"],
                    CreatedDate = (DateTime)reader["DateSubmited"]
                });
            }


            conn.Close();
            return posts;

        }
        public int GetRecentId()
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"Select Top 1 Id From BlogPosts 
                                Order by Date desc";
            conn.Open();
            int id = 0;
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                id = (int)cmd.ExecuteScalar();
            }

            return id;
        }
        public int GetCountForPosts()
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "Select Count(*) from BlogPosts";
            conn.Open();
            int count = 0;
            SqlDataReader reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                count = (int)cmd.ExecuteScalar();
            }

            return count;

        }
        public List<BlogPosts> GetThreePosts()
        {
            return GetTopThreePosts(1);
        }
        public List<BlogPosts> GetTopThreePosts(int topThree)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();

            cmd.CommandText = @"select * FROM BlogPosts
                                order by Date desc
                                OFFSET @page ROWS 
                                FETCH NEXT 3 ROWS ONLY";
            cmd.Parameters.AddWithValue("@page", (topThree - 1) * 3);
            List<BlogPosts> posts = new List<BlogPosts>();
            conn.Open();

            SqlDataReader reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                posts.Add(new BlogPosts
                {
                    Id = (int)reader["Id"],
                    Title = (string)reader["Title"],
                    Content = (string)reader["Text"],
                    CreatedDate = (DateTime)reader["DateSubmited"]
                });
            }


            conn.Close();

            return posts;

        }
        public int AddPost(BlogPosts post)
        {
            var conn = new SqlConnection(_connectionString);
            var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO BlogPosts (Title, Post, Date)
                                VALUES (@title, @post, @date);
                                SELECT SCOPE_IDENTITY";
            cmd.Parameters.AddWithValue("@title", post.Title);
            cmd.Parameters.AddWithValue("@post", post.Content);
            cmd.Parameters.AddWithValue("@date", DateTime.Now.ToShortDateString());

            conn.Open();
            cmd.ExecuteScalar();
            conn.Close();

            return post.Id;
        }
        public BlogPosts GetPostById(int id)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT * FROM BlogPosts
                                WHERE Id = @id";
            cmd.Parameters.AddWithValue("@id", id);

            conn.Open();
            SqlDataReader reader = cmd.ExecuteReader();
            BlogPosts post = new BlogPosts();
            if (reader.Read())
            {

                post.Id = (int)reader["Id"];
                post.Title = (string)reader["Title"];
                post.Content = (string)reader["Post"];
                post.CreatedDate = (DateTime)reader["DateSubmited"];

            }

            return post;
        }

        public void AddComment(Comment comment)
        {
            using var conn = new SqlConnection(_connectionString);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"INSERT INTO Comments (Author, Comment, BlogPostId)
                                VALUES (@author, @content, @postId)";
            cmd.Parameters.AddWithValue("@author", comment.CommenterName);
            cmd.Parameters.AddWithValue("@content", comment.Text);
            cmd.Parameters.AddWithValue("@postId", comment.BlogPostId);

            conn.Open();
            cmd.ExecuteNonQuery();
            conn.Close();

            BlogPosts post = GetPostById(comment.BlogPostId);
            post.Comments.Add(comment);
        }
    }
}
