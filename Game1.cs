using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;

namespace Game2DProject
{
    public class Game1 : Game
    { 
        Player player;
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        List <Texture2D> textureList = new List <Texture2D>();
        KeyInputs keyInputs;
        
        



        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            this.IsFixedTimeStep = true;
            this.TargetElapsedTime = TimeSpan.FromSeconds(1.0 / 60.0); // 60 FPS hedefi
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
           
           player = new Player(200,200);
           keyInputs = new KeyInputs();
           player.key = keyInputs;
            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            player.LoadContent(Content);
            
            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();
            keyInputs.keyPressed();
            keyInputs.keyUp();
            Console.WriteLine(keyInputs.direction);
            player.Update(gameTime);
base.Update(gameTime);
            }


            // TODO: Add your update logic here

            
        

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.CornflowerBlue);

            // TODO: Add your drawing code here
            _spriteBatch.Begin( samplerState : SamplerState.PointClamp);
            
            
            
            player.Draw(_spriteBatch);
            
            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
