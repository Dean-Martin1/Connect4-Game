using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Connect4
{
    //Cell Class represents a slot on the Connect4 board where player's disc can be placed. 
    public class Cell
    {
        //Variables 
        //Row position of this cell on the board
        private int row;
        //Column position of this cell on the board 
        private int columns;
        //Player who currently owns this cell (null if empty)
        private Player owner;

        //Constructor-called when a new cell is created 
        public Cell(int row, int columns)
        {
            this.row = row;
            this.columns = columns;
            //Empty by default
            this.owner = null;
        }

        //Retruns true if this cell is empty
        public bool isEmpty()
        {
            return owner== null;
        }

        public int checkAvailableCell(int row, int columns)
        {
            //If the cell has is empty or has no owner, return 1 to show its available
            //placeholder until real logic is in place
            if (isEmpty())
            {
                return 1;
            }
            else
            {
                //Otherwise return 0 to show its already filled
                return 0;
            }
        }

        //Returns the player who owns this cell or null if empty
        public Player getOwner()
        {
            return owner;
        }

        //Sets which player owns this cell when disc is dropped
        public void setOwner(Player player)
        {
            owner = player;
        }
    }
}
