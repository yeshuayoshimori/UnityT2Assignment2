Hungry herd 

Yeshua Nieto Medellin PG30

19/12/26

A small creature simulation where you place creatures, feed them, and keep the herd alive.


GOAL

Get the herd of creatures to eat 10 meals within 30 seconds to win.
You lose if time runs out.
The timer starts when you place your first creature.


HOW TO PLAY

1. Open SampleScene Scene and press play.
2. Place the creatures with the left click, the timer will start as soon as you place one.
3. Place food with right click and make the creatures eat it.
5. Creatures run away from the Threat object (the cubes) in the scene.
6. Some cubes aren't marked as threats, so you have to try your luck.
7. Try to win with as less as possible creatures.


CONTROLS

Left click:	Spawn creature
Right click:	Spawn food
R:		Restart


UNITY EVENTS

UnityEvent			DECLARED IN				INVOKED BY							LISTENED TO BY


onMealsChanged<int>		GameManager				GameManager.HandleEat						GameHud.ShowMeals (AddListener OnEnable, RemoveListener OnDisable)

onTimeChanged<int>		GameManager				GameManager.Update						GameHud.ShowTime (AddListener / RemoveListener)

onCreaturesChanged<int>		GameManager				GameManager.RegisterCreature, GameManager.HandleDied		GameHud.ShowCreatures (AddListener / RemoveListener)

onGameEnded<string>		GameManager				GameManager.End							GameHud.ShowEnd (AddListener / RemoveListener)

OnEat				Creature				Creature.EatRoutine						GameManager.HandleEat (AddListener in the code), CreatureAnimator.HandleEat

OnDied				Creature				Creature.Kill							GameManager.HandleDied (AddListener in code as well)

OnCreatureSpawned<Creature>	CreatureSpawner				CreatureSpawner.Spawn						GameManager.RegisterCreature (in the Inspector)
