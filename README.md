# Babysiter

## Get the Babies to Bed

Right-click the floor to move your character. Babies run away when you get close, so approach them from the side opposite the bed to guide them toward the center of the room.

Get every baby into the bed to win. Click **Restart** to play again.

## UnityEvents

| Event | Invoked by | Listener | What happens |
| --- | --- | --- | --- |
| `onBabyChanged(int)` | `BabyCounter.cs` | `BabiesLable.cs` | Updates the number of babies left. |
| `onScoreChanged(int)` | `ScoreCounter.cs` | `ScoreLabel.cs` | Updates the score. |
| `onGameOver` | `BabyCounter.cs` | `GameOverUI.cs` | Shows the game over panel and pauses the game when no babies remain. |

https://github.com/jammingg/Babysiter