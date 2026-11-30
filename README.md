# GDIM 31 Final: 2D
## Devlogs
### Milestone 1
One problem I had was that the cheese would fly when I kicked it, but its box stayed unchecked. The spots for the cheese and coffee icons were also blank. Since the cheese was already moving, I figured the kick itself was working, so I checked how `Kickable.Kick()` was connected to the checklist. It pushed the item but never told the game controller which item I kicked.

I fixed this by adding `_gameController.Kicked(gameObject, _rarity)` after `AddForce()` and initializing the `List<ChecklistItemUI>` in `HUD`. I filled in `SetItem()` so each row stores its item and shows its sprite. Then I made `FoundItem()` switch the empty box to a checkmark. When I tested it again, both food icons showed up, and kicking the cheese checked only the cheese box.

### Milestone 2
TODO.

## Playtesting Reports
### Milestone 1
#### Report 1
The bug involved I think is that when group of object are together when you kick them as a whole, everything moves but only the one that has contact with the player is counted (i think this is very confusing). Also jumping from platforms to paltform sometimes you get stuck between platforms when they are placed too close vertically, so I think the platform design should be improved. 

#### Report 2
I like the icon and check box at top, it was pretty cute. But I feel the jumping motion gets stuck between some closer layers, and feels weird as sometimes it does not jump as far as my expectations. Also was not sure how the score were calculated are there any values for each type.

### Milestone 2
#### Report 1
TODO.

#### Report 2
TODO.

## Open-Source Assets
- [Interior sprites](https://rcpstd.itch.io/interior-tileset-asset-pack-16x16)
- [Ninja cat sprites](https://opengameart.org/content/cat-fighter-sprite-sheet)
- [Food sprites](https://ghostpixxells.itch.io/pixelfood)
- [More food and item sprites](https://ipixl.itch.io/pixel-art-items-part-1)