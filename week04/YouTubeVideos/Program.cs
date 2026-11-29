using System;
using System.Diagnostics.Metrics;
using System.Runtime;

class Program
{
    static void Main(string[] args)
    {
        Youtube youtube = new Youtube();
        youtube.AddVideo("Emmanuel is a bad boy", 13.99f);
        youtube.AddCommentToVideo("Emmanuel is a bad boy", "Raphael", "I know right");
        youtube.AddCommentToVideo("Emmanuel is a bad boy","Sewa","Tell me about it");
        youtube.AddCommentToVideo("Emmanuel is a bad boy","Jibola","Yooooooo");

        youtube.AddVideo("You can be Better", 45.99f);
        youtube.AddCommentToVideo("You can be Better", "Riski", "Yessssssss");
        youtube.AddCommentToVideo("You can be Better","Olumide","We both can be better");
        youtube.AddCommentToVideo("You can be Better","Raphael","Let's gooooo");

        youtube.AddVideo("Olumide Loves Coding", 22.00f);
        youtube.AddCommentToVideo("Olumide Loves Coding", "Olumide", "Of Course, Why wouldn't I? 😜");
        youtube.AddCommentToVideo("Olumide Loves Coding","Raphael","Why wouldn't it");
        youtube.AddCommentToVideo("Olumide Loves Coding","Olumide","100 supporting Raphael");

        youtube.AddVideo("I can fly", 10.00f);
        youtube.AddCommentToVideo("I can fly", "Ogoluwa", "Are you sure? 😂");
        youtube.AddCommentToVideo("I can fly", "Olumide", "Bro is propably gonna kill himself");
        youtube.AddCommentToVideo("I can fly","Raphael","Yikes");

        youtube.AddVideo("GTA 6 Gameplay", 16.56f);
        youtube.AddCommentToVideo("GTA 6 Gameplay", "Raphael", "Tell Me about it! 🙄");
        youtube.AddCommentToVideo("GTA 6 Gameplay", "Olumide", "Bird Man 😂😭");
        youtube.AddCommentToVideo("GTA 6 Gameplay","Ogoluwa","Hahaha");

        youtube.AddVideo("Bike Riders", 30.00f);
        youtube.AddCommentToVideo("Bike Riders", "Olumide", "They're so fast tho");
        youtube.AddCommentToVideo("Bike Riders","Ogoluwa","Speed up!!!!!!!");
        youtube.AddCommentToVideo("Bike Riders","Rapahael","Thrilling!!!!!!");

        youtube.AddVideo("Fire Fighters", 25.25f);
        youtube.AddCommentToVideo("Fire Fighters", "Raphael", "Fireeeeeeeee🔥");
        youtube.AddCommentToVideo("Fire Fighters","Olumide","AAAAAAAHHHHH!!!!");
        youtube.AddCommentToVideo("Fire Fighters","Ogoluwa","Everyone runnnnn!!!!");

        youtube.DisplayVideos();

    }
}