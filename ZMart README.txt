	Our core experience loop is a shop managing sim with two main phases, a pre-opening phase which lasts as long as the player likes and a shift phase that lasts twelve minutes. During the pre-opening phase the player's job is to prepare for the upcoming shift, this includes buying batteries that power the gate and ammunition for the gun from the shop menu, the two ways the player has to defend themselves from zombies. Lifting up the main shutter switches the game to its shift phase, which is where the store managing comes into play, the shop menu turns into some cameras. During the shift phase the main loop is managing customers, they walk in, wander, and then deposit their items at the counter, this is when you have a limited amount of time to scan them, see if they have any kind of mark to denote them as infected. If they do either the shutter is lowered or the gun is fired, stopping the zombie before it kills you, if they do not have marks then the customer's items are scanned, the player earns money, and the next customer walks in. Other than this during the shift phase the player also has to restock the shelves that the customers pick things up from, else the customer just leaves, and also place more batteries in the back to be able to keep using the shutter. Both of these things are accessed by teleporting using the camera console. When the clock strikes 8 again you can lower the shutter for free to have the shift be over, taking you back to the pre-opening phase.

	Our primary locomotion choice was roomscale, this is why the game is set within a small stall and why you have access to a teleport console. We think that it fits our experience because realistically behind a counter you would not be moving much anyways. We also believe that it helps with comfort because it is the type of locomotion least likely to cause motion sickness. However, we also implemented in the options menu the continuous motion locomotion system as an option because in the playtest gamers who were unlikely to experience motion sickness wanted more control so we gave it to them. This also fits our game because of the stocking section, the return button is attached to the player so the player can freely do their actions in one, allowing the player to feel like they are moving around the space.

	Our primary comfort considerations come in our form of locomotion, our form of rotation, and our way we pick up items. In terms of locomotion, it was already stated that we wanted to minimize motion sickness but also wanted to provide that comfort in control as an option so we picked primary roomscale with the option of continuous. For rotation we choose to have snapped rotation as the default and provide the option of smooth rotation in the options menu. We chose this consideration because again we wanted to reduce motion sickness and providing a snapped turn is a way to do it, however it is quite up to personal preference so we provided the option to pick which you are most comfortable with. Lastly the last consideration is the way we pick up items, originally we wanted to make it so that you had to grab every item like how you would in real life, going up to it and grabbing it. However, when the playtest happened we noticed a couple of things, this could cause problems if something landed out of reach of the player, it could be very uncomfortable if the player has little space, and it could involve lots of motion which could discomfort the player. Because of these reasons, in the interest of comfort to the player we decided to have our items be typically picked up from afar.

Team Contributions:





Rafael: My contributions to this project included generating the bitemarks, making the world timer/day counter and related events, the first draft of the shutter, and the scene texturing. In terms of VR stuff my experience included the first draft of the shutter, the grand majority of the gun code, and the battery placement. This had me work with non velocity-based grab interactables, velocity-based grab interactables, and socket interactables plus their integration into code. I also did some world space UI with the title screen, options menu, and the onboarding popups you see in the game.

Tyler lee: My Contributions,
-Item scanner 
-Items to scan
-Register money counting
-Human scanner 
-Jumpscare
-Customer ai
-Customer animations 
-Customer zombie transformation
-Customer Spawning 
-Customer Death resetting
-Merging bite generation with the customer character models

Deven Gurule:
-Store Scene design/layout
-Register:
	Security Camera UI/Logic
	Shop UI/Logic
	Helped with the Fence
-Teleportation
-Fade to Black Transition
-All Sounds
-All Lighting
-Managing GitHub
-Restocking Minigame