<details>
<summary>1.3.2 </summary>

* Fixed trees not being interactable.
</details>
<details>
<summary>1.3.1 </summary>

* Fixed sprites on new skin not disappearing on rails.
</details>
<details>
<summary>1.3.0 </summary>

* Fixed for HC.
* Added a skin for Regigigas.
</details>
<details>
<summary>1.2.1 </summary>

* Royal Crown
  * Fixed Bob-ombs getting 100% HP increase instead of damage increase per item stack.
* Moved artifact portal and artifact slab creation to LoP scripts which fixes loading crash.
* Added config option to disable Starman friendly fire.
</details>
<details>
<summary>1.2.0 </summary>

* Royal Crown
  * Bob-ombs now spawn with all elite affixes of the victim.
* Added artifact portal to the stage.
* Added Artifact of Bob-ombs.
  * _You have to find the code and unlock it._
</details>
<details>
<summary>1.1.4 </summary>

* Fixed an issue with game not loading if Regigigas is installed.
</details>
<details>
<summary>1.1.3 </summary>

* AC update.
* Bobombs spawned by Royal Crown now have negative health regeneration. This change was in 1.1.2.
  * _Specifically Bobombs spawned by Glacial elites tend to get stuck because they get frozen during their spawn state. I've tried debugging the issue and couldn't figure out how to fix it, so now they just die instead after a while. Which is in line with other creatures spawned this way._
</details>
<details>
<summary>1.1.2 </summary>

* Fixed Starman not working on clients. Overhauled how Starman works.
  * _This should make Starman more reliable, since now it is just an invisible explosion around you instead of collision detection which can be questionable at high movement speed._
* Coin now gives you enough money to buy a chest in addition to current effect.
* Made adjustments to rolling rocks so they are less stuttery on clients.
  * _There is more work to be done here but hopefully now rocks are smoother and don't break on high ping connections._
* Redid DCCS.
  * _First of all, this should've been done on 1.3.9 update to, well, update them to new patch. Second, I've had report that sometimes stage spawns with zero interactables, so this should hopefully fix it._
* Modified volume curve to close match volume on in-game music.
</details>
<details>
<summary>1.1.1 </summary>

* Fixed an issue causing the game to not load.
</details>
<details>
<summary>1.1.0 </summary>

* 1.3.9 update.
* Added King Bob-omb boss item: Royal Crown.
* Removed separate stage spawn configs for Bob-ombs, now there is a single config where you list stages that it can spawn in by coma.
</details>
<details>
<summary>1.0.8 </summary>

* Fixed an issue with MiniMapMod dropping performance to a crawl.
</details>
<details>
<summary>1.0.7 </summary>

* Removed diorama under the stage.
	* _Some people thought it was an easter egg, its not. I just forgot to remove it from the scene after I made it._
* Added sound effect on using teleporter to leave the stage and added music exit cue on teleporter being charged, similar to vanilla stages.
* Added missing dependencies.
</details>
<details>
<summary>1.0.6 </summary>

* Added log entry for the stage.
* Fixed some localization strings.
* Added "better" diorama.
* Added elite displays for Bob-omb and King Bob-omb for SoTS elites.
</details>
<details>
<summary>1.0.5 </summary>

* SoTS update.
* Rebalanced tree drops and exposed drop chances to config.
* 1UP and Coin now have models. I would love to still have sprites but Gearbox\Unity changes made so they have a very ugly box around them.
* Removed StageAPI dependency.
* Music might be a bit quiet compared to vanilla stages due to Wwise update. Let me know how it feels.
</details>
<details>
<summary>1.0.4 </summary>

* Exposed Bob-omb and King Bob-omb character spawn cards.
	* _You can find them in `SM64BBF.SM64BBFContent.CharacterSpawnCards`. Do note however that due to fact that I used ContentProvider csc are filled rather late, they will be null on plug-in load. Also King Bob-omb spawn card will be null if Regigigas is not installed._
* Added option to add Bob-ombs to any stage, including modded ones and Simulacrum.	
* Lowered volume and range of Bob-omb fuse sound. 
	* _You still should be able to hear them approaching you from behind. Just they would no longer block every other sound in 100m radius._
</details>
<details>
<summary>1.0.3 </summary>

* Removed SoundAPI dependency.
* Regigigas is now fully optional.
	* _Yes, that means if you don't have Regigigas installed King Bob-omb won't spawn._
</details>
<details>
<summary>1.0.2 </summary>

* Made OneUp world unique so it would no longer appear in printers.
</details>
<details>
<summary>1.0.1 </summary>

* Interactable trees now resemble their SM64 counterparts more closely.
* Bob-omb's "notice player" animation and sound now scale with attack speed.
* Bob-ombs now gain armor buff when they start exploding after noticing the player. Explosion behavior on low health is unchanged.
* Replaced game's jumppads with SM64 cannons with new sound.
* Maybe fixed "Look rotation viewing vector is zero" log spam.
* Fixed King Bob-omb having wild arms because animations broke somehow?
* Added elite displays to King Bob-omb.
* Added Bob-omb and King Bob-omb icons.
</details>
<details>
<summary>1.0.0 </summary>

* Initial release
</details>
