using System;
using System.Collections.Generic;
using System.Net.Security;
using System.Text;

namespace Kortspil
{
    public enum Value { Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten, Jack, Queen, King , A}
    public enum Card { Hearts, Diamonds, Clubs , Spades }
    internal class Cards
    {

        public Value Value { get; }
        public Card Card { get; }

        public Cards(Value value , Card card )
        {
            Value = value;
            Card = card;


        }

        public override string ToString()
        {
            return $"{Value} of {Card}";
        }

    }
}
