using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Game2DProject
{
    internal class KeyInputs
    {
        public bool IsKeyPressedW = false, IsKeyPressedD = false, IsKeyPressedA = false, IsKeyPressedS = false;
        public string direction = "Idle";
        public void keyPressed()
        {
            if (Keyboard.GetState().IsKeyDown(Keys.W))
            {
                IsKeyPressedW = true;
                direction = "Back";

            }
            else if (Keyboard.GetState().IsKeyDown(Keys.D))
            {
                IsKeyPressedD = true;
                direction = "Right";
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.A))
            {
                IsKeyPressedA = true;
                direction = "Left";
            }
            else if (Keyboard.GetState().IsKeyDown(Keys.S))
            {
                IsKeyPressedS = true;
                direction = "Forward";
            }
            else if ( !Keyboard.GetState().IsKeyDown(Keys.S) &&
                      !Keyboard.GetState().IsKeyDown(Keys.A) &&
                      !Keyboard.GetState().IsKeyDown(Keys.D) &&
                      !Keyboard.GetState().IsKeyDown(Keys.W)) 
            {
            IsKeyPressedA = false;
            IsKeyPressedD = false;
            IsKeyPressedS = false;
            IsKeyPressedW = false;
                direction = "Idle";
            }
        }
        public void keyUp()
        {
            if (Keyboard.GetState().IsKeyUp(Keys.W))
            {
                IsKeyPressedW = false;

            }
            else if (Keyboard.GetState().IsKeyUp(Keys.D))
            {
                IsKeyPressedD = false;
            }
            else if (Keyboard.GetState().IsKeyUp(Keys.A))
            {
                IsKeyPressedA = false;
            }
            else if (Keyboard.GetState().IsKeyUp(Keys.S))
            {
                IsKeyPressedS = false;
            }
        }

    }
}
