using UnityEngine;

// Lecture 13 §2: predict before you build.
// A designer's calculator — NOT wired into gameplay.
// Use it to answer "can the player clear a gap of X m?" without running the game.
//
// Reference: your PlayerController uses VelocityChange semantics on jump:
//   rb.linearVelocity.y = jumpVelocity
// Gravity = Physics2D.gravity.y * Rigidbody2D.gravityScale
//   Physics2D.gravity.y = -9.81, gravityScale = 3  →  g = 29.43 m/s²
public static class JumpMath
{
    // Effective gravity of the player (positive value, m/s²).
    public static float EffectiveGravity()
    {
        var player = PlayerController.Instance;
        if (player == null) return 9.81f * 3f;
        var rb = player.GetComponent<Rigidbody2D>();
        float scale = rb != null ? rb.gravityScale : 3f;
        return Mathf.Abs(Physics2D.gravity.y) * scale;
    }

    // Peak height of a jump from the given initial velocity, m.
    public static float Height(float jumpVelocity, float gravity)
    {
        return (jumpVelocity * jumpVelocity) / (2f * gravity);
    }

    // Seconds from launch to landing back on the ground.
    public static float FlightTime(float jumpVelocity, float gravity)
    {
        return 2f * jumpVelocity / gravity;
    }

    // Meters traveled sideways during one jump (horizontal input at moveSpeed).
    public static float Range(float moveSpeed, float jumpVelocity, float gravity)
    {
        return moveSpeed * FlightTime(jumpVelocity, gravity);
    }

    // Seconds around the takeoff edge in which pressing jump still clears a gap of `gap` m.
    // coyote = extra forgiveness seconds; set 0 if not implemented.
    public static float Window(float range, float gap, float moveSpeed, float coyote = 0f)
    {
        return Mathf.Max((range - gap) / moveSpeed + coyote, 0f);
    }

    // Convenience: log a report for the current player values.
    // Call from a temporary script or a Tools menu to check tuning.
    public static void LogReport()
    {
        var p = PlayerController.Instance;
        if (p == null) { Debug.Log("[JumpMath] No player in scene."); return; }
        float g = EffectiveGravity();
        float h = Height(p.jumpVelocity, g);
        float t = FlightTime(p.jumpVelocity, g);
        float r = Range(p.moveSpeed, p.jumpVelocity, g);
        Debug.Log($"[JumpMath] g={g:F2} m/s² | jump vel={p.jumpVelocity:F1} | "
                + $"height={h:F2} m | flight={t:F2} s | range={r:F2} m");
    }
}