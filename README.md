# GAME-EGN Final
Space invader mockup, A and D to move left and right, hold W or Space to shoot. Press R to restart, there is also holding E to show time elapsed, though it's only shown in engine log.

# Scene Setup
I re-used my car model for the canon with all material changed to unlit green to match, and the deer as the alien (it's a hostile mimic) with all material changed to white to match the color in the game.
The main BG is just a plane with black material on it, and I changed the default skybox into something more "retro" which I found in Unity's default materials called "SpatialMappingWireframe."

# Singleton & Factory
For singleton I have a game manager and scenes manager:
- The game manager handles score calculation and also announces score changes.
- The scenes manager handles restarting the scene as well as showing how much time elapsed in the scene.
Factory is used for spawning bullets (holding space to shoot).

# Observer & State
I used observer in the GameManager to announce the score change to GameEvent, which has the UIDisplay subscribes to. The UIDisplay then updates the HUD for scores.

There's also announcer in CharController too, it announces the HP when it's initialized as well as being hit. The UIDisplay updates the HP in HUD for HP from GameEvent.

For state (PlayerState script), I used 2 states for the player canon: moving and dead. Moving handles the movement, while dead modifies the player model to change color and scale. Default is moving state, and when hp is <= 0, the dead state is switch in.

# Dirt Flag & Pooling
Dirty flag is used for score (gamemanager) and HP calculation (charcontroller), the flag is marked true in the beginning for both to update the HUD from N/A to 0 and 3 respectively. It only updates when the flag is true, which happens when either the bullet hits an alien, or player gets hit by alien.

Pooling is used for player's bullet, it pre spawned a set of bullets and deactivates when it's either hit an alien, or reached it's despawn time. More will spawn if the bullet spawned more than the preset amount.

# Plugin & DLL
I used third party plugin from Unity Asset store called DOTween. It allows nice animations which I used for the bullet, it shrinks in 0.25 seconds when hit the alien. This is for juicing up the game a bit

# Credit
Project re-uses in class activities + labs codes and assets, with major modifications to fit the current game chosen.
