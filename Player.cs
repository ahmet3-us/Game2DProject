using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Content;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Diagnostics.Contracts;




namespace Game2DProject
{
    internal class Player
    {
       
        float velocity = 2.7f;
        public KeyInputs key;
        public Vector2 position = new Vector2(100,200);
        int currentFrameIndex = 0;
        double frameTimer = 0;
        double frameDuration = 0.2;
        // Idle Position Blinking animation random time values
        double blinkFrameDuration = 0.1;
        double idleFrameTimer = 0;
        int idleCurrentFrameIndex = 0;
        bool isBlinking = false;
        double blinkTriggerTimer = 0;
        double blinkTriggerCooldown = 2.0;

        // definition of Texture list
        List<Texture2D> LeftWalk = new List<Texture2D>();
        List<Texture2D> RightWalk = new List<Texture2D>();
        List<Texture2D> Forward = new List<Texture2D>();
        List<Texture2D> Back = new List<Texture2D>();
        List<Texture2D> Idle = new List<Texture2D>();
        List<Texture2D> IdleLWFB = new List<Texture2D>();

        
            
       
        public Player(int X, int Y)
        {
            position = new Vector2(X, Y);
            
           
        }

        public void setup() 
        {
        // initializing of Rectangle Abstract Class
        
            
        
        }



        // player animation folder read Method
        public void LoadContent(ContentManager content)
        {   // Left Texture Load and adding in list
            Texture2D textureLeft0 = content.Load<Texture2D>("ALeft/WalkingLeft0");
            Texture2D textureLeft1 = content.Load<Texture2D>("ALeft/WalkingLeft1");
            Texture2D textureLeft2 = content.Load<Texture2D>("ALeft/WalkingLeft2");
            LeftWalk.Add(textureLeft0);
            LeftWalk.Add(textureLeft1);
            LeftWalk.Add(textureLeft2);


            // Back Texture Load and adding in list
            
            Texture2D textureBack1 = content.Load<Texture2D>("ABack/WalkingBackward1");
            Texture2D textureBack2 = content.Load<Texture2D>("ABack/WalkingBackward2");
            Texture2D textureBack3 = content.Load<Texture2D>("ABack/WalkingBackward3");
            
            Back.Add(textureBack1);
            Back.Add(textureBack2);
            Back.Add(textureBack3);

            // Right Texture Load and adding in list
            Texture2D textureRight0 = content.Load<Texture2D>("ARight/WalkingRight0");
            Texture2D textureRight1 = content.Load<Texture2D>("ARight/WalkingRight1");
            Texture2D textureRight2 = content.Load<Texture2D>("ARight/WalkingRight2");
            RightWalk.Add(textureRight0);
            RightWalk.Add(textureRight1);
            RightWalk.Add(textureRight2);

            // Front Texture Load and adding in list
            Texture2D textureFront1 = content.Load<Texture2D>("AFront/WalkingFront1");
            Texture2D textureFront2 = content.Load<Texture2D>("AFront/WalkingFront2");
            Texture2D textureFront3 = content.Load<Texture2D>("AFront/WalkingFront3");
            
            Forward.Add(textureFront1); 
            Forward.Add(textureFront2);
            Forward.Add(textureFront3);

            // Idle Texture Load and adding in list
            Texture2D textureFrontIdle = content.Load<Texture2D>("Idle/Character_idle0");
            Texture2D texture1 = content.Load<Texture2D>("Idle/Character_idle1");
            Texture2D texture2 = content.Load<Texture2D>("Idle/Character_idle2");
            Texture2D textureBackIdle = content.Load<Texture2D>("Idle/BackIdle");
            Texture2D textureLeftIdle = content.Load<Texture2D>("Idle/LeftIdle");
            Texture2D textureRightIdle =content.Load<Texture2D>("Idle/RightIdle");
            
            // Front Idle will be used.
            Idle.Add(textureFrontIdle);
            Idle.Add(texture1); // this lines create blinking
            Idle.Add(texture2); // this lines create blinking

            // left, right, back Idle adding in list
            IdleLWFB.Add(textureBackIdle);
            IdleLWFB.Add(textureLeftIdle);
            IdleLWFB.Add(textureRightIdle);


        }

