# 2D-Pathfinding
This repository contains a simple to use tool to implement 2D pathfinding into 2D unity projects. This pathfinding tool uses a nodal approach combined with the A*-algorithm. This tool is based on simple components to mark the area that your character will be able to walk in. You can easily preview this area that is marked with dots, each representing a waypoint that will later be used to calculate the path your character takes.

Logic for moving the player character through the scene is included, but you can optonally turn it off in case you want to use your own logic. 2D-Pathfinding also offers a wide range of customizing options, so you can fine-tune many variables to fit your needs.

## Download Instructions (please read!)
Simply clone or download this repository as a zip-file. The "PointAndClick_Pathfinder" folder you may simply drag into your project. But if you want to go through the tutorials, please make sure to install the current version of the "Tutorial Framework"-package by Unity in your project (by finding it in the Unity Registry in the Package Manager) so the tutorials can be properly displayed. Then drag the "Tutorial_Package" into your scene and import it. This is a unity package to ensure all references are kept within the tutorial's progression logic. To get started head to the "Tutorials"-folder and follow the three-part tutorial (starting from "Player Mover") that teaches you how to setup 2d-pathfinding in your scene - without having to build the scene from scratch. Should you get stuck in the tutorial: You can also find a written version of the tutorial in this repository along with a detailed documentation of all features provided in this tool.



# FAQ

## My character is not moving.
Please make sure the “Speed”-variable in the connected agent profile is not set to 0. Otherwise, check if there is a “No path found”-error message in your console. Maybe the waypoint grid in your scene is not connected because it is completely split by an obstacle. In this case you should probably choose a higher grid density or adjust your scene’s geometry to allow the character to pass through the gap.

## I can’t see any waypoints in my scene after spawning them.
First off, make sure there wasn’t any error message displayer after trying to spawn the grid. If not, check the connected “Waypoints Settings” object. Make sure that none of the values are set to 0. If this also isn’t the case, press “Toggle Waypoint Visibility” in the waypoint creator. Perhaps you accidentally disabled their visibility.

## The tutorials are not displaying correctly / are not starting.
Installing the package of this tool should normally also install unity’s tutorial framework package, which is needed in order to make tutorials playable. Please check under “Windows” -> “Package Manager” -> “In Project” if the “Tutorial Framework” package (the tutorials were made using version 4.0.4) is installed. If not, install it by searching for it under “Unity Registry”.

## How do I integrate this tool into my own game’s logic?
This tool provides you with many possibilities to integrate this tool into your own game’s code. Check out the provided documentation for resources on how to do so.

## My game is stuttering when initializing a grid rebuild.
Calling the GridRebuild method on every frame could potentially lead to performance issues. This method is not optimized to be used with dynamic obstacles, but rather should only be called once.

## My player character behaves weirdly upon reaching its destination.
Make sure the “Stopping Distance” in the connected agent profile of your player mover component is not set to any big value. 0.1 is the recommended default value for this variable to produce a satisfying result.

## What’s the difference between using the overlap tolerance or using the player’s radius when instantiating the waypoint grid? And what option will produce better results?
The difference between using the overlap tolerance variable and using the player’s radius is, that during instantiation each waypoint will check if it’s blocked (placed on an obstacle) by assessing its proximity to the next obstacle either by its own size or the player’s radius. Overlap tolerance like the name implies offers some tolerance to this. A high tolerance means the waypoint could partially sit on an obstacle and could be very close to it (please note that the circle sprites do not resemble the waypoint’s size but rather they have a box collider around them). By using the player radius, you can guarantee that there is always enough space between the character and an obstacle. So, one could argue using player radius is the “safe” option while using overlap tolerance offers more flexibility.

## Can I have multiple grids on top of each other?
No, currently this is not supported and will lead to “Path not found”-errors.

## Sometimes no path is being drawn by the line renderer.
No path is being drawn if the path has been smoothed before movement.

## My character still walks infront of the obstacle even though I set it up with the layer switcher component.
Please make sure the collider on the child object where the layer swichter component is located is set to "IsTrigger".
