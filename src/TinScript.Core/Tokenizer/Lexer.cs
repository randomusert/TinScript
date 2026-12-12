using System;
using System.Collections.Generic;
using System.Text;

namespace TinScript.Core.Tokenizer;

public sealed class Lexer(string input)
{
    private string _input = input;
    private int _position = 0;
    private int _start = 0;
    private int _line = 1;
}
