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

    public float GetDistanceInPixels()
    {
        return distance;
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

    public void Draw(SpriteBatch spriteBatch, PixelFont textFont, PixelFont numberFont)
    {
        textFont.DrawString(spriteBatch, "GEMS", new Vector2(20, 20), 1f, Color.White);
        numberFont.DrawString(spriteBatch, GetGemCount().ToString(), new Vector2(20, 44), 1f, Color.White);
    }
}
