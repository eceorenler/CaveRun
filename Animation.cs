using Microsoft.Xna.Framework;

// Plays frames one after another, like a flipbook.
// It only counts frames, drawing is done by the Player.
class Animation
{
    private int startFrame;
    private int frameCount;
    private float frameTime; // seconds for one frame
    private float timer;
    private int currentFrame;

    public Animation(int startFrame, int frameCount, float frameTime)
    {
        this.startFrame = startFrame;
        this.frameCount = frameCount;
        this.frameTime = frameTime;
        timer = 0;
        currentFrame = 0;
    }

    public void Update(GameTime gameTime)
    {
        timer += (float)gameTime.ElapsedGameTime.TotalSeconds;

        // time for the next frame
        if (timer >= frameTime)
        {
            timer -= frameTime;
            currentFrame++;

            // go back to the first frame
            if (currentFrame >= frameCount)
            {
                currentFrame = 0;
            }
        }
    }

    // frame number on the sprite sheet
    public int GetFrame()
    {
        return startFrame + currentFrame;
    }
}