using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WhatShouldIWote
{
    public class VoteDecider
    {
        private  char[] _parties; 
        private int _noParties;
        private static Random _random = new Random();
        public VoteDecider(char[] partyArray)
        {
            _noParties = partyArray.Length;
            _parties = partyArray; 
        }
        
        public char ToVote()
        {
            return _parties[ _random.Next(0, _noParties) ];
        }

    }
}
