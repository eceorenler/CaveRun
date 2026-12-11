using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

class GameplayScreen
{
    private Texture2D pixel;
    private float groundY;

    private Player player;
    private ObstacleSpawner obstacleSpawner;
    private bool isGameOver;

    private CharacterData selectedCharacter;

    private PixelFont textFont;
    private PixelFont numberFont;
    private ObstacleType[] obstacleTypes;

     private Ground ground;
     private Background background;
     private AudioManager audio;
    private ScoreManager scoreManager;
    private int targetDistance; //to reach village
    private bool hasWon;



    public GameplayScreen(Texture2D pixel, float groundY, PixelFont textFont, PixelFont numberFont, ObstacleType[] obstacleTypes, Texture2D tileset, Background background, AudioManager audio)
    {
        this.pixel = pixel;
        this.groundY = groundY;
        this.textFont = textFont;
        this.numberFont = numberFont;

        this.obstacleTypes = obstacleTypes;
        ground = new Ground(tileset, groundY);
        this.background = background;
        this.audio = audio;

        scoreManager = new ScoreManager();
        targetDistance = 3000;
        
    }

    public void Reset()
    {
        player = new Player(pixel, new Vector2(120, groundY - 110), groundY, selectedCharacter, audio);
        obstacleSpawner = new ObstacleSpawner(obstacleTypes, groundY);
        
        isGameOver = false;

        scoreManager.Reset();
        hasWon = false;

    }

    public void Update(GameTime gameTime, InputManager input)
    {
        if (!isGameOver && !hasWon)
        {
            player.Update(gameTime, input);
            obstacleSpawner.Update(gameTime);
            ground.Update(obstacleSpawner.GetSpeed());

            scoreManager.AddDistance(obstacleSpawner.GetSpeed()); //take how much the world moved as the distance of the player

            if (obstacleSpawner.CheckCollision(player.GetBounds()))
            {
                isGameOver = true;
            }

            if(scoreManager.GetDistance() >= targetDistance)
            {
                hasWon = true;
            }
        }
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }

    public bool HasWon()
    {
        return hasWon;
    }

    public int GetScore()
    {
        return scoreManager.GetScore();
    }

    public void Draw(SpriteBatch spriteBatch)
    {   
        background.Draw(spriteBatch);
        ground.Draw(spriteBatch);

        player.Draw(spriteBatch);
        obstacleSpawner.Draw(spriteBatch);

        scoreManager.Draw(spriteBatch, textFont, numberFont);

        // distance left to home, top right
        int distanceLeft = targetDistance - scoreManager.GetDistance();
        if (distanceLeft < 0)
        {
            distanceLeft = 0;
        }
        string label = "M TO HOME";
        string number = distanceLeft.ToString();
        textFont.DrawString(spriteBatch, label, new Vector2(780 - textFont.MeasureWidth(label, 1f), 20), 1f, Color.White);
        numberFont.DrawString(spriteBatch, number, new Vector2(780 - numberFont.MeasureWidth(number, 1f), 44), 1f, Color.White);
    }

    public void Start(CharacterData character)
    {
        selectedCharacter = character;
        Reset();
    }
}
