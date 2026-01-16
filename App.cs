using System;
using System.Collections.Generic;
using Bloggy.Demo.Domain;

namespace Bloggy.Demo
{
    public class App
    {
        DataAccess _dataAccess = new DataAccess();

        public void Run()
        {
            PageMainMenu();
        }

        private void PageMainMenu()
        {
            Header("Main menu");

            ShowAllBlogPostsBrief();

            WriteLine("Select task?");
            WriteLine("a) Main menu");
            WriteLine("b) Create a blog post");
            WriteLine("c) Update a blog post");
            WriteLine("d) Delete a blog post");

            ConsoleKey command = Console.ReadKey(true).Key;

            if (command == ConsoleKey.A)
                PageMainMenu();

            if (command == ConsoleKey.B)
                PageCreatePost();

            if (command == ConsoleKey.C)
                PageUpdatePost();

            if (command == ConsoleKey.D)
                PageDeletePost();
        }

        private void PageCreatePost()
        {
            Header("Create");

            Write("Title: ");
            string title = Console.ReadLine();

            Write("Author: ");
            string author = Console.ReadLine();

            BlogPost blogPost = new BlogPost();
            blogPost.Title = title;
            blogPost.Author = author;

            _dataAccess.CreateNewBlogPost(blogPost);

            Write("Successfully created blog post");
            Console.ReadKey();
            PageMainMenu();
        }

        private void PageUpdatePost()
        {
            Header("Update");

            ShowAllBlogPostsBrief();

            Write("Which blog post do you want to update? ");

            int postId = int.Parse(Console.ReadLine());

            BlogPost blogpost = _dataAccess.GetPostById(postId);

            WriteLine("Current title is: " + blogpost.Title);

            Write("Enter new title: ");

            string newTitle = Console.ReadLine();

            blogpost.Title = newTitle;

            _dataAccess.UpdateBlogPost(blogpost);

            Write("Blog post is updated.");
            Console.ReadKey();
            PageMainMenu();
        }

        private void PageDeletePost()
        {
            Header("Delete");

            ShowAllBlogPostsBrief();

            Write("Which blog post do you want to delete? ");

            int postId = int.Parse((Console.ReadLine()).Trim());

            _dataAccess.DeleteBlogPost(postId);

            Write("Successfully deleted blog post");
            Console.ReadKey();
            PageMainMenu();
        }

        private void ShowAllBlogPostsBrief()
        {
            List<BlogPost> list = _dataAccess.GetAllBlogPostsBrief();

            foreach (BlogPost bp in list)
            {
                WriteLine(bp.Id.ToString().PadRight(5) + bp.Title.PadRight(50) + bp.Author.PadRight(20));
            }
            WriteLine();
        }

        private void Header(string text)
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine();
            Console.WriteLine(text.ToUpper());
            Console.WriteLine();
        }

        private void WriteLine(string text = "")
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.WriteLine(text);
        }

        private void Write(string text)
        {
            Console.ForegroundColor = ConsoleColor.White;
            Console.Write(text);
        }
    }
}
