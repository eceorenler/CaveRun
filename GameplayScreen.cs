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

    private SpriteFont font;
    private ScoreManager scoreManager;
    private int targetDistance; //to reach village
    private bool hasWon;

    public GameplayScreen(Texture2D pixel, float groundY, SpriteFont font)
    {
        this.pixel = pixel;
        this.groundY = groundY;
        this.font = font;

        scoreManager = new ScoreManager();
        targetDistance = 3000;
        
    }

    public void Reset()
    {
        player = new Player(pixel, new Vector2(120, groundY - 110), groundY, selectedCharacter);
        obstacleSpawner = new ObstacleSpawner(pixel, groundY);
        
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
        spriteBatch.Draw(pixel, new Rectangle(0, (int)groundY,800,600-(int)groundY), Color.Brown);
        player.Draw(spriteBatch);
        obstacleSpawner.Draw(spriteBatch);

        scoreManager.Draw(spriteBatch, font);

        int distanceLeft = targetDistance - scoreManager.GetDistance();
        spriteBatch.DrawString(font,distanceLeft + "m left to Home", new Vector2(640, 20), Color.White);
    }

    public void Start(CharacterData character)
    {
        selectedCharacter = character;
        Reset();
    }
}
