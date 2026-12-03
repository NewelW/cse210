using System;

class Program
{
    static void Main(string[] args)
    {
        Console.WriteLine("Youtube Videos!\n----------------------");

        Comment firstCommentor = new Comment
        {
            _author = "@IMALWAYSFIRST",
            _comment = "First!"
        };

        Video video1 = new Video
        {
            _title = "Wolfgang Amadeus Mozart: Fantasie f moll KV 608",
            _author = "@Prinzipal67",
            _length = 706
        };
        Comment comment2 = new Comment
        {
            _author = "@mrknesiah",
            _comment = "When the fugue begins 0:43  Incredibly talented organist to be able to take this piece at the right pace."
        };
        Comment comment3 = new Comment
        {
            _author = "@noelbolingbroke-kent3009",
            _comment = "This wonderful piece was written at the very end of Mozart's life."
        };
        Comment comment4 = new Comment
        {
            _author = "@peterstilton9086",
            _comment = "This is very sensitive to Mozart's musical character. Thanks so much for the inset so we can follow the pedal action."
        };
        video1._comments = [firstCommentor, comment2, comment3, comment4];

        Video video2 = new Video
        {
            _title = "Johann Sebastian Bach: Toccata und Fuge F-Dur",
            _author = "Prinzipal67",
            _length = 783
        };
        Comment comment1 = new Comment
        {
            _author = "@louislamonte334 ",
            _comment = "You are an inspiration and motivation to me as a beginning organist!"
        };
        Comment comment5 = new Comment
        {
            _author = "@Me",
            _comment = "IS NOT YOU"
        };
        Comment comment6 = new Comment
        {
            _author = "@Baba",
            _comment = "IS YOU"
        };
        Comment comment7 = new Comment
        {
            _author = "@The_Fortnight_Gamer",
            _comment = "The fortnight Minecraft phase goes with this piece."
        };
        video2._comments = [firstCommentor, comment1, comment5, comment6, comment7];

        Video video3 = new Video
        {
            _title = "Space Invaders Extreme -Audio Cluster- (2008) - FULL SOUNDTRACK",
            _author = "takoinvader",
            _length = 4320
        };
        Comment comment8 = new Comment
        {
            _author = "@FunGamerFever",
            _comment = "I miss this game so much"
        };
        Comment comment9 = new Comment
        {
            _author = "@ikagura",
            _comment = "I'm shocked it's not from Q? entertainment."
        };
        Comment comment10 = new Comment
        {
            _author = "@masterbomb8558",
            _comment = "❤️"
        };
        video3._comments = [firstCommentor, comment8, comment9, comment10];

        List<Video> videos = [video1, video2, video3];

        foreach (Video video in videos)
        {
            video.Display();
            Console.WriteLine("----------------------");
        }
    }
}