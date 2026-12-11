using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

//keeps the distance and the number of gems and calculates score.
//10 pixels -> 1 meter. 1 gem -> 10 points
class ScoreManager
{
    private float distance;
    private int gemCount;

    public ScoreManager()
    {
        Reset();
    }


    public void AddDistance(float pixels) //called every frame how much the world moved
    {
        distance += pixels;
    }

    public void AddGem()
    {
        gemCount++;
    }

    public int GetDistance() //in meters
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

    public int GetScore() //final score shown on the screen
    {
        return GetDistance() + (gemCount * 10);
    }

    public void Reset()
    {
        distance = 0f;
        gemCount = 0;
    }

    //gem counter
    public void Draw(SpriteBatch spriteBatch, PixelFont textFont, PixelFont numberFont)
    {
        textFont.DrawString(spriteBatch, "GEMS", new Vector2(20, 20), 1f, Color.White);
        numberFont.DrawString(spriteBatch, GetGemCount().ToString(), new Vector2(20, 44), 1f, Color.White);
    }
}
