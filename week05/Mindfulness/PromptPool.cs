using System;
using System.Collections.Generic;

// Select texts at random, without repeating any, until all of them have been used.
class PromptPool
{
    private List<string> _all;
    private List<string> _remaining = new List<string>();
    private Random _random = new Random();

    public PromptPool(List<string> prompts)
    {
        _all = prompts;
    }

    public string GetRandom()
    {
        if (_remaining.Count == 0)
        {
            _remaining = new List<string>(_all);
        }
        int index = _random.Next(_remaining.Count);
        string chosen = _remaining[index];
        _remaining.RemoveAt(index);
        return chosen;
    }
}
