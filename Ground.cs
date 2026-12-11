using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

//stone road
class Ground
{
    private Texture2D tileset;
    private Rectangle topTile;
    private Rectangle fillTile;
    private float groundY;
    private int tileSize;
    private float offset;

    public Ground(Texture2D tileset, float groundY)
    {
        this.tileset = tileset;
        this.groundY = groundY;

        topTile = new Rectangle(192, 288, 32, 32);
        fillTile = new Rectangle(192, 320, 32, 32);
        tileSize = 64;
        offset = 0;
    }

    public void Update(float speed)
    {
        offset += speed;

        //after one tile we can start again
        if (offset >= tileSize)
        {
            offset -= tileSize;
        }
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        // +2 tiles so there is no empty space on the right
        int tileCount = 800 / tileSize + 2;

        for (int i = 0; i < tileCount; i++)
        {
            int x = i * tileSize - (int)offset;
            spriteBatch.Draw(tileset, new Rectangle(x, (int)groundY, tileSize, tileSize), topTile, Color.White);
            spriteBatch.Draw(tileset, new Rectangle(x, (int)groundY + tileSize, tileSize, tileSize), fillTile, Color.White);
        }
    }
}