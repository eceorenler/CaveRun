using System;
using System.Collections.Generic;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

class ObstacleSpawner
{
    private List<Obstacle> obstacles;
    private ObstacleType[] obstacleTypes;
    private float groundY;
    private Random random;

    private float currentSpeed;
    private float maxSpeed;
    private float acceleration;

    private float distanceToNextSpawn;
    private float minGap;
    private float maxGap;
    private bool canSpawn;

    public ObstacleSpawner( ObstacleType[] obstacleTypes, float groundY)
    {
        this.obstacleTypes = obstacleTypes;
        this.groundY = groundY;

        obstacles = new List<Obstacle>();
        random = new Random();

        currentSpeed = 5f;
        maxSpeed = 10f;
        acceleration = 0.1f;    

        minGap = 70; //in frames
        maxGap = 100;
        distanceToNextSpawn = 300;  

        canSpawn = true;
    }

    public void Update(GameTime gameTime) 
    {
        //speeds the game 
        currentSpeed += acceleration * (float)gameTime.ElapsedGameTime.TotalSeconds;

        if (currentSpeed > maxSpeed)
        {
            currentSpeed = maxSpeed;
        }


        distanceToNextSpawn -= currentSpeed;

        if (distanceToNextSpawn <= 0 && canSpawn)
        {
            SpawnObstacle();

            
            distanceToNextSpawn = currentSpeed * (minGap + (float)random.NextDouble() * (maxGap - minGap));
        }


        for (int i = obstacles.Count - 1; i >= 0; i--)
        {
            obstacles[i].Update(gameTime, currentSpeed);

            if (obstacles[i].IsOffScreen())
            {
                obstacles.RemoveAt(i);
            }
        }
    }

    private void SpawnObstacle()
{
    //pick a random obstacle type (2 of 6 are flying)
    ObstacleType type = obstacleTypes[random.Next(0, obstacleTypes.Length)];
    obstacles.Add(new Obstacle(type, 820, groundY));
}

    public bool CheckCollision(Rectangle playerBounds)
    {
        foreach (Obstacle obstacle in obstacles)
        {
            if (playerBounds.Intersects(obstacle.GetBounds()))
            {
                return true;
            }
        }

        return false;
    }

    public void Draw(SpriteBatch spriteBatch)
    {
        foreach (Obstacle obstacle in obstacles)
        {
            obstacle.Draw(spriteBatch);
        }
    }
    
    public float GetSpeed()
    {
        return currentSpeed;
    }

    public void StopSpawning()
    {
        canSpawn = false;
    }
}