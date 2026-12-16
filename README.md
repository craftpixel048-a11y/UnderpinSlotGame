\# Unity Slot Game



\*\*Developer:\*\* Anushree Y  

\*\*Assignment:\*\* Underpin Services – Unity Developer Internship  

\*\*Unity Version:\*\* 2022.3.62f3  

\*\*Language:\*\* C#



\## Game Overview



A playable three-reel slot machine game developed in Unity using C#. The game features randomized outcomes, smooth reel animations, virtual credits and winning payouts.



\## Core Features



\- Three independently spinning reels

\- Smooth acceleration and deceleration

\- Sequential reel stopping

\- Randomized symbol selection using Unity's Random.Range

\- Three matching symbols winning condition

\- Virtual credit management

\- Prevention of overlapping spins



\## Game Rules



\- Starting credits: 1,000

\- Bet per spin: 10 credits

\- Winning payout: 100 credits

\- Click the lever to spin the reels.

\- Match all three centre symbols to win.

\- Press Continue to dismiss the winning popup.



\## Instructions to Run WebGL Build



The WebGL build is available in `Build/WebGL`.



Serve this directory using a local web server configured to support Brotli-compressed Unity WebGL files, including the appropriate Content-Encoding and Content-Type headers.



Alternatively, open the source project in Unity 2022.3.62f3, select WebGL in Build Settings and use Build And Run.



\## Bonus Features



\- Animated lever interaction

\- Winning result popup

\- Background music

\- Reel spinning and stopping sound effects

\- Button interaction sounds

\- Dynamic credit, bet and win displays



\## Thought Process and Approach



The project follows a modular approach, separating gameplay management, reel movement, UI updates, popup handling and audio management.



Random outcomes are generated before each spin. Each reel then animates independently and stops at its assigned symbol. Coroutines manage spin timing and sequential stopping.



The game evaluates the final symbols after all reels stop, updates the virtual credits and displays a winning popup when appropriate.



The main development priorities were smooth gameplay, clear visual feedback, maintainable code and reliable player interaction.



\## Opening the Unity Project



1\. Clone or download this repository.

2\. Add the project folder to Unity Hub.

3\. Open using Unity 2022.3.62f3.

4\. Open the SlotGame scene.

5\. Enter Play mode.

