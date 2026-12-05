using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("How to make a hand turkey", "George Washington", 120);
        video1.AddComment(new Comment("Taylor", "This recipe looks so fun!"));
        video1.AddComment(new Comment("Jon", "I am going to try this tonight."));
        video1.AddComment(new Comment("Gabe", "Looks complicated but I will try it!"));

        videos.Add(video1);

        Video video2 = new Video("The scariest rollercoaster", "Abraham Lincoln", 320);
        video2.AddComment(new Comment("May", "Wow, this looks so fun!"));
        video2.AddComment(new Comment("Gadiel", "I am so scared now"));
        video2.AddComment(new Comment("Steve", "Don't watch this at night!"));

        videos.Add(video2);

        Video video3 = new Video("The top 10 coolest waterbottles", "George Bush", 320);
        video3.AddComment(new Comment("Maria", "Now I am thursty for water!"));
        video3.AddComment(new Comment("Sarah", "I want an Owala"));
        video3.AddComment(new Comment("Sam", "Great video, I want to buy one of these!"));

        videos.Add(video3);

        foreach (Video video in videos)
        {
            Console.WriteLine($"Title: {video.Title}");
            Console.WriteLine($"Author: {video.Author}");
            Console.WriteLine($"Length: {video.Length} seconds");
            Console.WriteLine($"Number of comments: {video.GetCommentCount()}");
            Console.WriteLine("Comments:");

            foreach (Comment comment in video.GetComments())
            {
                Console.WriteLine($"{comment.Name}: {comment.Text}");
            }

            Console.WriteLine();
        }

    }
}