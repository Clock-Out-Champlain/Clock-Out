
# Proof of Concept (PoC)

**Project:** Clock Out  
**Developers:** Bryce Dion and Carl Walz  
**Engine:** Unity  
**Target Platform:** PC

## 1. Assumption Under Test

We believe that Clock Out's main survival gameplay will work as intended, allowing players to manage their security door, monitor its heat, complete tasks using their tablet, and survive until the end of their shift. If these systems do not work together reliably, the project should pivot toward simplifying the door and task mechanics.

## 2. Why This Is Our Riskiest Assumption

The main gameplay loop is one of the most important parts of Clock Out. Players need to manage multiple things at once while trying to survive.

The main area acts as the player's safe room. From there, players can interact with the security door leading into a dark hallway, monitor the Door Heat meter, and use their tablet to complete different tasks.

This is a risky assumption because several systems need to work together. The door needs to function correctly, the heat indicator needs to display properly, the tablet needs to allow players to complete tasks, and the survival timer needs to work throughout the game.

If these mechanics do not function correctly, players may experience problems that interrupt the main gameplay experience.

## 3. Pass/Fail Criteria

The PoC will be considered a PASS if:

- The player can move around the main area.
- The security door can be opened and closed using W.
- The player can use the door to protect themselves from threats.
- The Door Heat meter displays and updates correctly.
- The tablet can be opened and closed using E.
- The player can complete minigames and make progress on tasks.
- The survival timer functions correctly.
- The player can complete a full shift without major gameplay-breaking issues.

The PoC will be considered a FAIL if major problems prevent players from using the door, completing tasks, or continuing their shift.

## 4. Proof of Concept Results

**Outcome: Partially Passed**

### What We Built

We have already implemented most of the main gameplay systems for Clock Out.

These include:

- A main area that acts as the player's safe room.
- A security door that players can open and close.
- A Door Heat indicator.
- A tablet system that allows players to access different minigames.
- A task tracking system.
- A survival timer.
- The main gameplay environment and hallway.

### Testing Evidence

We recorded gameplay footage showing Clock Out running during an actual playthrough.

During the recorded playthrough, the player was able to progress through the game and reach the final moments of what appeared to be a successful run. However, the player died during the last few seconds.

This demonstrated that the game was playable, but the run did not confirm a successful completion.

### What We Learned

We learned that the main gameplay systems are already in place and that the game is playable. Our focus should now shift toward fixing remaining issues, improving visual presentation, and making sure the different systems work reliably together.

## 5. Scope Update

Since most of the main gameplay systems have already been implemented, we are focusing on improving existing features instead of creating completely new systems.

### Must Have

- Fix major gameplay-breaking bugs.
- Make sure the security door works correctly.
- Make sure the Door Heat system functions properly.
- Ensure all implemented minigames work.
- Make sure the tablet opens and closes correctly.
- Ensure task tracking and the survival timer work properly.
- Maintain a playable experience from beginning to end.

### Should Have

- Improve the tablet interface.
- Improve the appearance of the main area.
- Improve lighting and environmental visuals.
- Improve animations and gameplay transitions.
- Adjust gameplay difficulty where necessary.

### Could Have

- Add additional visual effects.
- Add more environmental details.
- Improve sound effects and audio.
- Add extra visual polish to the user interface.
- Add optional gameplay improvements.

### Changes Made

Our development focus has shifted from building the main gameplay systems to fixing existing issues and improving the overall quality of Clock Out.

We want to make the game feel more complete, improve how everything looks, and make sure the gameplay is consistent and enjoyable.

## 6. Alpha Milestone Tasks

For the Alpha milestone, our main priorities are:

- Fix remaining bugs in the existing gameplay systems.
- Test the security door and Door Heat mechanics.
- Test all implemented tablet minigames.
- Improve the tablet and other user interfaces.
- Improve lighting and the appearance of the main area.
- Test the task tracking and survival timer.
- Adjust gameplay balance based on playtesting.
- Test the complete game from beginning to end.
- Make final improvements to the overall presentation.

## 7. Main Gameplay Area

This screenshot shows the player's main safe area, security door, Door Heat meter, and the hallway leading outside.

![Clock Out Main Area]
(docs/images/Screenshot 2026-11-27 224405.png)

## 8. Demo and Project Links

**GitHub Repository:**  
https://github.com/Clock-Out-Champlain/Clock-Out

**Gameplay Demonstration:**  
[Insert your existing gameplay video link] (Probrable will add after done game and it will be one youtube)

**Playable Build:**  
(https://clock-out-champlain.github.io/Clock-Out/WebGL/)
