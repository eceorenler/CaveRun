using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

//for story only: chases the player on the screen.
class TRex
{
    private Texture2D texture;
    private Vector2 position;
    private int frameWidth;
    private int frameHeight;
    private int columns;
    private float scale;
    private Animation runAnimation;
    private bool isRoaring;

    public TRex(Texture2D texture, float groundY)
    {
        this.texture = texture;
        frameWidth = 151;
        frameHeight = 105;
        columns = 6;
        scale = 2f;

        position = new Vector2(-170, groundY - frameHeight * scale + 10);

        runAnimation = new Animation(6, 8, 0.08f);
        isRoaring = false;
    }

    public void Update(GameTime gameTime)
    {
        if (!isRoaring)
        {
            runAnimation.Update(gameTime);
        }
    }


    public void Roar()
    {
        isRoaring = true;
        position.X = -110;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        int frame;
        if (isRoaring)
        {
            frame = 14; //open mouth
        }
        else
        {
            frame = runAnimation.GetFrame();
        }

        int column = frame % columns;
        int row = frame / columns;
        Rectangle source = new Rectangle(column * frameWidth, row * frameHeight, frameWidth, frameHeight);

        //flip the sprite
        spriteBatch.Draw(texture, position, source, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.FlipHorizontally, 0f);
    }
}