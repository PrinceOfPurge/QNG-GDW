## Final Course Project:

Christopher Shin (100974007): 

  Game Design Pattern improvements from the previous assignment:

<img width="591" height="291" alt="image" src="https://github.com/user-attachments/assets/12209504-bcba-45e0-8b7d-d8b3bbbe0f86" />

<img width="569" height="336" alt="image" src="https://github.com/user-attachments/assets/4f468fdc-2cca-41e1-9347-4f7e3504ef59" />
  
  I made the factory pattern more decoupled by using Interfaces. I also used Interfaces because the spawning logic was going to be the same for all zombies. I also improved the Singleton EnemyWavesSpawner to use object pooling for better optimization.

  
  Object Pooling:

  <img width="595" height="726" alt="image" src="https://github.com/user-attachments/assets/1e637ee2-944f-410e-90a1-bbe94fd120b7" />

  I did object pooling for the spawning of enemies so the game doesn't have to do as much instantiation and garbage collection as before. This is a direct improvement to the enemy spawn manager, which was the singleton before. The way I implemented it was to have an enemy prefab and a queue. In Start, I instantiate a bunch of enemies up to a maximum and enqueue them. I also have a get method to retrieve enemies from the queue. Then, in Update, I run a timer that periodically uses that method to create enemies over time.
      
  
  Observer:
  
  <img width="677" height="419" alt="image" src="https://github.com/user-attachments/assets/c867a3da-196a-4b48-b230-f858bdd1a273" />
  
  For observers and state, I wanted to do the observers part of the requirement because I could see many things that can benefit from it. One of them is what I implemented, which is a UI or HUD update that changes when an action is done. This is done by creating an interface for Observers that just has the method OnNotify, which would receive notifications from the subject. The subject is an abstract class that holds a List of observers and methods to add observers, remove observers and to notify all observers. I also made it so notifying the observers passes some values to provide more information, which was important for the UI. I also made an enum class that holds player actions, which are passed into the notify observers method; this is to differentiate what the player will do. This benefits the game as it decouples the relationship between the receiver and the senders, so there are fewer errors and dependencies.


Additional Sources:

https://www.youtube.com/watch?v=NY_fzd8g5MU

https://www.geeksforgeeks.org/c-sharp/object-pooling-in-unity/

# Bilal Rehman 100921929

Health Observer:

<img width="635" height="524" alt="image" src="https://github.com/user-attachments/assets/152b6bd4-dfc1-4a6e-a007-99dde9a3852d" />

For the observer I wanted to create a health warning as in the game there's no feedback for losing health. So there's an observer for the players health and player health states. When a certain state is reached the script will give a message warning that the player's health is low. OnHealthChange subscribes to player health rather then constantly checking in update. and also unsubscribes if the player dies or if the scene is changed. I set up four different concrete health states that the Interface uses. Since the states are instantiated during awake they can be reused. Also during awake the context for health is established. when the player takes damage it invokes OnHealthChange. UpdateHealth updates the State. ChooseState looks at the fraction of health and once health drops to the low threshold returns low. Which then transition the State. 

Optimization using dirty flag:

<img width="476" height="370" alt="image" src="https://github.com/user-attachments/assets/10a2bc27-29c1-41be-99cb-d514e5dcc689" />

One thing that caught my eye was that the enemy tracking movement was updating needlessly because the player is stationary. So to optimize this I have decided to use a dirty flag. A dirty flag works great because the player isn't moving so the flag is set to dirty but if the player moves later on in future development then the dirty flag can account for that as well. It also helps optimization if they are a lot of enemies in the later rounds as it saves cpu usage for other things rather then math. lastTargetPosition remains the same and is only changed when the player is out of the movement threshold. There is a movement threshold because the player switches seats so I want the monsters to attack the side the player is on. only when the player switches seats is when the enemy movement target is recalculated saving cpu processing. The vector normalization and rotation is only calculated when the flag is dirty. When the player is not moving the enemy uses the last calculated target area and doesn't recalculate until the player changes seats.

---

## Gomagan Prabagar 100944940
Improvements from the last assignment:
- Added object pooling to the spawning resources.
- Added a barebones achievement system and used the observe pattern. 

