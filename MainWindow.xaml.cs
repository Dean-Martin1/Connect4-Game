using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.Windows.Media.Animation; // added for animation

namespace Connect4
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {        
        private string selectDifficulty = null; // Changed from "Easy" to null
        private int gameMode = -1; // Changed from 0 to -1        
        private bool isGameRunning = false;
        private GameBoard gameBoard;
        private Player player1;
        private Player player2;
        private Player currentPlayer;
        private CPU cpuPlayer;
        private CPU cpuPlayer1; // for CPU vs CPU
        private CPU cpuPlayer2; // for Human vs CPU or CPU vs CPU
        private bool isGameOver;
        public string aboutInfo = "Connect 4 Game Developed by\nAngel, Audy, Dean and Vaneessa\nFall 2025";
        private DispatcherTimer gameTimer;
        private TimeSpan elapsedTime;
        private Dictionary<string, int> winScores = new Dictionary<string, int>();        
        private bool isWithComputer = false;
        private MediaPlayer backgroundMusicPlayer = new MediaPlayer();
        private MediaPlayer sfxPlayer = new MediaPlayer();
        private bool soundEnabled = true;

        private Ellipse[,] cellEllipse;

        public MainWindow()
        {
            InitializeComponent();

            // This will now load the board visuals but not start the game/timer
            InitializeGame();

            //Display the information string in the LblDevInfo label
            tboxPlayer1.Text = "Player 1";
            tboxPlayer2.Text = "Player 2";
            // Check for null to prevent crash on startup
            if (currentPlayer != null) tboxCurrentPlayer.Text = currentPlayer.GetName();
            lblDevInfo.Content = aboutInfo;

        }


        /// <summary>
        /// Initializes a new game: loads player names, creates players and the game board.
        /// 
        ///Resets all grid cells, and sets the starting player. 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void InitializeGame()
        {
            // update visuls first

            //Create array
            cellEllipse = new Ellipse[6, 7];

            //Clear any old ellipse from grid from previous games
            boardGrid.Children.Clear();

            //Define the color
            Brush emptyColor = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#404040"));

            //create and add ellipses
            for (int r = 0; r < 6; r++)
            {
                for (int c = 0; c < 7; c++)
                {
                    Ellipse ellipse = new Ellipse()
                    {
                        Fill = emptyColor,
                        Width = 50,
                        Height = 50,
                        Margin = new Thickness(5)
                    };

                    //add to the XAML grid
                    Grid.SetRow(ellipse, r);
                    Grid.SetColumn(ellipse, c);
                    boardGrid.Children.Add(ellipse);

                    //store in array
                    cellEllipse[r, c] = ellipse;
                }
            }

            // validation check
            // settings must be selected before starting game
            if (gameMode == -1 || selectDifficulty == null)
            {
                isGameRunning = false;
                SetColumnButtonsEnabled(false); // Disable board
                tboxTimeTracker.Text = "00:00"; // Reset time display

                // If timer exists, ensure it is stopped
                if (gameTimer != null && gameTimer.IsEnabled) gameTimer.Stop();

                return; 
            }

            Brush p1Color = Brushes.Red;//>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>>
            Brush p2Color = Brushes.Yellow;

            if (cmbColorTheme != null)
            {
                switch (cmbColorTheme.SelectedIndex)
                {
                    case 0:
                        p1Color = Brushes.Red; p2Color = Brushes.Yellow; break;
                    case 1:
                        p1Color = Brushes.Blue; p2Color = Brushes.LightGreen; break;
                    case 2:
                        p1Color = Brushes.Magenta; p2Color = Brushes.Cyan; break;
                    case 3:
                        p1Color = Brushes.Black; p2Color = Brushes.White; break;
                    case 4:
                        p1Color = Brushes.Gold; p2Color = Brushes.Purple; break;
                }
            }

            // start game logic

            isGameRunning = true; // Mark game as active

            // Read Names 
            string p1Name = tboxPlayer1.Text;
            string p2Name = tboxPlayer2.Text;

            // Validate Player 1 Name
            if (string.IsNullOrWhiteSpace(p1Name))
            {
                p1Name = "Player 1";
                tboxPlayer1.Text = p1Name;
            }
                        
            // Validate Player 2 Name
            if (string.IsNullOrWhiteSpace(p2Name))
            {
                p2Name = "Player 2";
                tboxPlayer2.Text = p2Name; // Put default back in box
            }

            if (cmbGameMode != null && cmbGameMode.SelectedIndex >= 0)
            {
                gameMode = cmbGameMode.SelectedIndex;
            }

            
            //player creating
            gameBoard = new GameBoard(6, 7);

            if (gameMode == 0) // Human v Human
            {
                player1 = new Player(p1Name, p1Color);
                player2 = new Player(p2Name, p2Color);
                SetColumnButtonsEnabled(true);
            }
            else if (gameMode == 1) // Human v CPU
            {
                player1 = new Player(p1Name, p1Color);
                player2 = new CPU("Computer", p2Color, selectDifficulty);
                SetColumnButtonsEnabled(true);
            }
            else if (gameMode == 2) //CPU v CPU
            {
                player1 = new CPU("CPU 1", p1Color, selectDifficulty);
                player2 = new CPU("CPU 2", p2Color, selectDifficulty);
                SetColumnButtonsEnabled(false); // Disable input for demo mode
            }
            else
            {
                // Fallback
                player1 = new Player(p1Name, p1Color);
                player2 = new Player(p2Name, p2Color);
                SetColumnButtonsEnabled(true);
            }


            //Player 1 starts first
            currentPlayer = player1;
            isGameOver = false;

            //display current player in the tboxCurrentPlayer
            tboxCurrentPlayer.Text = currentPlayer.GetName();


            //update the status of txtboxes
            tboxPlayer1.Text = player1.GetName();
            tboxPlayer2.Text = player2.GetName();
            tboxCurrentPlayer.Text = currentPlayer.GetName();

            // --time tracker coding--

            //Make the box read-only 
            tboxTimeTracker.IsReadOnly = true;

            //Initilize the timer 
            if (gameTimer == null)
            {
                gameTimer = new DispatcherTimer();
                gameTimer.Interval = TimeSpan.FromSeconds(1);
                gameTimer.Tick += GameTime_Tick;

            }

            //Reset time to zero and update the tbox
            elapsedTime = TimeSpan.Zero;
            tboxTimeTracker.Text = "00:00";

            //Start timer
            gameTimer.Start();

            PlayBackgroundMusic();

            //Trigger start if player 1 is a CPU (CPU v CPU)
            if (player1 is CPU)
            {
                ProcessCpuTurn();
            }
        }

        /// <summary>
        /// Helper to Enable or Disable all column buttons at once.
        /// </summary>
        private void SetColumnButtonsEnabled(bool isEnabled)
        {
            btnCol0.IsEnabled = isEnabled;
            btnCol1.IsEnabled = isEnabled;
            btnCol2.IsEnabled = isEnabled;
            btnCol3.IsEnabled = isEnabled;
            btnCol4.IsEnabled = isEnabled;
            btnCol5.IsEnabled = isEnabled;
            btnCol6.IsEnabled = isEnabled;
        }

        private void AnimateDrop(Ellipse ellipse, int row)
        {
            // Create a Transform 
            TranslateTransform trans = new TranslateTransform();
            ellipse.RenderTransform = trans;

            // Calculate distance            
            double dropDistance = (row * 60) + 100;

            // Set up the Animation
            DoubleAnimation anim = new DoubleAnimation();
            anim.From = -dropDistance; // Start from above
            anim.To = 0;               // End at its actual grid position
            anim.Duration = TimeSpan.FromSeconds(0.5); // Takes 0.5 seconds
            anim.EasingFunction = new BounceEase() { Bounciness = 5, EasingMode = EasingMode.EaseOut };

            // Play Animation
            trans.BeginAnimation(TranslateTransform.YProperty, anim);
        }

        /// <summary>
        /// //Process CPU move
        /// </summary>
        private async void ProcessCpuTurn()
        {
            if (isGameOver) return;
            // make it stop if game is not running
            if (!isGameRunning) return;

            //Check if the current player is actually a CPU
            if (currentPlayer is CPU cpuPlayer)
            {
                //Delay (Simulate Thinking)
                await Task.Delay(1000); //1000ms = 1 second

                // Safety check after delay
                if (!isGameRunning || isGameOver) return;

                //decide move 
                int col = cpuPlayer.PickColumn(gameBoard);

                //make move
                DropDisc(col);
            }
        }

        private void GameTime_Tick(object sender, EventArgs e)
        {
            //Add 1 second to the time
            elapsedTime = elapsedTime.Add(TimeSpan.FromSeconds(1));

            //update the textbox
            tboxTimeTracker.Text = elapsedTime.ToString(@"mm\:ss");
        }


        /// <summary>
        /// Drops a disc into the selected column.
        ///Checks for winner or tie, and switches to the next player.
        /// </summary>
        /// <param name="column"></param>
        public void DropDisc(int column)
        {            
            // If the game hasn't officially started (validation failed), ignore clicks
            if (!isGameRunning)
            {
                MessageBox.Show("Please select Difficulty and Game Mode, then press Start.");
                return;
            }

            //when the game is over 
            if (isGameOver)
            {
                MessageBox.Show("The game is over. Please start a new game.");
                return;
            }

            //find the row where the disc will land
            int row = gameBoard.getAvailableRow(column);

            if (row == -1)
            {
                MessageBox.Show("Collumn is full");
                return;
            }

            PlaySoundEffect("DropDisk.wav");


            //Place the disc in the board
            gameBoard.DropDisc(column, currentPlayer);

            //update visual board
            Ellipse disc = cellEllipse[row, column];
            disc.Fill = currentPlayer.GetColor();

            // Call the animation helper
            AnimateDrop(disc, row);

            //check for a winner
            Player winner = gameBoard.CheckWinner();
            if (winner != null)
            {
                //Stop gameplay
                isGameOver = true;
                gameTimer.Stop(); //stop timer

                backgroundMusicPlayer.Stop();

                if (gameMode == 1) 
                {
                    if (winner is CPU)
                    {
                        PlaySoundEffect("Lose.wav");
                    }
                    else
                    {
                        PlaySoundEffect("Win.wav");
                    }
                }
                else
                {
                    PlaySoundEffect("win.wav");
                }
                MessageBox.Show($"{winner.GetName()} wins!", "Game Over");
                //unlock text boxes
                tboxCurrentPlayer.Text = $"{winner.GetName()} wins!";
                tboxPlayer1.IsReadOnly = false;
                tboxPlayer2.IsReadOnly = false;

                //Get the winners name so we can make it unqiue
                string winnerName = winner.GetName();

                //Once the player wins the recorded name gets +1
                if (winScores.ContainsKey(winnerName))
                    winScores[winnerName]++;

                //Otherwise unique first wins will be added to the list
                else
                    winScores[winnerName] = 1;

            }
            else if (gameBoard.isFull())
            {
                isGameOver = true;
                gameTimer.Stop(); //stop timer
                MessageBox.Show("Game ends in Tie. Please start a new game");
                //update status
                tboxCurrentPlayer.Text = "It's a draw!";
                tboxPlayer1.IsReadOnly = false;
                tboxPlayer2.IsReadOnly = false;
            }
            else
            {
                //if no winner
                currentPlayer = (currentPlayer == player1) ? player2 : player1;
                tboxCurrentPlayer.Text = currentPlayer.GetName();

                //PlayBackgroundMusic();

                //If new player is cpu, trigger cpu turn
                if (currentPlayer is CPU)
                {
                    ProcessCpuTurn();
                }
            }


        }



        /// <summary>
        /// MessageBox to show the game is begining as well as Initialize Game
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void startGame_Click(object sender, RoutedEventArgs e)
        {            
            // Before starting, check if variables are set
            if (gameMode == -1)
            {
                MessageBox.Show("Please select a Game Mode (e.g., Human vs Human).", "Setup Required");
                return;
            }
            if (selectDifficulty == null)
            {
                MessageBox.Show("Please select a Difficulty (Easy or Hard).", "Setup Required");
                return;
            }

            // If we pass checks, THEN we Initialize
            InitializeGame();
            MessageBox.Show("New Game Has Started");

        }

        /// <summary>
        /// Ask user to confirm restarting the game and restarts it if they choose yes. 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void restartGameBtn_Click(object sender, RoutedEventArgs e)
        {
            //validation check
            if (!isGameRunning && (gameMode == -1 || selectDifficulty == null))
            {
                MessageBox.Show("You cannot restart because a game hasn't started yet.\nPlease select options and click Start.", "Error");
                return;
            }

            //Button allows player to restart the game at the initialized state
            var result = MessageBox.Show(
                "Do you really want to restart?\n",
                "Restart Game",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                
                InitializeGame();
            }
        }

        /// <summary>
        /// Handles the Quit button click event.
        ///Ask user if they want to quit and closes the game if they confirm. 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void quitBtn_Click(object sender, RoutedEventArgs e)
        {
            //Confirming before it closes the application
            var result = MessageBox.Show(
                "Do you really want to quit?\n",
                "Quit Game",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                if (gameTimer != null)
                {
                    gameTimer.Stop(); //stop timer
                }

                //Quits Game upon clicking yes
                Application.Current.Shutdown();

            }

        }



        // Button click handlers, handles column 1
        private void btnCol0_Click(object sender, RoutedEventArgs e)
        {
            DropDisc(0);
        }

        // Button click handlers, handles column 2
        private void btnCol1_Click(object sender, RoutedEventArgs e)
        {
            DropDisc(1);
        }

        // Button click handlers, handles column 3
        private void btnCol2_Click(object sender, RoutedEventArgs e)
        {
            DropDisc(2);
        }

        // Button click handlers, handles column 4
        private void btnCol3_Click(object sender, RoutedEventArgs e)
        {
            DropDisc(3);
        }

        // Button click handlers, handles column 5
        private void btnCol4_Click(object sender, RoutedEventArgs e)
        {
            DropDisc(4);
        }

        // Button click handlers, handles column 6
        private void btnCol5_Click(object sender, RoutedEventArgs e)
        {
            DropDisc(5);
        }

        // Button click handlers, handles column 7
        private void btnCol6_Click(object sender, RoutedEventArgs e)
        {
            DropDisc(6);
        }

        //Score Button shower
        //clears upon quitting the application
        private void showScoreBtn_Click(object sender, RoutedEventArgs e)
        {
            //Handles no winners so far(First game on)
            if (winScores.Count == 0)
            {
                MessageBox.Show("No current winners", "Scoreboard");
                return;
            }

            //Order in descending order of wins(takes the top 10 by decending order(?))
            var topScores = winScores
                .OrderByDescending(score => score.Value)
                .Take(10)
                .ToList();

            //Builds the scoreboard as a message and text displays it
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Last 10 Wins\n");

            //Add each unique player name and win count behind it
            foreach (var entry in topScores)
                sb.AppendLine($"{entry.Key} - {entry.Value} win(s)");

            //Message box to show score
            MessageBox.Show(sb.ToString(), "Scoreboard");

        }

        //Below is the difficulty classes that will be chosen upon clicking on the desired modes

        /// <summary>
        /// Select difficulty to Easy
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnEasyDif_Click(object sender, RoutedEventArgs e)
        {
                     
            isWithComputer = true; // Enables the CPU 
            selectDifficulty = "Easy";
            

            // Updates the label text showing the current difficulty
            currentDiffLbl.Content = $"{selectDifficulty}";

        }

        /// <summary>
        /// Select dificulty to Hard "Insane"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btnHardDif_Click(object sender, RoutedEventArgs e)
        {
            
            isWithComputer = true;// Enables the CPU 
            selectDifficulty = "Insane";
            

            // Updates the label text showing the current difficulty
            currentDiffLbl.Content = $"{selectDifficulty}";

        }


        /// <summary>
        /// Drop down mode coding. 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cmbGameMode_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!this.IsLoaded) return;

            // 1. Get the selected index
            int newMode = cmbGameMode.SelectedIndex;

            // 2. Update logic
            gameMode = newMode;

            // 3. Update the label text
            string modeName = "";
            switch (gameMode)
            {
                case 0: modeName = "1 v 1"; break;
                case 1: modeName = "1 v CPU"; break;
                case 2: modeName = "CPU v CPU"; break;
            }

            if (currentGameModelbl != null)
            {
                currentGameModelbl.Content = $"Game Mode: {modeName}";
            }

            // 4. Update the "With Computer" flag
            if (gameMode == 0) isWithComputer = false;
            else isWithComputer = true;

        }

        private void PlaySoundEffect(string fileName)
        {
            if (!soundEnabled) return;

            string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds", fileName);

            if (!System.IO.File.Exists(path))
            {
                MessageBox.Show($"Could not find sound file at:\n{path}\n\nMake sure the folder is named 'Sounds' and 'Copy to Output Directory' is set to 'Copy if newer'.");
                return;
            }

            try
            {
                sfxPlayer.Open(new Uri(path));
                sfxPlayer.Volume = 1.0;
                sfxPlayer.Play();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error playing sound: " + ex.Message);
            }
        }

        private void PlayBackgroundMusic()
        {
            if (!soundEnabled) return;

            try
            {
                string path = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Sounds", "BackgroundMusic.mp3");

                backgroundMusicPlayer.Open(new Uri(path));
                backgroundMusicPlayer.MediaEnded += (sender, e) => {
                    backgroundMusicPlayer.Position = TimeSpan.Zero;
                    backgroundMusicPlayer.Play();
                };
                backgroundMusicPlayer.Volume = 0.3; 
                backgroundMusicPlayer.Play();
            }
            catch (Exception ex)
            {
               MessageBox.Show("Unexpected Error on playing the background music = " + ex.Message, "Music Error", MessageBoxButton.OK,MessageBoxImage.Error);
            }
        }

        private void cbSoundOn_Click_1(object sender, RoutedEventArgs e)
        {
            soundEnabled = cbSoundOn.IsChecked == true;
            if (soundEnabled)
                backgroundMusicPlayer.Play();
            else
                backgroundMusicPlayer.Pause();
        }
    }
}