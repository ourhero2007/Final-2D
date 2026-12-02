# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
One technical problem I had while building Milestone 1 was the ever dreaded NullExceptionError. 
In my HUD script, I was working on trying to get the checkbox checked once a required item was kicked. 
I called SetRequiredItems in GameController and ran the game, however, that created a NullExceptionError that said that the object was missing a refererence to an instance. 
At first, I was very overwhelmed by the amount of scripts that the error involved. 
Specifically, my NullException had to do with the GameController, HUD, Kickable, KickAttack, and ChecklistItemUI scripts.
The error wasn't present in all the scripts at the same time, but each time I would change something in the code, the error would shift between the five scripts. 
How this showed up in the game was that all three checkboxes and lobster, shrimp, and snail items would instantiate, but would not register the checkmark when kicked, and when I changed the code to try to fix that, only one UI checkbox and image of the shrimp item would show up. 
I was also wondering why the Kickable and KickAttack scripts were involved, because I was editing the SetRequiredItems method in HUD.cs and felt that it must've only been connected to GameController and ChecklistItemUI. 
However, after examining more closely, I realized that it was because all of the scripts call methods from each other in a domino line. 
KickAttack calls Kick from Kickable, Kickable calls Kicked from GameController, GameController calls SetRequiredItems from HUD, and HUD calls SetItem from ChecklistItemUI. 
This meant that if I had something wrong in one script's method, it would bring the entire structure down. 

The solution to the problem was in the SetRequiredItems method. 
The list above that method, _checklistItems, was empty which meant that referencing it in KickedItem would not work, thus the absence of checkmark when kicking the required item. 
This was because I didn't call Add(); in SetRequiredItems to Add the required item to the List for each GameObject in GameController's List. 
However, createItem, the variable I assigned to the Instantiate method for _checklistItemPrefab, I falsely assigned as a GameObject type. 
This meant that Add would not work because you couldn't convert a GameObject into a ChecklistItemUI class. 
So, what I had to do was change createItem's type to ChecklistItemUI. 
That meant I could Add createItem (AKA the instantiated item) to the _checklistItems list, and then referencing _checklistItems in KickedItem would not be null. 
Thus, removing the dreaded NullExceptionError, and allowing the game to register the kicked object as a required one, and instantiating the checkmark!


### Milestone 2
Tell me about a technical problem you encountered while building your final and how you solved it. MAKE SURE you describe your SOLUTION, not just your problem, with technically accurate terms, and cite something specific in your code (like a specific class name or method name). Give details about your PERSONAL thought process and your steps for problem-solving. Be thorough; you will probably need to write 1-2 paragraphs.

## Playtesting Reports
### Milestone 1
#### Report 1
- Report for @randomroll: i playtested your build and it looks pretty great so far! other than the double-kick bug (i also have that one smh) i found a bug where on the small platform above the chocolate with the green background, I was unable to jump for a period of time (but I was able to walk). i don't know how repeatable it is because i tried again and it didn't happen, but there's something. other than that i'd suggest adding more items but im sure ur planning to do that for part 2.

- Report from @quint.org: The overall game seems to work pretty well, I like the level layout and even though the explosion animation loops, it's a good sign that you've already got it somewhat implemented.
Bugs: #1: At one point I got stuck in one of the platforms when coming at it from the side, though I was only stuck for a few seconds. #2: Not necessarily a bug, but the camera seems very far to the right, which makes moving to the left somewhat difficult.

#### Report 2
- Report for @quint.org: i love the movement in your game, it feels very quick and fun! the level design is pretty unique, also i like how we both chose to design the game space left/right instead of up/down. you are missing the idle and jump animations, which is part of the animation requirement for milestone 1.  however it is great that you got the points counter down!

- Report for @sourch1p: i really like the visual design of your level, it looks really cool! it could use some visible barriers, and unfortunately it seems like the UI does not show up. I like the movement and the power of the player's jumps, it works well with the gamespace being oriented up/down. one bug i found was that the player falls through the ground at the end of the game, but it didn't seem to repeat and can be easily fixed for milestone 2.

- Report from @sourch1p: Visually, the game is amazing! Mechanics seem to work as intended. The only issue I could find was that the kick fires twice, but I believe many people are having this issue. In order to challenge the player a bit more, I think the max time could be shortened. That being said, there is little to complain about as far as a unique level with working mechanics goes. You even went beyond what was expected for the first milestone and made the explosions. I did notice that the explosions seem to go on forever though. But that's alright since it was extra anyway! Overall great job meeting the requirements while making the visuals amazing as well!

### Milestone 2
#### Report 1
- Report from @randomroll: appreciate your music choice lol, heres a couple of bugs i found:
the explosion vfx and sfx dont play the full thing (animation clip or audio), they get cut off early.
the movement feels a bit sluggish at times, and i was able to jump off the side of a platform which probably shouldn't happen.
also for the double kick bug i was able to fix it by using Input.GetKeyDown(KeyCode.Space) rather than Input.GetKey(KeyCode.Space) so the kick only sets the trigger once every time you click space.
other than those, it seems pretty good!

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)