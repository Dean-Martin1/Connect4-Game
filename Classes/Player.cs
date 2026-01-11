using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Connect4
{
    //Reresent a player
    public class Player
    { 
        //The name of the player
        private string name;
        // the color assigned to the player's pieces
        private Brush color;
        //Tell whetere it is the player's turn
        private bool isTurn;

        //initializes a new player with a name and color
        public Player(string name, Brush color)
        {
            this.name = name;
            this.color = color;         
        }

        // Switches player's turn
        public void ToggleTurn()
        { 
            isTurn = !isTurn;
        }

        // Return a name
        public string GetName()
        {
            return name;
        }

        //Return a Color
        public Brush GetColor() 
        { 
            return color;        
        }

        //Return a true if its the current player turn
        public bool IsTurn()
        { 
            return isTurn;       
        }
        
       
   
    }
}
