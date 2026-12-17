using UnityEngine;

// Lecture 11 §4.3: named layer numbers (must match Project Settings → Tags and Layers → User Layer 8–11).
// Layer 0=Default, 1=TransparentFX, 2=Ignore Raycast, 4=Water, 5=UI are built-in — we use 8–11.
public static class Layers
{
    public const int Ground = 8;
    public const int Player = 9;
    public const int Obstacle = 10;
    public const int Pickup = 11;

    // Cached masks (avoid LayerMask.GetMask string allocation per call)
    public static readonly LayerMask GroundMask = 1 << Ground;
    public static readonly LayerMask PlayerMask = 1 << Player;
    public static readonly LayerMask ObstacleMask = 1 << Obstacle;
    public static readonly LayerMask PickupMask = 1 << Pickup;

    // Lecture 11 §4.3: set up the collision matrix once at boot.
    // Start from "nothing collides between the 4 game layers", then turn on only the 3 pairs that matter.
    public static void SetupMatrix()
    {
        int[] all = { Ground, Player, Obstacle, Pickup };

        // First: turn off every pair among our layers (both directions).
        foreach (int a in all)
            foreach (int b in all)
                Physics2D.IgnoreLayerCollision(a, b, true);

        // Then: turn on only the three gameplay-meaningful pairs.
        Physics2D.IgnoreLayerCollision(Ground, Player, false);   // player lands on ground
        Physics2D.IgnoreLayerCollision(Player, Obstacle, false); // obstacle hits player
        Physics2D.IgnoreLayerCollision(Player, Pickup, false);   // collect cells / powerups
    }
}