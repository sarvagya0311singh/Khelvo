# Build "Sky Stack": a 3D neon tower-stacking game

You are a senior game developer and visual designer. Build the complete, finished game described below. Everything you need is in this document: rules, numbers, colours, shaders, camera, motion, sound, text and layout. **Do not ask me any questions and do not leave anything as a TODO.** Where I give a number, a hex colour or code, use it exactly, because these values were tuned together. If something small is not covered, choose whatever best fits the mood in section 2.

---

## 1. What to deliver

- One self-contained `index.html` that I can open and play. Plain JavaScript, no framework, no build step.
- **three.js** version `0.187.0`, loaded as an ES module through an import map:
  ```html
  <script type="importmap">
  { "imports": { "three": "https://cdn.jsdelivr.net/npm/three@0.187.0/build/three.module.js" } }
  </script>
  ```
- Fonts from Google Fonts: **Unbounded** (800), **Silkscreen** (400), **JetBrains Mono** (400, 700), **Schibsted Grotesk** (400, 700).
- No image, model or audio files. Everything is geometry, shaders and synthesised sound.
- The game fills the whole window and works with mouse, touch and keyboard, on desktop and phones.
- If you are working inside an existing React or Next.js project instead, build it as one component with the same behaviour, create the scene in an effect, and clean everything up on unmount.
- Give me the full code, never fragments or "rest stays the same".

---

## 2. The idea and the mood

**In one line:** slabs slide in from alternating sides, you drop each one on the tower, whatever hangs over is sliced off, and perfect timing makes the tower grow back.

**The mood is a night drive climbing into space.** You start in a warm magenta dusk near a neon grid floor. As the tower rises, the sky cools to violet, then deep blue, then near-black, and stars come out. The colours of the tower itself walk slowly round the colour wheel, so a tall tower becomes a rainbow record of the run.

Design principles to follow in every decision:

1. **The tower is the hero.** The background is dark and soft, and the slabs are bright, flat and clean. Nothing in the background is ever as bright as the newest slab.
2. **One input, readable in a second.** The only action is "drop". Every bit of feedback answers one question: how good was that drop?
3. **Three clearly different outcomes.** Perfect = light, ring, chime, growth. Sloppy = slice, tumble, click, small shake. Miss = fall, buzz, bigger shake, camera pulls back.
4. **Mistakes stay visible, skill repairs them.** A bad drop makes the tower thinner, and a streak of perfects widens it again. That comeback is the heart of the game.
5. **Clean geometry over effects.** Isometric view, crisp edge lines, no textures, no real-time shadows, no bloom pass. Depth comes from two lights and the edge lines.

---

## 3. Colour palette

| Name | Hex | Used for |
|---|---|---|
| void | `#07050d` | page background, clear colour, dark text on buttons |
| night | `#0d0919` | top of the starting sky |
| panel2 | `#1c1432` | pedestal |
| grid | `#2a1d4a` | grid lines, pedestal self-glow |
| magenta | `#ff2e97` | main accent, horizon glow, first slab colour |
| sunset | `#ff7a45` | slab colour, button gradient |
| gold | `#ffc857` | slab colour, "PERFECT" text |
| mint | `#3dffc5` | slab colour, "good" value in the HUD |
| sky | `#5ad1ff` | slab colour, light from above |
| violet | `#9b6bff` | slab colour, pedestal edges |
| ink | `#f6f0ff` | main text, perfect ring |
| mist | `#b9acd6` | secondary text |

**Why these colours:** the base is a plum-black rather than pure black, so the magenta glow feels like it belongs to the air. The accents are six neon colours of similar strength, spaced round the wheel, so any slab reads clearly on any sky.

### Slab colour by height

Slabs move through `magenta → sunset → gold → mint → sky → violet → magenta…`, taking **7 levels** per step (42 levels for the full circle). Blend in **HSL, along the short way round the hue wheel**, using sRGB values. Do not blend in RGB: it turns muddy between gold and mint, while HSL gives clean greens.

