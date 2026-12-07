using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;


class ScoreManager
{
    private float distance;
    private int gemCount;

    public ScoreManager()
    {
    Reset();
    }

    public void AddDistance(float pixels)
    {
        distance += pixels;
    }
        
     public void AddGem()
    {
        gemCount++;
    }

    public int GetDistance()
    {
        return (int)(distance / 10f);
    }

    public int GetGemCount()
    {
        return gemCount;
    }

    public int GetScore()
    {
        return GetDistance() + (gemCount * 10);
    }

    public void Reset()
    {
        distance = 0f;
        gemCount = 0;
    }

    public void Draw(SpriteBatch spriteBatch, SpriteFont font)
    {
        spriteBatch.DrawString(font, "SCORE: " + GetScore(), new Vector2(20, 20), Color.White);
        spriteBatch.DrawString(font, "GEMS: " + GetGemCount(), new Vector2(20, 45), Color.White);
    }
}
