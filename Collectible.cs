using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

//gem that player can collect for extra points
class Collectible
{
    private Texture2D texture;
    private Vector2 position;
    private int width;
    private int height;
    private bool isCollected;

    public Collectible(Texture2D texture, float x, float y)
    {
        this.texture = texture;
        position = new Vector2(x, y);
        width = 32;
        height = 16;
        isCollected = false;
    }

    //moves the gem left with the game speed
    public void Update(float speed)
    {
        position.X -= speed;
    }

    public void Collect()
    {
        isCollected = true;
    }

    public bool IsCollected()
    {
        return isCollected;
    }

    public bool IsOffScreen()
    {
        return position.X + width < 0;
    }

    //for collision
    public Rectangle GetBounds()
    {
        return new Rectangle((int)position.X, (int)position.Y, width, height);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (isCollected == false)
        {
            spriteBatch.Draw(texture, GetBounds(), Color.White);
        }
    }
}