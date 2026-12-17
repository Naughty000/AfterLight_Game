// Lecture 21 §2: interface = a promise without code.
// Implemented by anything that can be hit by a hazard (today: PlayerHealth).
// The caller (Obstacle) never names a concrete class — it only knows IHittable.
public interface IHittable
{
    void OnPlayerHit(Obstacle source);
}