public class Video
{
    public string _title; 
    public string _author; 
    public int _length; 
    public List<Comment> _comments;

    public void Display()
    {
        Console.WriteLine($@"Video:
  Title: {_title}
  Author: {_author}
  Video Length: {_length} seconds
Comments: {_comments.Count()}");
        foreach(Comment comment in _comments)
        {
            comment.Display();
        }
    }
}
