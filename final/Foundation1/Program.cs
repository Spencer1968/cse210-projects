using System;

class Program
{
    static void Main(string[] args)
    {
        List<Video> videos = new List<Video>();

        Video video1 = new Video("Intro to C# Classes", "TechWithSpencer", 420);
        video1.AddComment(new Comment("Maya", "This made classes click for me."));
        video1.AddComment(new Comment("Liam", "Great pacing and clear examples!"));
        video1.AddComment(new Comment("Noah", "Thanks for explaining this!"));
        videos.Add(video1);

        Video video2 = new Video("Morning Mobility Routine", "FitDaily", 780);
        video2.AddComment(new Comment("Chloe", "Did this right after waking up."));
        video2.AddComment(new Comment("Ethan", "My back feels much better."));
        video2.AddComment(new Comment("Zoe", "Easy to follow along."));
        videos.Add(video2);

        Video video3 = new Video("Homemade Sourdough Basics", "Bakehouse", 1120);
        video3.AddComment(new Comment("Lucas", "Crumb shot looked amazing."));
        video3.AddComment(new Comment("Hannah", "Timing notes were super helpful."));
        video3.AddComment(new Comment("Owen", "Going to try this weekend."));
        videos.Add(video3);

        foreach (Video video in videos)
        {
            video.DisplayVideoDetails();
        }
    }
}