        // Character Movement and Velocity
        
        public void Update(GameTime gameTime) 
        {
            string direction = key.direction;
             switch (direction)
            {
                case "Forward":

                    position.Y += velocity;
                    frameTimer += gameTime.ElapsedGameTime.TotalSeconds;

                    if (frameTimer >= frameDuration)
                    {
                        currentFrameIndex++;
                        if (currentFrameIndex >= Forward.Count)
                            currentFrameIndex = 0;
                        frameTimer = 0;

                    }
                     break;

                case "Right":
                    position.X += velocity;
                    frameTimer += gameTime.ElapsedGameTime.TotalSeconds;

                    if (frameTimer >= frameDuration)
                    {
                        currentFrameIndex++;
                        if (currentFrameIndex >= RightWalk.Count)
                            currentFrameIndex = 0;
                        frameTimer = 0;

                    }
                    break;

                case "Left":
                    position.X -= velocity;
                    frameTimer += gameTime.ElapsedGameTime.TotalSeconds;

                    if (frameTimer >= frameDuration)
                    {
                        currentFrameIndex++;
                        if (currentFrameIndex >= LeftWalk.Count)
                            currentFrameIndex = 0;
                        frameTimer = 0;

                    }
                    break;

                case "Back":
                    position.Y -= velocity;
                    frameTimer += gameTime.ElapsedGameTime.TotalSeconds;

                    if (frameTimer >= frameDuration)
                    {
                        currentFrameIndex++;
                        if (currentFrameIndex >= Back.Count)
                            currentFrameIndex = 0;
                        frameTimer = 0;

                    }
                    break;
                case "Idle":

                    blinkTriggerTimer += gameTime.ElapsedGameTime.TotalSeconds;

                    if (!isBlinking && blinkTriggerTimer >= blinkTriggerCooldown)
                    {
                        isBlinking = true;
                        blinkTriggerTimer = 0;
                        idleCurrentFrameIndex = 0;
                    }

                    if (isBlinking)
                    {
                        idleFrameTimer += gameTime.ElapsedGameTime.TotalSeconds;
                        if (idleFrameTimer >= blinkFrameDuration)
                        {
                            idleCurrentFrameIndex++;
                            idleFrameTimer = 0;
                        }

                        if (idleCurrentFrameIndex >= Idle.Count)
                        {
                            idleCurrentFrameIndex = 0;
                            isBlinking = false;
                        }
                    }

                    break;


            }  
        
        }
           
        


        // Draw method for Player class
        public void Draw(SpriteBatch spriteBatch) {

            string _direction = key.direction;
            float scaleFactor = 2.5f;
            switch (_direction) {
                case "Forward":
                    
                    Texture2D currentFrame = Forward[currentFrameIndex];
                    spriteBatch.Draw(currentFrame, position, null, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
                    break;

                case "Right":
                   
                    Texture2D currentFrameRight = RightWalk[currentFrameIndex];
                    spriteBatch.Draw(currentFrameRight, position, null, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
                    break;
                
                case "Left":
                    
                    Texture2D currentFrameLeft = LeftWalk[currentFrameIndex];
                    spriteBatch.Draw(currentFrameLeft, position, null, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
                    break;

                case "Back":
                    
                    Texture2D currentFrameBack = Back[currentFrameIndex];
                    spriteBatch.Draw(currentFrameBack, position, null, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);
                    break;

                case "Idle":
                    Texture2D idleFrame = Idle[idleCurrentFrameIndex];
                    spriteBatch.Draw(idleFrame, position, null, Color.White, 0f, Vector2.Zero, scaleFactor, SpriteEffects.None, 0f);

                    break;

                   



            }
            
        }



    }
}