```js
const STOPS = ['#ff2e97','#ff7a45','#ffc857','#3dffc5','#5ad1ff','#9b6bff'].map(c => new THREE.Color(c));
const A = {h:0,s:0,l:0}, B = {h:0,s:0,l:0};
const lerp = (a,b,t) => a + (b - a) * t;
function lerpHue(a, b, t, out) {
  a.getHSL(A, THREE.SRGBColorSpace);
  b.getHSL(B, THREE.SRGBColorSpace);
  let dh = B.h - A.h;
  if (dh > 0.5) dh -= 1;
  if (dh < -0.5) dh += 1;
  const h = (((A.h + dh * t) % 1) + 1) % 1;
  return out.setHSL(h, lerp(A.s, B.s, t), lerp(A.l, B.l, t), THREE.SRGBColorSpace);
}
function colorFor(level, out) {
  const f = level / 7, i = Math.floor(f), n = STOPS.length;
  return lerpHue(STOPS[i % n], STOPS[(i + 1) % n], f - i, out);
}
```

### Sky colour by height

A vertical gradient. Between these stops, blend linearly by level:

| Level | Bottom | Top | Feeling |
|---|---|---|---|
| 0 | `#3b1240` | `#0d0919` | warm magenta dusk |
| 18 | `#2c1656` | `#0b0820` | violet evening |
| 40 | `#132a52` | `#07050d` | cold deep blue |
| 75 and above | `#1d0d36` | `#020106` | space |

---

## 4. Scene and the 3D look

### World numbers

```js
const BASE = 3;            // slab width and depth at the start
const SLAB_H = 0.55;       // slab thickness
const RANGE = 4.8;         // how far a slab slides either side of the tower
const TOL = 0.12;          // perfect-drop tolerance
const GROW = 0.16;         // growth per perfect once the streak is 3 or more
const VIEW = 5.6;          // half the visible height on wide screens
const MIN_HALF_W = 6.4;    // never show less than this half width (phones)
const ELEVATION = 0.6;     // camera height angle in radians, about 34 degrees
const HOME_ANGLE = Math.PI / 4;
```

### Renderer

`antialias: true`, `powerPreference: 'high-performance'`, pixel ratio capped at 2, clear colour `#07050d`. Keep three.js defaults for the rest: sRGB output, no tone mapping, no shadow maps.

### Camera: true isometric feel

Use an **OrthographicCamera** (near 0.1, far 1200). With no perspective, every slab stays the same size however high you climb, and overlaps are easy to judge.

```js
const aspect = w / h;
const halfW = Math.max(VIEW * aspect, MIN_HALF_W);
const halfH = halfW / aspect;   // left/right = ∓halfW, top/bottom = ±halfH
```

Place it 300 units away and look at `(0, camY, 0)`:

```js
x = Math.cos(angle) * Math.cos(ELEVATION) * 300
y = camY + Math.sin(ELEVATION) * 300
z = Math.sin(angle) * Math.cos(ELEVATION) * 300
```

At the home angle you see the top face and two side faces of each slab. Slabs from the −x side enter from the upper left, slabs from the −z side from the upper right.

### Lights: how the flat 3D look is made

- `HemisphereLight(sky #5ad1ff, ground #ff2e97, 0.9)`: cool from above, warm from below.
- `DirectionalLight(#ffffff, 1.6)` at `(4, 10, 2.5)`. Because it is off-centre, the top, right and left faces each get a different brightness. That three-tone shading is the whole 3D effect, so no shadows are needed.

### Slab

Each slab is a group scaled to `(width, 0.55, depth)`, sharing one unit cube and one `EdgesGeometry`:

- **Body:** `MeshStandardMaterial`, colour and emissive both set to the slab colour, `emissiveIntensity 0.22`, `roughness 0.42`, `metalness 0.08`. The slight self-glow keeps the shaded sides colourful instead of grey.
- **Edges:** `LineSegments`, `LineBasicMaterial`, the slab colour blended 55% towards white, `opacity 0.95`, transparent. These thin light edges give the crisp neon-glass finish and separate slabs of similar colour.

