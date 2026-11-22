using System;

public class Comment
{
    private string _text;
    private string _name;

    public Comment(string name,string text)
    {
        _text = text;
        _name = name;
    }

    public string GetDisplayText()
    {
        return $"{_name}: {_text}";
    }
    
}