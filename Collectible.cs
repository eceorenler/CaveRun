using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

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
        width = 24;
        height = 24;
        isCollected = false;
    }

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
        return position.X + width <0;
    }

    public Rectangle GetBounds()
    {
        return new Rectangle((int)position.X, (int)position.Y, width, height);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        if (isCollected == false)
        {
            spriteBatch.Draw(texture, GetBounds(), Color.Gold);
        }
    }
}