### Pedestal and floor

- **Pedestal:** a `3 × 14 × 3` block directly under the first slab (top face at `y = -SLAB_H / 2`). Colour `#1c1432`, emissive `#2a1d4a` at 0.4, roughness 0.7, edges `#9b6bff` at 0.85 opacity. It is dark on purpose, so the first magenta slab pops.
- **Grid floor:** `GridHelper(90, 45, '#ff2e97', '#2a1d4a')` at `y = -SLAB_H / 2 - 4`, opacity 0.45, transparent, no depth write. You leave it behind as you climb, which sells the height.

### Sky shader

A full-screen `PlaneGeometry(2, 2)` with `depthTest: false`, `depthWrite: false`, `renderOrder -10`, `frustumCulled = false`.

```glsl
// vertex
varying vec2 vUv;
void main() {
  vUv = position.xy * 0.5 + 0.5;
  gl_Position = vec4(position.xy, 0.9999, 1.0);
}

// fragment
uniform vec3 uTop, uBottom, uGlow;
uniform float uGlowAmt, uStars, uTime, uAspect, uScroll;
varying vec2 vUv;
float hash(vec2 p) { return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453); }
void main() {
  vec3 col = mix(uBottom, uTop, smoothstep(0.0, 1.0, vUv.y));
  col += uGlow * exp(-vUv.y * 3.2) * uGlowAmt;            // light rising from the horizon
  vec2 p = vec2(vUv.x * uAspect, vUv.y + uScroll) * 46.0;  // star cells
  vec2 cell = floor(p);
  vec2 f = fract(p) - 0.5;
  float h = hash(cell);
  float on = step(1.0 - 0.09 * uStars, h);
  vec2 off = vec2(hash(cell + 1.37), hash(cell + 7.13)) - 0.5;
  float d = length(f - off * 0.6);
  float tw = 0.55 + 0.45 * sin(uTime * 1.7 + h * 50.0);    // twinkle
  float star = on * (1.0 - smoothstep(0.0, 0.14, d)) * tw * smoothstep(0.08, 0.6, vUv.y);
  col += star * vec3(1.0, 0.9, 1.0) * 0.9;
  gl_FragColor = vec4(col, 1.0);
  #include <tonemapping_fragment>
  #include <colorspace_fragment>
}
```

Update every frame, where `level = Math.max(0, camY / SLAB_H)`:

- `uBottom`, `uTop`: from the sky table in section 3
- `uGlow`: always `#ff2e97`
- `uGlowAmt`: from 0.42 at level 0 down to 0.08 at level 60, then constant
- `uStars`: `clamp(0.25 + level / 45, 0.25, 1)`, so stars multiply as you climb
- `uScroll`: `camY * 0.012`, so stars drift down slowly (parallax)
- `uTime`: seconds since the start; `uAspect`: width / height

### Floating dust

170 `Points` in a `30 × 36 × 30` box around the camera height. Colours cycle through gold, magenta, sky, mint, ink. Additive blending, opacity 0.75, no depth write, `sizeAttenuation: false`, size `3.2 × pixelRatio`, with a soft round dot texture drawn on a 64 px canvas (white radial gradient: alpha 1 at the centre, 0.55 at 35%, 0 at the edge). Each dot rises at 0.15 to 0.6 units per second and sways by `sin(time * 0.6 + phase) * 0.12` units per second. When a dot is more than 18 units above or below `camY`, wrap it by 36, so the dust follows you up forever.

---

## 5. Rules and drop logic

