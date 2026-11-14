using System;
using System.Collections.Generic;
using System.Security.Cryptography.X509Certificates;

public class Scripture
{
    private Reference _reference;
    private List<Word> _words;
    
    public Scripture(Reference reference, string text)
    {
        _reference = reference;
        _words = new List<Word>();

        string[] wordsArray = text.Split(' ');
        foreach (string WordText in wordsArray)
        {
            _words.Add(new Word(WordText));
        }
    
    }
    public bool IsCompletelyHidden()
    {
        foreach (Word word in _words)
        {
            if (!word.IsHidden())
            {
                return false;
            }
        }
        return true;
    }
    public string GetDisplayText()
    {
        string displayText =_reference.GetDisplayText() + "\n";

        foreach (Word word in _words)
        {
            displayText = displayText + word.GetDisplayText() + " ";
        }
        return displayText;
    }
    public void HideRandomWords(int numberToHide)
    {
        Random randomGenerator = new Random();

        for (int i = 0; i<numberToHide; i++)
        {
            if (IsCompletelyHidden())
            {
                break;
            }
            int randomIndex = randomGenerator.Next(_words.Count);
            Word randomWord = _words[randomIndex];

            while(randomWord.IsHidden())
            {
                randomIndex = randomGenerator.Next(_words.Count);
                randomWord = _words[randomIndex];
            }
            randomWord.Hide();
        }
        
    }
        
}
