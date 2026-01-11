using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Media;

namespace Connect4
{
    public class CPU:Player 
    {
        // Field to store the CPU's difficulty level
        private Random rng;
        public string Difficulty{ get; set; }

        //initializes a CPU player with a name, color, and difficulty level
        public CPU(string name, Brush color, string difficulty)
        : base(name, color)
        {
            Difficulty = difficulty;
            rng = new Random();
        }

        /// <summary>
        /// //Return the column index the CPU wants to play
        /// </summary>
        /// <param name="board"></param>
        /// <returns></returns>
        public int PickColumn(GameBoard board)
        {
            if(Difficulty == "Easy")
            {
                return GetRandomMove(board);
            }
            else 
            {
                return GetBestMove(board);
            }
            
        }

        /// <summary>
        /// //Easy Difficulty 
        /// </summary>
        /// <param name="board"></param>
        /// <returns></returns>
        private int GetRandomMove (GameBoard board)
        {
            List<int> validColumns = new List<int>();

            //Find all columns not full
            for (int c = 0; c < 7; c++)
            {
                if (board.IsColumnValid(c))
                    validColumns.Add(c);
            }

            //Pick one at random
            if (validColumns.Count > 0) 
            {
                return validColumns[rng.Next(validColumns.Count)];
            }

            return 0; 
        }

        /// <summary>
        /// //"Insane" Difficulty (---Logic---(Win > Block > Center > Random))
        /// </summary>
        /// <param name="board"></param>
        /// <returns></returns>
        private int GetBestMove(GameBoard board)
        {
            // 0. prep Find the real opponent object
            // We need the *actual* instance of the player to make CheckWinner() work correctly.
            Player opponent = GetOpponent(board);
            if (opponent == null)
            {
                // Fallback if board is empty (CPU goes first)
                Brush oppColor = (this.GetColor() == Brushes.Red) ? Brushes.Yellow : Brushes.Red;
                opponent = new Player("Simulation", oppColor);
            }

            // 1. offense Can I win right now?
            for (int c = 0; c < 7; c++)
            {
                if (board.IsColumnValid(c))
                {
                    board.DropDisc(c, this); // Simulate my move
                    if (board.CheckWinner() == this)
                    {
                        board.UndoMove(c);
                        return c; 
                    }
                    board.UndoMove(c);
                }
            }

            // 2. defense: Will the human win next turn? 
            // block Horizontal, Vertical
            for (int c = 0; c < 7; c++)
            {
                if (board.IsColumnValid(c))
                {
                    board.DropDisc(c, opponent); // Simulate opponent move
                    if (board.CheckWinner() == opponent)
                    {
                        board.UndoMove(c);
                        return c; // block 
                    }
                    board.UndoMove(c);
                }
            }

            // 3. preventive defense
            // Don't play in a column if it allows the opponent to win on top of my piece.
            List<int> safeColumns = new List<int>();
            for (int c = 0; c < 7; c++)
            {
                if (board.IsColumnValid(c))
                {
                    // If I play here...
                    board.DropDisc(c, this);

                    // ...can the opponent win immediately by playing on top of me?
                    // (We check the same column again for the opponent)
                    bool isBadMove = false;
                    if (board.IsColumnValid(c))
                    {
                        board.DropDisc(c, opponent);
                        if (board.CheckWinner() == opponent) isBadMove = true;
                        board.UndoMove(c); // Undo opponent
                    }

                    board.UndoMove(c); // Undo my move

                    if (!isBadMove) safeColumns.Add(c);
                }
            }

            // 4. STRATEGY: Pick Best Safe Move (Center > Near Center > Random)
            
            // If all moves are bad, we just have to pick one from all valid columns (we lost anyway)
            if (safeColumns.Count == 0)
            {
                for (int c = 0; c < 7; c++) if (board.IsColumnValid(c)) safeColumns.Add(c);
            }

            // Prefer Center (Col 3)
            if (safeColumns.Contains(3)) return 3;

            // Prefer Near Center (Col 2 or 4)
            if (safeColumns.Contains(2)) return 2;
            if (safeColumns.Contains(4)) return 4;

            // Pick random safe column
            return safeColumns[rng.Next(safeColumns.Count)];
        }

        // Helper to find the Human player object on the board
        private Player GetOpponent(GameBoard board)
        {
            // Scan the board for a piece that is not me.
            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < 7; c++)
                {
                    Player p = board.GetCellOwner(r, c);
                    if (p != null && p != this)
                    {
                        return p; // Found the human player!
                    }
                }
            }
            return null; // No opponent pieces on board yet
        }

    }
}