1. The run starts with one 3 × 3 slab at level 0. The first moving slab travels along **x**, the next along **z**, and they keep alternating.
2. A new slab copies the size and position of the top slab, sits one `SLAB_H` higher, starts at `-RANGE` on its axis and slides back and forth between `-RANGE` and `+RANGE`, measured from the top slab. Constant speed, instant turn at each end.
3. **Speed** in units per second: `3.4 + Math.min(level, 70) * 0.055`, where level is the number of slabs in the tower. It climbs gently and stops at 7.25, so it gets tense but never unfair.
4. On drop, compare centres on the moving axis: `delta = moving - top`, `size` = the slab's length on that axis, `overlap = size - Math.abs(delta)`.

### A. Perfect: `Math.abs(delta) <= 0.12`

- Snap the slab exactly over the one below. Nothing is cut.
- `streak += 1`, and update the best streak.
- **Growth, the most important rule: if `streak >= 3`, add 0.16 to both the width and the depth, each capped at 3.** The third perfect in a row already grows it, and so does every perfect after that until the streak breaks. It grows equally on all sides from the centre, so it slightly overhangs the slab below, and the player sees the tower widen again.
- Growth never passes the original 3 × 3 size. It repairs mistakes and cannot make the game trivial.

### B. Sloppy: some overlap, but not perfect

- Streak back to 0.
- The kept part has length `overlap` and centre `(top + moving) / 2`. The next slab uses this new size, so mistakes carry forward.
- The cut part has length `Math.abs(delta)` and centre `kept + Math.sign(delta) * size / 2`. It becomes falling debris in the same colour.

### C. Miss: `overlap <= 0`

- The whole slab falls and the run ends. Show the game-over panel after **1.1 seconds**, so the player sees what happened.

### Score

Each successful drop gives `1` point. A perfect gives a bonus of `Math.min(5, streak)` on top. So perfects in a row pay 2, 3, 4, 5, 6, then 6 each. "Height" is the number of slabs placed, not counting the first one.

---

## 6. Game feel: exact feedback

| Event | What happens |
|---|---|
| Any successful drop | The slab flashes: `emissiveIntensity` jumps to 1.1 and falls to 0.22 over 0.35 s |
| Perfect | Ring + "PERFECT" text + chime |
| Perfect streak of 3+ | All of the above, the slab grows, and the HUD streak value turns magenta |
| Sloppy | Cut piece tumbles away, short click, tiny shake (0.12) |
| Miss | Slab tumbles, low buzz, bigger shake (0.35), camera pulls back to show the whole tower |

**Perfect ring.** A flat square frame with a hole exactly the size of the slab and a border 0.07 of the slab's size, lying on its top face (`y + SLAB_H / 2 + 0.01`). Colour `#f6f0ff`, additive blending, double sided, no depth write. Over **0.7 s** it expands and fades out:

```js
r.t += dt / 0.7;
const e = 1 - Math.pow(1 - Math.min(1, r.t), 3);   // ease-out cubic
const grow = 1 + e * 0.9;
mesh.scale.set(w * grow + e * 0.6, 1, d * grow + e * 0.6);
material.opacity = Math.max(0, 1 - r.t);
```

It is a square, not a circle, so it reads as the slab's own shape sending out a wave of light.

**"PERFECT" text.** HTML text, centred, 20% from the top. Shows `PERFECT`, then `PERFECT ×2`, `PERFECT ×3` and so on. Unbounded 800, `clamp(1.1rem, 0.8rem + 1.6vw, 1.9rem)`, letter-spacing 0.06em, colour `#ffc857`, `text-shadow: 0 0 18px #ff2e97, 0 0 4px #ff7a45`. Animate with the Web Animations API, 900 ms, `cubic-bezier(0.2, 0.8, 0.2, 1)`:

| Offset | Opacity | Transform |
|---|---|---|
| 0 | 0 | `translate(-50%, 10px) scale(0.85)` |
| 0.2 | 1 | `translate(-50%, 0) scale(1.06)` |
| 0.6 | 1 | `translate(-50%, -6px) scale(1)` |
| 1 | 0 | `translate(-50%, -22px) scale(1)` |