Observer Pattern:

<img width="350" height="443" alt="image" src="https://github.com/user-attachments/assets/1be9f775-c1df-442c-adb5-4a69967f5b14" />

<img width="350" height="308" alt="image" src="https://github.com/user-attachments/assets/f3abccf7-e947-4259-a1a1-00ce06203e1b" />

<img width="350" height="496" alt="image" src="https://github.com/user-attachments/assets/d8cecfed-5c84-45e7-bdee-13bfe4551e8c" />


The ResourceManager singleton has a public AddResource method which is called when the player clicks on a resource to collect it. 

The singleton has an action called OnResourceCollected which it invokes when the AddResource method is called. 

ResourceObserver listens to this action and if it gets invoked, it adds 1 to the currentResourceCount variable, and if that reaches 10, it prints a statement telling the player they unlocked an achievement. It then makes the achievementRecieved variable true so that it doesn't run anymore. 




## AI disclousure:
## Bilal Rehman: 
AI was used for the ideation for what to optimize. The game is pretty simple so I was not sure what to optimize. AI was also used for this error where the enemy wasn't taking damage and was phasing through the truck. I wasn't sure why the enemy wasn't taking any damage. Lastly I used AI to help me show the difference between enemy movement with dirty flag and without as I forgot to record the performance before making edits. 

<img width="989" height="555" alt="image" src="https://github.com/user-attachments/assets/6d7e0fea-d49e-4073-9f2a-85c5d2a8c49a" />


## Gomagan Prabagar:
- Used Github Copilot to resolve a merge conflict.
- Used Gemini to study about observer, state, and optimization patterns.
- Used Gemini to ask about an annoying bug that kept giving errors to unity's resourcepool and it was a one line change.

##Course Project Check in


## About the Game:
Awakened is a monster shooter where the player is stuck in a car. The storyline will start with Sheriff going to investigate a missing persons report when they hear some breaking news on their radio. This broadcast will be about how monsters have taken over their town and to hide and take shelter. Hearing that the protagonist crashes into a barricade. The player has a basic pistol and has limited ammo to start. The player must open the door to get a better view and shoot the zombies. The added layer of difficulty is that the player can only look in one direction, left or right. Switching between sides has a short delay. 

## Group Members and tasks: 

  ### Christopher Shin (100974007):
    - Wave Manager Singleton
    - Custom Shooting command pattern design
    - Zombie Spawning Factory design 

    
  ### Bilal Rehman (100921929):
    - Audio Manager Singleton
    - Character Customization command
    - Trees factory

  ### Gomagan Prabagar (100944940):
    - Resource Manager Singleton
    - Collect / Use Resource Command
    - Resource Drop Factory

## How we created the group
The way we created this group was by seeing who in the class is someone that we have worked with in the past or someone we know. We also decided based on the projects we are working on, such as a GDW game. 

Gant Chart Progress Tracker:

<img width="1629" height="847" alt="image" src="https://github.com/user-attachments/assets/bd3445f4-0489-4b14-b829-4f6f4a136f05" />



## What was Done: 

### Christopher Shin:

#### Singleton:
I built a WaveManager singleton where only one exists in the scene and manages and creates waves of enemies. This is done by creating a base singleton script that the WaveManager would inherit from. The base singleton checks if there are others like it and deletes them, and runs the Don't Destroy On Load function to make it persistent. The reason I made it this way is so that it's easier to manage enemy spawning. This would benefit the game, as there would be a lot of zombie enemies, and it would require a wave system. I think it would also be useful so that other scripts can access the function in the WaveManager. 

<img width="300" height="370" alt="image" src="https://github.com/user-attachments/assets/e383c8bf-cd4d-48a4-b1b3-3529647f1de3" />


