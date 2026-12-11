using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


class Background
{
    private Texture2D sky;
    private Texture2D mountains;
    private Texture2D forest;

    public Background(Texture2D sky, Texture2D mountains, Texture2D forest)
    {
        this.sky = sky;
        this.mountains = mountains;
        this.forest = forest;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        //far to near
        spriteBatch.Draw(sky, new Vector2(0, 0), Color.White);
        spriteBatch.Draw(mountains, new Vector2(0, 600 - mountains.Height - 60), Color.White);
        spriteBatch.Draw(forest, new Vector2(0, 600 - forest.Height), Color.White);
    }
}