**Falling pieces.** Gravity 26 units/s². With `sign = Math.sign(delta)`, a cut piece starts with velocity `1.6 * sign` along the moving axis and `1.2` upwards, and spins at 3.2 rad/s so that it tips outwards over the edge (moving on x: `rotation.z` at `-sign * 3.2`; moving on z: `rotation.x` at `sign * 3.2`). A missed slab keeps its direction of travel instead: velocity `dir * speed * 0.4` along the axis, `0.5` upwards, spin 2.2 with the same signs using `dir`. Edge lines fade between 1.2 s and 2.2 s; remove the piece after 2.4 s.

**Shake.** Each frame, move the camera and its target together by `(Math.random() - 0.5) * shake`, and reduce `shake` by `1.4 * dt`. Short and small: a tap, not an earthquake.

---

## 7. Camera movement

All camera easing is frame-rate independent: `value = lerp(value, target, 1 - Math.exp(-dt * k))`.

- **Start screen:** the camera circles the first slab at 0.28 rad/s.
- **On start:** set `camY` to -1.5 and ease the angle (k = 4) forward to the next full turn of the home angle, so it swings into place without spinning backwards.
- **While playing:** follow the tower with k = 3.2. Target `camY = topY - 1.4 - Math.max(0, halfH - 5.6) * 0.35`, where `topY` is the centre height of the top slab. The last part gives tall phone screens more room above the tower.
- **Game over:** with k = 2.2, reveal the whole tower as a reward. With `lo = -3` and `hi = topY + SLAB_H`, aim at `(lo + hi) / 2` and zoom to `Math.min(1, halfH / ((hi - lo) / 2 * Math.cos(ELEVATION) + 2.4))`.
- **New run:** zoom back to 1.

---

## 8. Sound (Web Audio, no files)

Short and quiet. Create or resume the `AudioContext` inside the first click. Sound is on by default, with a mute button that remembers the choice.

`tone(type, f0, f1, duration, volume, delay)`: an oscillator gliding exponentially from `f0` to `f1`; gain rises from 0.0001 to `volume` in 5 ms, then falls exponentially to 0.0001 by the end.

| Event | Recipe |
|---|---|
| Start | `tone('sine', 880, 660, 0.06, 0.08)` |
| Perfect | three rising sine notes: `(660, 660, 0.35, 0.12)`, `(990, 990, 0.45, 0.10, delay 0.11)`, `(1320, 1320, 0.5, 0.06, delay 0.22)` |
| Sloppy | 30 ms of white noise fading to zero, through a band-pass at 2600 Hz (Q 3), gain 0.28, plus `tone('sine', 1900, 1500, 0.05, 0.096)` |
| Miss | `tone('sawtooth', 220, 110, 0.25, 0.06)` |

---

## 9. Screens, HUD and text

HTML and CSS over the canvas. The HUD, the PERFECT text and other non-button layers use `pointer-events: none`.

**HUD.** Chips 0.75rem from the top edges. Top left: `HEIGHT` and `PERFECT` (shows `—` at zero, `×2` and so on otherwise). Top right: `SCORE`, `BEST` and the mute button. Save the best score in `localStorage`, wrapped in try/catch. Hide the left chips on the start screen.

- Silkscreen, 0.7rem, uppercase, letter-spacing 0.06em; padding 0.35rem 0.65rem; background `rgb(7 5 13 / 0.72)` with a 6px backdrop blur; border `1px solid rgb(255 46 151 / 0.22)`.
- Labels `#b9acd6`, values `#f6f0ff`. The streak value turns mint `#3dffc5` at 1 or 2, and magenta `#ff2e97` with a stronger border at 3 or more.
- Two cut corners: `clip-path: polygon(0 0, calc(100% - 8px) 0, 100% 8px, 100% 100%, 8px 100%, 0 calc(100% - 8px))`.

**Panels.** Centred text over the live scene, max width 26rem. Background: `radial-gradient(120% 80% at 50% 100%, rgb(255 46 151 / 0.18), transparent 60%), rgb(7 5 13 / 0.62)` with a 3px backdrop blur, fading in over 260 ms.

