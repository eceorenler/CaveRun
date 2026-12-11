using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

using System;
using System.Collections.Generic;

//one run of the game
class GameplayScreen
{
    private Texture2D pixel;
    private float groundY;

    private Player player;
    private ObstacleSpawner obstacleSpawner;
    private bool isGameOver;

    private CharacterData selectedCharacter;

    private PixelFont textFont;
    private PixelFont numberFont;
    private ObstacleType[] obstacleTypes;

    private Ground ground;
    private Background background;
    private AudioManager audio;
    private ScoreManager scoreManager;
    private int targetDistance; //to reach village
    private bool hasWon;

    private Texture2D trexTexture;
    private TRex trex;
    private Village village;

    private Texture2D gemTexture;
    private List<Collectible> gems;
    private float distanceToNextGem;
    private Random random;


    public GameplayScreen(Texture2D pixel, float groundY, PixelFont textFont, PixelFont numberFont, ObstacleType[] obstacleTypes, Texture2D tileset, Background background, AudioManager audio, Texture2D trexTexture, Texture2D gemTexture)
    {
        this.pixel = pixel;
        this.groundY = groundY;
        this.textFont = textFont;
        this.numberFont = numberFont;

        this.obstacleTypes = obstacleTypes;
        ground = new Ground(tileset, groundY);
        this.background = background;
        this.audio = audio;
        this.trexTexture = trexTexture;
        village = new Village(tileset, groundY);

        this.gemTexture = gemTexture;
        random = new Random();

        scoreManager = new ScoreManager();
        targetDistance = 3000;

    }

    public void Reset() //starts the new run with the same character
    {
        player = new Player(pixel, new Vector2(200, groundY - 110), groundY, selectedCharacter, audio);
        obstacleSpawner = new ObstacleSpawner(obstacleTypes, groundY);

        trex = new TRex(trexTexture, groundY);

        gems = new List<Collectible>();
        distanceToNextGem = 300;

        isGameOver = false;

        scoreManager.Reset();
        hasWon = false;

    }

    public void Update(GameTime gameTime, InputManager input)
    {
        if (!isGameOver && !hasWon)
        {
            player.Update(gameTime, input);
            obstacleSpawner.Update(gameTime);
            ground.Update(obstacleSpawner.GetSpeed());

            trex.Update(gameTime);

            //gems
            distanceToNextGem -= obstacleSpawner.GetSpeed();
            if (distanceToNextGem <= 0)
            {
                gems.Add(new Collectible(gemTexture, 820, groundY - 180)); // in the air, a small jump takes it
                distanceToNextGem = 600 + (float)random.NextDouble() * 800;
            }

            for (int i = gems.Count - 1; i >= 0; i--)
            {
                gems[i].Update(obstacleSpawner.GetSpeed());

                //player touches the gem
                if (player.GetBounds().Intersects(gems[i].GetBounds()))
                {
                    gems[i].Collect();
                    scoreManager.AddGem();
                    audio.PlayPickup();
                }

                if (gems[i].IsCollected() || gems[i].IsOffScreen())
                {
                    gems.RemoveAt(i);
                }
            }

            //no new obstacles in last 100m
            if (targetDistance - scoreManager.GetDistance() < 100)
            {
                obstacleSpawner.StopSpawning();
            }

            scoreManager.AddDistance(obstacleSpawner.GetSpeed()); //take how much the world moved as the distance of the player

            if (obstacleSpawner.CheckCollision(player.GetBounds()))
            {
                isGameOver = true;
                trex.Roar();
            }

            if (scoreManager.GetDistance() >= targetDistance) //reached the village
            {
                hasWon = true;
            }
        }
    }

    public bool IsGameOver()
    {
        return isGameOver;
    }

    public bool HasWon()
    {
        return hasWon;
    }

    public int GetScore()
    {
        return scoreManager.GetScore();
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        background.Draw(spriteBatch);
        ground.Draw(spriteBatch);

        //village comes closer while the distance left gets smaller
        float villageX = 200 + (targetDistance * 10 - scoreManager.GetDistanceInPixels());
        village.Draw(spriteBatch, villageX);

        obstacleSpawner.Draw(spriteBatch);

        foreach (Collectible gem in gems)
        {
            gem.Draw(spriteBatch);
        }

        player.Draw(spriteBatch);
        trex.Draw(spriteBatch);

        scoreManager.Draw(spriteBatch, textFont, numberFont);

        //distance left to home
        int distanceLeft = targetDistance - scoreManager.GetDistance();
        if (distanceLeft < 0)
        {
            distanceLeft = 0;
        }
        string label = "meters left to home";
        string number = distanceLeft.ToString();
        textFont.DrawString(spriteBatch, label, new Vector2(780 - textFont.MeasureWidth(label, 1f), 20), 1f, Color.White);
        numberFont.DrawString(spriteBatch, number, new Vector2(780 - numberFont.MeasureWidth(number, 1f), 44), 1f, Color.White);
    }

    public void Start(CharacterData character)
    {
        selectedCharacter = character;
        Reset();
    }
}