#### Command Design Pattern:
I followed this video (https://www.youtube.com/watch?v=vX8ewYpbIGk) as well as this one (https://www.youtube.com/watch?v=oLRINAn0cuw) to go into more depth on how command design patterns work and are used in Unity. First, I created an abstract command class that has the abstract method Execute. Then I made a shootCommand script that inherits from it. This script executes the shoot function in playerShoot. The reason I implemented it this way is so you can track which shooting action the player has done. This is useful for this project as there could be different ways to shoot and guns that use different ammo. 

<img width="470" height="360" alt="image" src="https://github.com/user-attachments/assets/b4536f0e-1ad9-4117-bc76-3c81abdd775d" />


#### Factory:
I built a factory that can spawn different types of zombies or enemies. I first made a base Enemyspawner and a base enemy script, both are abstract, so the child has to inherit their functions. The base enemy has public and protected variables and functions that the child can inherit. The base EnemySpawner has an abstract spawn method that the child has to override to write their own implementation. I did it this way so that you can spawn entities without knowing what class they are, and it makes spawning enemies easier. This is great for this game as it is all about clearing hordes of enemies and fighting many different ones. 

<img width="450" height="280" alt="image" src="https://github.com/user-attachments/assets/1803bc56-9e24-488f-9305-c56e5c7466b3" />




### Gomagan Prabagar:

#### Singleton:
I built an Inventory Manager and named it "ResourceManager". How this works is that it tracks the three resources (Bullets, Grenades, MedPacks) and it sees how much of each the player is holding. It also has a Max value for each so you can only hold a limited amount of each resource. This script has two public methods. AddResource takes in a string value and checks if the resource hit its limit, and if to it refuses to take the item but if it didn't hit the limit, it adds one to the amount of that resource you have and returns true so that the script that calls this can delete the resource from the scene. The second method is called UseResource which also takes in a string value and sees if you have atleast 1 of this resource. If so, it will return true and then subtract 1 from its count. This singleton also features a public int called currentResourceCount which tracks the amount of resources in the scene that haven't been collected yet and is used by two different scripts to add and remove the resources from the scene.

<img width="300" height="313.87" alt="image" src="https://github.com/user-attachments/assets/49d5bb8f-269f-4e9f-8f2f-c83656d1b05e" />


#### Command Design Pattern:
I also followed the video shared by Christopher Shin to see how exactly to implement the command design pattern in unity. I then created an interface called ICommand which has a barebones method called Execute(). I then made another script called CollectCommand and made it inherit from ICommand and has a public method called Execute which basically calls upon the spawned resource and calls .Add() which will add it to the inventory if you have space.

<img width="300" height="177.71" alt="image" src="https://github.com/user-attachments/assets/8d7efbcc-e4fa-4d21-87f8-3ad5538abc20" />


#### Factory:
I created a resource spawner factory called ResourceSpawner. It keeps track of 3 gameobject prefabs (bullet, grenade, and medpack) and all these prefabs also have the Resource script. The ResourceSpawner has a private method called SpawnRandomResource() which uses UnityEngine.Random to pick out of the 3 gameobjects and then Instantiate it. It also has another helper method that returns the right prefab when given in the string.

When this script first runs, it will call the SpawnRandomResource 5 times in a for loop. This script also has a value called MAXRESOURCE which is set to 5 so that there can only be 5 resources on the platform at a time and never more. There is also an Update method and if there are less than the MAXRESOURCE amount of resources in the platform, it will call SpawnRandomResource every second. The currentResourceCount exists in the ResourceManager singleton because another script also has to access it so it made sense to move that variable to the singleton. 

<img width="300" height="378" alt="image" src="https://github.com/user-attachments/assets/05cd6998-cd10-4ff8-9d37-226dc9d3eac6" />

#### Resource:
This script is attached to all the resources and has an Init function that sets it's position to a random position on the platform. It also has a public method called Add() which the CollectCommand script calls so that the item can be collected. The Add method also calls the AddResource method in the ResourceManager singleton and if that returns true, it will subtracts 1 from currentResourceCount in the ResourceManager singleton so that the ResourceSpawner script can spawn one more resource to fill the 5 max resource on the platform thing, and also destroy itself from the platform. 

### Bilal;

Singleton:
The original game uses fmod so I thought that using a audio manager that uses fmod would be perfect for this project. and because fmod creates lots of changes regarding banks and whatnot using the singleton pattern is perfect for this specific use case. This audio manager plays the ambient rainfall sounds and can be used to add even more sounds and other music.  It has the framework to be further expanded on based on the needs of the game. It has different functions and methods to mess around with the audio. 
<img width="242" height="314" alt="Screenshot 2026-10-29 222249" src="https://github.com/user-attachments/assets/12113ed4-2488-4807-877e-ed7e5dc8c76d" />

Command:
for the command design pattern I thought that it would be nice if the player could have a chance to customize the characters skin as it was just red before. And this fits in perfectly for command because the system doesn't need to know what colour they pick the system just has to change it. So the scripts show 5 options 3 skin tones, undo and redo buttons. the player simply clicks on the button and then that in return changes the mesh of the character to said colour. the player can then click redo or undo to compare colours. 
<img width="336" height="330" alt="Screenshot 2026-10-29 222259" src="https://github.com/user-attachments/assets/9c0a60d6-a65b-4cf6-bb83-06b88c9d8266" />

Factory:
The game scene is very boring and dry and not very plain so to add to the vibe of the game I had created a factory design to mass produce trees in the game. so there's two types of trees and what the code does is that it spawns in trees at random sizes around the spawn points. and this gives the effect of looking like a real forest and doesn't look like a cardboard cutout. and more trees can be spawned in by pressing the "t" key. This adds a level of realism because the trees are different and random just like in real life.
<img width="515" height="534" alt="image" src="https://github.com/user-attachments/assets/2928e90c-e4d2-4f4f-9c6a-f048bd991210" />

## Plugin
The plugin is supposed to make it easier to create resources in the future. In the current implementation, it would take a prefab and then a name and then create a new prefab inside the resources location that can be easily accessed. Right now, it just creates a prefab and names it, but in the future, we plan to add more features that makes modifying and accessing the resources much easier. I've also used this video to help me make the plugin: https://www.youtube.com/watch?v=34736DHWzaI

The plugin inherits from the EditorWindow class which is a native unity class. It then calls upon OnGUI, which is an event of EditorWindow that tells unity what to render. Inside this, I put the resource name input and the gameobject prefab reference and also a button that when clicked, creates the new resource prefab and places it inside the ResourcePrefabs folder. 

I also put [MenuItem("Tools/Resource Creator")] on top of ShowWindow so that there would be a new tab in unity called Tools and under it you can see the Resource Creator plugin. 

Plugin Demonstration Link: https://youtu.be/6GrSQrZl0dc

<img width="500" height="408.4042" alt="image" src="https://github.com/user-attachments/assets/5ea0fb4e-d58b-495f-be1f-a24931c95e5b" />


## AI use disclosure

### Gomagan Prabagar
I've used AI, along with youtube videos and lecture slides for better help with understanding what the patterns are and ideas on what kind of what kind of systems I can build with the patterns, though I wrote all the code and architecture for these patterns myself without relying on AI. 

I also used AI to help me remember how to do Raycasting on unity for the collect feature. This was faster than searching up a video to remind me how to raycast on unity and raycasting wasn't a requirement that I had to do for the project so I believe this is fine. 

I've also used AI to refresh my memory on how to access the project folder from script and also documentation on asset utilities such as Refresh(), and prefab utilities such as SaveAsPrefabAssets which I needed to make the plugin. I did not generate the script with ai, but used it to learn of various unity functions and how to access folder paths and save a prefab to a folder using script. 

I did also have an accidental AI use where copilot automatically added the name to the README updates. I only realized its doing that to the README name after updating it for a few times. This wasn't Intentional and everything I wrote in the README itself was without any AI help. 

### Bilal Rehman 
I had a few issues with fmod not properly loading the audio assets so I have used AI to help me remove the errors and debug my code since I am not familiar with fmod. AI was used for fixing errors pertaining mismatching the naming of some functions as well as the GUI layout showing errors. I also made some logic errors in my code so AI was used to help with that. AI was only used to help me with the errors. 


Additional Sources Referenced:
https://learn.ontariotechu.ca/courses/40729/files/6485310?module_item_id=923232

https://learn.ontariotechu.ca/courses/40729/files/6605717?module_item_id=931566

https://www.geeksforgeeks.org/c-sharp/object-pooling-in-unity/
