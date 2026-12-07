# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
One problem I had was that the cheese would fly when I kicked it, but its box stayed unchecked. The spots for the cheese and coffee icons were also blank. Since the cheese was already moving, I figured the kick itself was working, so I checked how `Kickable.Kick()` was connected to the checklist. It pushed the item but never told the game controller which item I kicked.

I fixed this by adding `_gameController.Kicked(gameObject, _rarity)` after `AddForce()` and initializing the `List<ChecklistItemUI>` in `HUD`. I filled in `SetItem()` so each row stores its item and shows its sprite. Then I made `FoundItem()` switch the empty box to a checkmark. When I tested it again, both food icons showed up, and kicking the cheese checked only the cheese box.

### Milestone 2
One problem I had was that the Common, Uncommon, and Rare counts stayed at zero when I kicked food. I checked that the text labels were connected in Unity, then looked at HUD.UpdatePointsText() in the HD script. I found that the code was sending the counts to the game-over screen, so the labels I could see while playing never changed.

I fixed UpdatePointsText() so it writes to the three labels on the gameplay screen. When I kick a food item, GameController.Kicked() checks its rarity and adds one to the matching count. For example, kicking a Rare item changes the Rare count from 0 to 1. I kept the counts on the results screen too. When the timer runs out, GameController.EndGame() sends the same Common, Uncommon, and Rare counts to GameOverUI.Activate(), along with the final score. 

Another problem that is not so technical is that my level design were weird indicated by my milestone 1's play test where some of the players felt the jumping between levels were not so smooth. So I rebuilt the whole scene to make the level steps longer and reduce numbers of small steps as those would usually block player's jumping movements. 

## Playtesting Reports
### Milestone 1
#### Report 1
Name: Jack Chen \
The bug involved I think is that when group of object are together when you kick them as a whole, everything moves but only the one that has contact with the player is counted (i think this is very confusing). Also jumping from platforms to paltform sometimes you get stuck between platforms when they are placed too close vertically, so I think the platform design should be improved. 

#### Report 2
Name: Terry Li\
I like the icon and check box at top, it was pretty cute. But I feel the jumping motion gets stuck between some closer layers, and feels weird as sometimes it does not jump as far as my expectations. Also was not sure how the score were calculated are there any values for each type.

### Milestone 2
#### Report 1
Name: Nick Dong\
One small bug was that when I was jumping from bagel level to the level with beer, I would get stuck but I manage to get on the beer level by going to chocolate level on the left first then jumping to the beer layer. Experience-wise it was a pretty chill and easy game to play. It was easy to navigate. It would be a leisure, and one time game to play for me.

#### Report 2
Name: Emily Qu\
This is a timed cat game, where you try to kick as many things off the shelves as you can before time runs out. The goal was easy to understand, but I am not sure if this is a bug or not is that sometimes the jump movement was longer than my expecations making my jump movement not as usual as previous games I have played. There were one spot where I got stuck where the levels height was shorter than my cat so I was not able to jump onto the next level. 

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)