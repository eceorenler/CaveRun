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

    public GameplayScreen(Texture2D pixel, float groundY)
    {
        this.pixel = pixel;
        this.groundY = groundY;

        
    }

    public void Reset()
    {
        player = new Player(pixel, new Vector2(120, groundY - 110), groundY, selectedCharacter);
        obstacleSpawner = new ObstacleSpawner(pixel, groundY);
        
        isGameOver = false;

    }

    public void Update(GameTime gameTime, InputManager input)
    {
        if (!isGameOver)
        {
            player.Update(gameTime, input);
            obstacleSpawner.Update(gameTime);

            if (obstacleSpawner.CheckCollision(player.GetBounds()))
            {
                isGameOver = true;
            }
        }
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        spriteBatch.Draw(pixel, new Rectangle(0, (int)groundY,800,600-(int)groundY), Color.Brown);
        player.Draw(spriteBatch);
        obstacleSpawner.Draw(spriteBatch);
    }

    public void Start(CharacterData character)
    {
        selectedCharacter = character;
        Reset();
    }
}
