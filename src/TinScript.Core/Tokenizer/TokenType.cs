using System;
using System.Collections.Generic;
using System.Text;

namespace TinScript.Core.Tokenizer;

public enum TokenType
{
    LParen,

    RParen,

    LBrace,

    RBrace,

    LSquare,

    RSquare,

    Comma,

    Dot,

    Semicolon,
    Add,

    Subtract,

    Multiply,

    Divide,

    Modulo,
    Exclamation,

    NotEqual,

    Assign,

    Equal,

    Greater,
    GreaterEqual,

    Less,

    LessEqual,

    Identifier,

    String,

    Number,

    True,

    False,

    Import,
    Var, Const,
    If, Else,
    While,
    Fn, Return,
    Try, Catch, Finally, Throw,

    Eof
}

