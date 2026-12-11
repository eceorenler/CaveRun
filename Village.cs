using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

//village at the end of the run
class Village
{
    private Texture2D tileset;
    private Rectangle hutSource;
    private Rectangle towerSource;
    private float groundY;
    private float scale;

    public Village(Texture2D tileset, float groundY)
    {
        this.tileset = tileset;
        this.groundY = groundY;
        hutSource = new Rectangle(0, 0, 205, 128);
        towerSource = new Rectangle(362, 0, 148, 128);
        scale = 1.5f;
    }

    //x is where the village starts on the screen
    public void Draw(SpriteBatch spriteBatch, float x)
    {

        if (x > 800)
        {
            return;
        }

        float hutY = groundY - hutSource.Height * scale;
        spriteBatch.Draw(tileset, new Vector2(x, hutY), hutSource, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);

        float towerX = x + hutSource.Width * scale + 20;
        float towerY = groundY - towerSource.Height * scale;
        spriteBatch.Draw(tileset, new Vector2(towerX, towerY), towerSource, Color.White, 0f, Vector2.Zero, scale, SpriteEffects.None, 0f);
    }
}