- Small line: JetBrains Mono 0.72rem, uppercase, letter-spacing 0.22em, magenta.
- Title: Unbounded 800, uppercase, `clamp(1.5rem, 1rem + 2.4vw, 2.6rem)`, text filled with `linear-gradient(180deg, #fff 10%, #ffc857 55%, #ff2e97 100%)`, plus `drop-shadow(0 0 18px rgb(255 46 151 / 0.45))`.
- Body: Schibsted Grotesk 0.95rem, line-height 1.55, `#b9acd6`, with bold parts in `#f6f0ff`.
- Button: min height 2.75rem, JetBrains Mono 700, 0.78rem, uppercase, letter-spacing 0.16em, background `linear-gradient(90deg, #ff2e97, #ff7a45)`, text `#07050d`, 10px cut corners in the same style as the chips. Hover: 8% brighter. Press: `scale(0.97)`. Keyboard focus: a clear `#ffc857` outline.

**Exact text**

| Screen | Small line | Title | Body | Button |
|---|---|---|---|---|
| Start | `3D // TIMING` | `Sky Stack` | Slabs slide in from alternating sides. **Click, tap or press Space** to drop. Whatever hangs over the edge is sliced off; three perfect drops in a row grow the slab back. | `Start stacking` |
| Game over | `TOWER DOWN` | `{height} high` | Score **{score}** · best perfect streak **{bestStreak}** | `Stack again` |

---

## 10. Controls and technical rules

- **Drop:** left click, tap or Space. Use `pointerdown`, not `click`, so it feels instant. Drop only when the press lands on the play area, not on a button.
- One drop per Space press: ignore key repeat, and call `preventDefault` so the page never scrolls.
- Ignore drops for the first 0.2 s of a run, so the click or key that pressed "Start" can never drop the first slab. Enter also starts or restarts from a panel.
- `touch-action: none` and `user-select: none` on the game.
- Use `requestAnimationFrame` with `dt` in seconds, capped at 0.05, so switching tabs never makes anything jump. Pause while the tab is hidden.
- Resize with a `ResizeObserver`, and draw once straight after each resize to avoid a flash.
- Share the cube, edge and ring geometry between all objects. Dispose of materials when debris, rings and old towers are removed. Restarting many times must not leak memory.
- With `prefers-reduced-motion: reduce`, turn off the screen shake.
- If WebGL is not available, show a friendly message instead of a blank screen.
- It should hold 60 fps on a normal laptop and a mid-range phone.

---

## 11. Avoid these mistakes

- A perspective camera, real-time shadows, bloom, textures or glossy reflections. They break the clean look.
- Blending slab colours in RGB.
- Growing the slab only on the moving axis. It must grow in **both** width and depth.
- Starting growth on the fourth perfect. It starts on the **third**.
- Letting slabs grow larger than 3 × 3.
- Measuring the perfect tolerance as a percentage. It is always 0.12 units, so small slabs stay fair.
- Showing the game-over panel instantly, before the slab has fallen.
- Pure black or plain grey anywhere.

---

## 12. Check your work before you answer

1. The first slab is magenta on a dark violet-edged pedestal, under a magenta-to-plum sky with a few stars.
2. Slabs come from the upper left, then the upper right, and keep alternating.
3. A sloppy drop cuts off exactly the overhang, the piece tips outwards and falls, and the next slab has the new size.
4. Two perfects do not change the size. The third adds 0.16 to both sides, and so does each one after, up to 3.
5. 26 perfect drops in a row give a score of exactly **146**.
6. Around level 14 the slabs are gold, around 21 mint, around 28 sky blue. By level 40 the sky is deep blue and full of stars.
7. After a miss there is a 1.1 s pause while the camera pulls back, then the panel appears over the full tower.
8. Restarting works every time and never drops a slab by accident.
9. On a 375 px wide phone, the full slide of the slab, the tower and the HUD all fit.
10. There are no console errors.

Now build the whole game and give me the complete, ready-to-run code.
