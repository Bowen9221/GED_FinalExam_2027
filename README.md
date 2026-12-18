Things that were implemented

Gameplay
A simple gameplay system where the player can move freely while the enemies slowly drift towards them

Damage wasn't working and I ran out of time to debug.

Singleton
A trophy system that collects playtime and sends it into the debug log.

Factory
A bullet spawner. I know it should be spawning different types of bullets, but for now it only spawns one.

Object Pooling
This one didn't get fully implemented, but is still there.

Currently the enemies spawn in but are instantly disabled due to it instantly running in Update, To fix this I would ensure that the pool is tied to the enemy health instead of a timer.

Plugin/DLL: I used Configurable Autosave as a way to ensure that my project would not get lost should Unity have crashed, and I used HierarchyV2 as an easier way to determine which gameObjects had scripts, which had transforms, and which were just transforms. This made it easier for me to find the scripts that I needed to update without looking through all of the gameObjects.


Things that I had planned

Eventsystem (Singleton + Observer)
My plan with the event system was to allow for trophies to be earned by score and enemies killed. This would be done by the observer watching how many enemies were killed and sending the amount to the singleton (AKA the listener)

Dirty flag (Checking if enemy was active or not)
The dirty flag would have been implemented as a way to prevent updates from happening to the enemies that were killed in game. This means no logic would be running until they are reactivated.

Tools used:
Lecture scripts for programming patterns (...\GED_FinalExam_2027\Assets\Pattern Templates)

Hierarchy V2 by Ahward: https://assetstore.unity.com/packages/tools/utilities/hierarchy-v2-388428
Configurable Autosave by Ahmed Afifi: https://assetstore.unity.com/packages/tools/utilities/configurable-autosave-313115

PlayerMovements by W.L.O. GAMES: https://assetstore.unity.com/packages/tools/game-toolkits/player-movements-camera-control-and-more-demo-243718
HealthSystem: https://assetstore.unity.com/packages/tools/game-toolkits/health-system-lite-health-bar-hitbox-248090
GOAP V3: https://assetstore.unity.com/packages/tools/behavior-ai/goap-v3-302434
RTween: https://assetstore.unity.com/packages/tools/utilities/rtween-high-performance-tweening-system-346366
2D Destruction: https://assetstore.unity.com/packages/tools/sprite-management/2d-destruction-pro-lite-411154
AStar 2D Pathfinding: https://assetstore.unity.com/packages/tools/behavior-ai/astar-2d-grid-pathfinding-250080
FastScriptReload: https://assetstore.unity.com/packages/tools/utilities/fast-script-reload-239351

All remaining files in the project were untouched, only added to the project as a "What if I need it" scenario.

If I forgot some, please forgive me, I added a lot to try and cover every what if scenario
