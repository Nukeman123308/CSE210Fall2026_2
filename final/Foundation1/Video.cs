using System;
using System.Collections.Generic;

public class Video
{
    private string _title;
    private string _author;
    private int _lengthSeconds;
    private List<Comment> _comments = new List<Comment>();

    public Video(string title, string author, int lengthSeconds)
    {
        _title = title;
        _author = author;
        _lengthSeconds = lengthSeconds;
    }

    public void AddComment(Comment comment)
    {
        _comments.Add(comment);
    }

    public int GetCommentCount()
    {
        return _comments.Count;
    }

    public string GetDisplayText()
    {
        List<string> lines = new List<string>
        {
            $"Title: {_title}",
            $"Author: {_author}",
            $"Length: {_lengthSeconds} seconds",
            $"Comments: {GetCommentCount()}"
        };

        foreach (Comment comment in _comments)
        {
            lines.Add(comment.GetDisplayText());
        }

        return string.Join(Environment.NewLine, lines);
    }
}