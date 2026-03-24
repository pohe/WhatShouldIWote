// See https://aka.ms/new-console-template for more information
using WhatShouldIWote;

Console.WriteLine("Hello, World!");


char[] parties = new char[] { 'A', 'B', 'C', 'M', 'F', 'Z' };

VoteDecider vd = new VoteDecider(parties);

Console.WriteLine($"You shoud vote {vd.ToVote()}" );