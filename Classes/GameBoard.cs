using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Connect4
{
    public class GameBoard
    {
        //Number of rows on the board
        private int rows;
        //Number of columns on the board 
        private int columns;
        //2D array that holds all the Cell objects
        private Cell[,] grid;

        //Constructor-Sets up board with provided number of rows and colums
        public GameBoard(int rows, int columns)
        {
            //Store row and column values
            this.rows = rows;
            this.columns = columns;

            //Create 2D array (grid) of Cell objects
            grid = new Cell[rows, columns];

            //Lopps through every position on the board and create a new Cell object for each spot
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    grid[r, c] = new Cell(r, c);
                }
            }
        }
        //Method allows player to drop their disc into a specifc column 
        public bool DropDisc(int column, Player player)
        {
            /// <summary>
            /// Attempts to drop a disc into the specified column.
            /// </summary>
           /// True if the disc is placed successfully; 
            /// False if the column is full. 
            int row = getAvailableRow(column);

            //if now rows available or column is full, return false 
            if (row == -1) return false;

            //Otherwise set the owner of that cell to the player 
            grid[row, column].setOwner(player);

            return true;
        }

        //Checks if any players has won the game 
        //public Player CheckWinner()
        //{
        //    return null;
        //}
        // Returns the player who owns a specific cell
        public Player GetCellOwner(int row, int column)
        {
            return grid[row, column].getOwner();
        }

        /// <summary>
        /// Checks if the entire board is full, meaning no more moves can be made.
        /// </summary>
        /// <returns>True if the board is full, otherwise false.</returns>
        public bool isFull()
        {
            //go through columns to see if there is space 
            for (int c = 0; c < columns; c++)
            {
                //if any column still has an available row, its not full yet
                if (getAvailableRow(c) != -1)
                    return false;
            }
            //if no space in columns left, board is full
            return true;
        }

        /// <summary>
        /// Resets all cells on the board by removing player ownership.
        /// </summary> 
        public void Reset()
        {
            //Loop through every cell in the grid
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < columns; c++)
                {
                    //set the owner to null if no player 
                    grid[r, c].setOwner(null);
                }
            }
        }
        /// <summary>
        /// Finds the lowest available (empty) row in the given column.
        /// </summary>
        /// The row index if available;
        /// -1 if the column is full.
        public int getAvailableRow(int column)
        {
            //loop from bottom (row -1) to top (0)
            for (int r = rows - 1; r >= 0; r--)
            {
                //if cell is empty, return this row index
                if (grid[r, column].isEmpty())
                    return r;
            }
            //if none are empty, return -1 (column full)
            return -1;
        }

        /// <summary>
        /// Remove the top disc from a column (for CPU to simulate future move)
        /// </summary>
        /// <param name="column"></param>
        public void UndoMove (int column)
        { 
            //loop to find the first not empty cell
            for (int r = 0; r < rows; r++)
            {
                if (!grid[r, column].isEmpty())
                {
                    grid[r, column].setOwner(null); //Remove owner
                    return;
                }
            }
        }

        /// <summary>
        /// //Check valid moves without modifying the board
        /// </summary>
        /// <param name="column"></param>
        /// <returns></returns>
        public bool IsColumnValid(int column)
        {
            return getAvailableRow(column) != -1;
        }

        /// <summary>
        /// Checks the entire board for a winning connect-4 pattern.
        /// Scans horizontally, vertically, and both diagonal directions.
        /// </summary>
        /// The Player who has won, or null if no winner exists yet.
        public Player CheckWinner()
        {
            // Check Horizontally (left to right)
            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c <= columns - 4; c++)
                {
                    Player currentPlayer = grid[r, c].getOwner();
                    if (currentPlayer != null &&
                        currentPlayer == grid[r, c + 1].getOwner() &&
                        currentPlayer == grid[r, c + 2].getOwner() &&
                        currentPlayer == grid[r, c + 3].getOwner())
                    {
                        return currentPlayer;
                    }
                }
            }

            // Check Vertically from top to bottom
            for (int c = 0; c < columns; c++)
            {
                for (int r = 0; r <= rows - 4; r++)
                {
                    Player currentPlayer = grid[r, c].getOwner();
                    if (currentPlayer != null &&
                        currentPlayer == grid[r + 1, c].getOwner() &&
                        currentPlayer == grid[r + 2, c].getOwner() &&
                        currentPlayer == grid[r + 3, c].getOwner())
                    {
                        return currentPlayer;
                    }
                }
            }

            // Check Diagonally from top-left to bottom-right
            for (int r = 0; r <= rows - 4; r++)
            {
                for (int c = 0; c <= columns - 4; c++)
                {
                    Player currentPlayer = grid[r, c].getOwner();
                    if (currentPlayer != null &&
                        currentPlayer == grid[r + 1, c + 1].getOwner() &&
                        currentPlayer == grid[r + 2, c + 2].getOwner() &&
                        currentPlayer == grid[r + 3, c + 3].getOwner())
                    {
                        return currentPlayer;
                    }
                }
            }

            // Check Diagonally from bottom-left to top-right
            for (int r = 3; r < rows; r++)
            {
                for (int c = 0; c <= columns - 4; c++)
                {
                    Player currentPlayer = grid[r, c].getOwner();
                    if (currentPlayer != null &&
                        currentPlayer == grid[r - 1, c + 1].getOwner() &&
                        currentPlayer == grid[r - 2, c + 2].getOwner() &&
                        currentPlayer == grid[r - 3, c + 3].getOwner())
                    {
                        return currentPlayer;
                    }
                }
            }

            // No winner yet
            return null;

        }
    }
}

