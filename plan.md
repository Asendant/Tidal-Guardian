
# Tidal Guardian – Full Game Plan

## 🌀 Overview
**Tidal Guardian** is a 2D no-engine action-strategy game where you play as a **spirit of the tides**, defending a **coastal village** from waves of sea monsters. You manipulate ocean forces—pushing, pulling, and shaping water—to repel, trap, or drown enemies before they reach the shore.

**Genre:** 2D Action Strategy  
**Theme:** Ocean, Spirit, Protection, Waves  
**Core Loop:** Survive escalating waves of monsters by managing energy and using tide powers effectively.  

---

## 🌊 Narrative Concept
Long ago, a coastal village formed a pact with the sea. When dark tides rise, the **Tidal Guardian**, an ancient ocean spirit, awakens to defend the village. Monsters born of the abyss surge toward land, and the Guardian must channel the rhythm of the ocean to drive them back.

---

## 🎮 Core Mechanics

### 1. Player Abilities
| Ability | Description | Effect | Energy Cost | Cooldown |
|----------|--------------|---------|--------------|-----------|
| **Push Wave** | Sends a surge outward from the cursor/spirit, knocking enemies back. | Deals light damage and pushes enemies toward the sea. | 10 energy | 0.5s |
| **Pull Tide** | Creates suction toward the cursor, dragging enemies into deeper waters. | Slows enemies and clusters them together for combos. | 15 energy | 1.0s |
| **Ripple Pulse** | Emits a circular shockwave that disrupts enemies nearby. | Minor damage, stuns small enemies. | 20 energy | 2.0s |
| **Flood Zone (Charged)** | Temporarily raises the tide in a chosen area. | Drowns slow enemies and blocks their path. | 35 energy | 5.0s |

### 2. Energy System
- **Spirit Energy (Mana):** Regenerates slowly over time.  
- Energy can also be gained by **defeating enemies** or **absorbing water orbs** that spawn in the ocean.  
- A visible energy bar shows current and max energy.  
- Using abilities drains the bar; timing and combo use matter.

### 3. Enemies
| Type | Description | Behavior | Weakness |
|------|--------------|-----------|-----------|
| **Coral Crawler** | Slow but tanky, crawls toward shore. | Direct approach | Push Wave |
| **Reef Runner** | Fast, low health swimmer. | Zig-zag toward shore | Ripple Pulse |
| **Abyssal Leaper** | Jumps over small ripples and water zones. | Predictable leaps | Pull Tide |
| **Tide Behemoth (Mini-Boss)** | Large monster that spawns every 5 waves. | Slow, creates shockwaves when near land | Flood Zone |

### 4. Village Health System
- The **village** has a **single HP bar (Spirit Blessing)**.
- Each enemy that reaches shore drains HP.  
- When HP reaches 0 → Game Over.  
- Visuals: cracks or darkness spreading across the village.

---

## 🔁 Game Loop

1. **Start of Wave:**  
   - A new wave begins; spawn enemies from ocean edges.  
   - Slightly increase spawn count and speed each wave.

2. **Combat Phase:**  
   - Player uses abilities strategically to prevent enemies from reaching land.  
   - Energy regenerates or is regained from defeated enemies.

3. **Wave Clear:**  
   - Short rest (2–3 seconds).  
   - Player regains partial energy.  
   - Ambient music softens before the next wave begins.

4. **Progression:**  
   - After each wave, difficulty ramps up:  
     - +Enemies  
     - +Speed  
     - +Mini-boss every 5 waves  
   - Track: "Longest survival time" and "Waves cleared."

5. **Game Over:**  
   - Triggered when the village HP hits 0.  
   - Show results screen (waves survived, enemies defeated).

---

## ⚙️ Systems Design

### Movement
- The spirit moves freely within a circular area near the shore (not deep sea).  
- Controlled by mouse or arrow keys.  
- Cursor determines direction of powers.

### Collision
- Enemies have circular hitboxes.  
- Push/Pull applies force vectors based on distance falloff.  
- Flood Zone modifies enemy speed and applies DOT (damage over time).

### Physics
- Simple velocity and damping model.  
- Push = outward impulse; Pull = inward impulse.  
- Ripples = radial waves with sine-based displacement visuals.

### Rendering
- Top-down 2D with layered sprites (ocean → foam → enemies → UI).  
- Optional shader for wave distortion and reflections.

### Audio
- Ambient ocean loop.  
- Distinct splash and impact SFX.  
- Soft chime for energy gain.  
- Rising drumbeat during high-intensity waves.

---

## 🧠 Economy and Balancing

### Energy
- Max Energy: 100  
- Regeneration: 5/sec  
- Gain per enemy defeated: +10  
- Each ability consumes a portion of this.  

### Wave Scaling
- Enemies per wave: `5 + (wave_number × 2)`  
- Enemy speed multiplier: `1.0 + (wave_number × 0.05)`  
- Mini-boss every 5 waves.

### Win/Loss Conditions
- **Win:** Survive a target number of waves (e.g., 20).  
- **Loss:** Village HP = 0.

---

## 🖥️ Technical Notes

### Target Platform
Desktop 2D (using raylib, Ebiten, or macroquad)

### Visual Style
- Minimalist ocean gradient background.  
- Stylized silhouettes for monsters.  
- Smooth ripple animations to emphasize movement and fluidity.

### Controls
| Input | Action |
|--------|--------|
| Mouse Click / Space | Push Wave |
| Right Click / Q | Pull Tide |
| E | Ripple Pulse |
| Hold Shift + Click | Flood Zone |
| ESC | Pause |

---

## 🧩 Stretch Goals
- Combo meter: higher score for chaining kills.  
- Passive upgrades between waves.  
- Seasonal cycles (storm mode, night tide).  
- Additional wave types: whirlpools, storms.  
- Local leaderboard.

---

## ✅ MVP Completion Checklist
- [ ] Basic player movement + targeting cursor.  
- [ ] Push and Pull powers functional.  
- [ ] Basic energy bar + regeneration system.  
- [ ] 2 enemy types with spawn patterns.  
- [ ] Village HP + Game Over condition.  
- [ ] Basic UI (HP, energy, wave count).  
- [ ] Background and ripple visuals.  
- [ ] Audio loop + SFX.  
- [ ] Wave scaling system.  
- [ ] Playable loop (endless survival).  

---

**Created for:** 1-month game jam (2-week personal dev window)  
**Design goal:** Fast, fluid, minimalist — focus on **motion and rhythm**.
