using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace CaveRun
{
    public class ScoreManager
    {
        private float distance;
        private int gemCount;

        // Tum degerleri sifirlayarak baslatir.
        public ScoreManager()
        {
            Reset();
        }

        // Kayilan mesafeyi piksel cinsinden ekler.
        public void AddDistance(float pixels)
        {
            distance += pixels;
        }
        
        // Toplanan tas sayisini 1 artirir.
        public void AddGem()
        {
            gemCount++;
        }

        // Toplam mesafeyi metre cinsinden tam sayi olarak doner.
        public int GetDistance()
        {
            return(int)(distance / 10f);
        }

        // Toplanan tas sayisini doner.
        public int GetGemCount()
        {
            return gemCount;
        }

        // Skoru metre + (tas * 10) kuralina gore hesaplayip doner.
        public int GetScore()
        {
            return GetDistance() + (gemCount * 10);
        }

        // Mesafe ve tas sayisini sifirlar.
        public void Reset()
        {
            distance = 0f;
            gemCount = 0;
        }

        // Skoru ve tas sayisini ekranin sol ustune yazar.
        public void Draw(SpriteBatch spriteBatch, SpriteFont font)
        {
            spriteBatch.DrawString(font, "SCORE: " + GetScore(), new Vector2(20, 20), Color.White);
            spriteBatch.DrawString(font, "GEMS: " + GetGemCount(), new Vector2(20, 45), Color.White);
        }
    }
}