using System;
using System.Reflection.PortableExecutable;
using System.Transactions;

class Program
{
    static void Main(string[] args)
    {
        Video video1 = new Video("Learn C# Basics", "CodeWithSam", 600);
        video1.AddComment(new Comment("Ada", "Very Clear Explanation!"));
        video1.AddComment(new Comment("Tunde", "This helped me alot."));
        video1.AddComment(new Comment("Chioma","please make part 2."));

        Video video2 = new Video("Understanding Classes", "DevAmaka", 900);
        video2.AddComment(new Comment("Bola", "Great examples."));
        video2.AddComment(new Comment("Emeka", "Finally understood encapsulation."));
        video2.AddComment(new Comment("Zainab", "Subscribed!"));

        Video video3 = new Video("Build a Console App", "CodeWithSam", 1200);
        video3.AddComment(new Comment("Ife", "Followed along perfectly."));
        video3.AddComment(new Comment("Kunle", "Could you slow down a bit?"));
        video3.AddComment(new Comment("Ada", "Best tutorial this week."));

        List<Video> videos = new List<Video>();
        videos.Add(video1);
        videos.Add(video2);
        videos.Add(video3);

        foreach (Video video in videos)
        {
            video.Display();
        }
        
    }
    
}