using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public enum InputKey{
    none=0,w=1,a=2,s=3,d=4,left=5,right=6,space=7
}
public class InputData
{
    public bool request;
    public int InputKey;
    public InputData(bool request,int InputKey)
    {
        this.request = request;
        this.InputKey = InputKey;
    }
}
public class InputDevice
{
    public static Keyboard keyboard;
    public static Mouse mouse;
    public static Gamepad gamepad;
    public static Touchscreen touchscreen;

    static InputDevice()
    {
        keyboard = Keyboard.current;
        mouse = Mouse.current;
        gamepad = Gamepad.current;
        touchscreen = Touchscreen.current;
    }
    public static InputData PlayerInput() {
        if (keyboard.wKey.wasPressedThisFrame)
        {
            return new InputData(true, (int)InputKey.w);
        }
        if (keyboard.sKey.wasPressedThisFrame)
        {
            return new InputData(true, (int)InputKey.s);
        }
        if (keyboard.aKey.wasPressedThisFrame)
        {
            return new InputData(true, (int)InputKey.a);
        }
        if (keyboard.dKey.wasPressedThisFrame)
        {
            return new InputData(true, (int)InputKey.d);
        }
        if (keyboard.spaceKey.wasPressedThisFrame)
        {
            return new InputData(true, (int)InputKey.space);
        }
        if (mouse.leftButton.wasPressedThisFrame)
        {
            return new InputData(true, (int)InputKey.left);
        }
        if (mouse.rightButton.wasPressedThisFrame)
        {
            return new InputData(true, (int)InputKey.right);
        }
        return new InputData(false, (int)InputKey.none);
    }
}
