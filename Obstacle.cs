using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

class Obstacle
{
    private ObstacleType type;
    private Vector2 position; // top left of the hitbox
    private int width;
    private int height;
    private Animation animation;

    public Obstacle(ObstacleType type, float startX, float groundY)
    {
        this.type = type;
        width = type.GetHitboxWidth();
        height = type.GetHitboxHeight();

        if (type.IsFlying())
        {
            position = new Vector2(startX, groundY - 80 - height); // player can roll under it
        }
        else
        {
            position = new Vector2(startX, groundY - height);
        }

        animation = new Animation(0, type.GetFrameCount(), 0.12f);
    }

    public void Update(GameTime gameTime, float speed)
    {
        position.X -= speed;
        animation.Update(gameTime);
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        Rectangle source = type.GetSourceRectangle(animation.GetFrame());
        float scale = type.GetScale();
        float spriteWidth = source.Width * scale;
        float spriteHeight = source.Height * scale;

        // sprite is centered on the hitbox
        float drawX = position.X + width / 2 - spriteWidth / 2;
        float drawY;
        if (type.IsFlying())
        {
            drawY = position.Y + height / 2 - spriteHeight / 2;
        }
        else
        {
            drawY = position.Y + height - spriteHeight; // bottom of the sprite on the ground
        }

        SpriteEffects effect = SpriteEffects.None;
        if (type.IsFlipped())
        {
            effect = SpriteEffects.FlipHorizontally;
        }

        spriteBatch.Draw(type.GetTexture(), new Vector2(drawX, drawY), source, Color.White, 0f, Vector2.Zero, scale, effect, 0f);
    }

    public Rectangle GetBounds()
    {
        return new Rectangle((int)position.X, (int)position.Y, width, height);
    }

    public bool IsOffScreen()
    {
        // -100 because the sprite can be wider than the hitbox
        return position.X + width < -100;
    }
}