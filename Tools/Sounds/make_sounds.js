// Makes every sound effect from maths (no recordings, so nothing to license).
// Run from the project folder:  node Tools/Sounds/make_sounds.js
// Phone speakers play almost nothing below about 300 Hz, so each sound carries its punch at 400-4000 Hz.
const fs = require('fs');
const path = require('path');

const RATE = 44100;
const OUT = path.join(__dirname, '..', '..', 'Assets', 'Audio');

// Same "random" numbers every run, so a rebuild gives identical files.
let seed = 1;
const random = () => {
  seed = (seed * 16807) % 2147483647;
  return seed / 2147483647;
};
const noise = () => random() * 2 - 1;

const make = seconds => new Float32Array(Math.round(seconds * RATE));
const fall = (t, seconds) => (t < 0 ? 0 : Math.exp(-t / seconds));

/** Adds a tone that slides from one pitch to another and dies away. */
function tone(out, { at = 0, from, to = from, slide = 0.05, decay, gain, square = 0 }) {
  let phase = 0;
  for (let i = Math.round(at * RATE); i < out.length; i++) {
    const t = i / RATE - at;
    phase += (2 * Math.PI * (to + (from - to) * Math.exp(-t / slide))) / RATE;
    const wave = Math.sin(phase);
    out[i] += gain * fall(t, decay) * (wave * (1 - square) + Math.tanh(wave * 5) * square);
  }
}

/** Adds noise between two pitches (a band) that dies away. */
function hiss(out, { at = 0, low, high, decay, gain, attack = 0 }) {
  const a = 1 - Math.exp((-2 * Math.PI * high) / RATE);
  const b = 1 - Math.exp((-2 * Math.PI * low) / RATE);
  let l1 = 0, l2 = 0, h = 0;
  for (let i = Math.round(at * RATE); i < out.length; i++) {
    const t = i / RATE - at;
    l1 += a * (noise() - l1);
    l2 += a * (l1 - l2);
    h += b * (l2 - h);
    out[i] += gain * (attack > 0 ? Math.min(t / attack, 1) : 1) * fall(t, decay) * (l2 - h);
  }
}

/** Struck metal or glass: tones that do not fit one musical note, the high ones dying first. */
function ring(out, { at = 0, base, decay, gain, parts = [1, 1.51, 2.23, 2.94] }) {
  parts.forEach((p, i) => tone(out, { at, from: base * p, decay: decay / (1 + i * 0.7), gain: gain / (1 + i * 0.6) }));
}

function save(name, out, { peak = 0.9, drive = 1 } = {}) {
  let max = 0;
  for (let i = 0; i < out.length; i++) {
    out[i] = Math.tanh(out[i] * drive);
    max = Math.max(max, Math.abs(out[i]));
  }
  const edge = Math.round(0.0008 * RATE);
  const end = Math.round(0.012 * RATE);
  const data = Buffer.alloc(44 + out.length * 2);
  data.write('RIFF', 0); data.writeUInt32LE(36 + out.length * 2, 4); data.write('WAVEfmt ', 8);
  data.writeUInt32LE(16, 16); data.writeUInt16LE(1, 20); data.writeUInt16LE(1, 22);
  data.writeUInt32LE(RATE, 24); data.writeUInt32LE(RATE * 2, 28); data.writeUInt16LE(2, 32); data.writeUInt16LE(16, 34);
  data.write('data', 36); data.writeUInt32LE(out.length * 2, 40);
  for (let i = 0; i < out.length; i++) {
    const fade = Math.min(1, i / edge, (out.length - 1 - i) / end);   // no clicks at the ends
    data.writeInt16LE(Math.round((out[i] / max) * peak * fade * 32767), 44 + i * 2);
  }
  fs.mkdirSync(OUT, { recursive: true });
  fs.writeFileSync(path.join(OUT, name + '.wav'), data);
}

let s;

// Rifle: short and dry, because it plays ten times a second.
s = make(0.26);
hiss(s, { low: 1500, high: 9000, decay: 0.006, gain: 3.2 });
hiss(s, { low: 350, high: 2600, decay: 0.035, gain: 3.4 });
tone(s, { from: 950, to: 130, slide: 0.014, decay: 0.05, gain: 0.9, square: 0.35 });
hiss(s, { at: 0.012, low: 200, high: 1200, decay: 0.075, gain: 0.9 });
save('Gun_Rifle_Fire', s, { drive: 1.5, peak: 0.8 });

// Pistol: twice the damage, so deeper, louder and longer.
s = make(0.5);
hiss(s, { low: 1200, high: 9000, decay: 0.009, gain: 3.6 });
hiss(s, { low: 220, high: 1900, decay: 0.065, gain: 4.4 });
tone(s, { from: 720, to: 85, slide: 0.024, decay: 0.095, gain: 1.3, square: 0.35 });
hiss(s, { at: 0.02, low: 150, high: 900, decay: 0.15, gain: 1.3 });
save('Gun_Pistol_Fire', s, { drive: 1.8, peak: 0.95 });

// Magazine out: a catch clicks, then something slides away.
s = make(0.3);
hiss(s, { low: 1800, high: 7000, decay: 0.006, gain: 2 });
ring(s, { base: 1250, decay: 0.02, gain: 0.35 });
hiss(s, { at: 0.03, low: 900, high: 3200, decay: 0.06, gain: 0.9, attack: 0.04 });
save('Gun_Magazine_Out', s, { peak: 0.6 });

// Magazine in: a heavier double clack.
s = make(0.3);
hiss(s, { low: 700, high: 4200, decay: 0.012, gain: 2 });
hiss(s, { at: 0.085, low: 500, high: 6000, decay: 0.016, gain: 3.4 });
ring(s, { at: 0.085, base: 880, decay: 0.035, gain: 0.45 });
save('Gun_Magazine_In', s, { peak: 0.7 });

// Empty: one small dry click.
s = make(0.09);
hiss(s, { low: 1600, high: 6000, decay: 0.004, gain: 2 });
ring(s, { base: 2100, decay: 0.009, gain: 0.3 });
save('Gun_Empty', s, { peak: 0.5 });

// Hit on the target: a bright metal "tink", far above the gunshot so it is heard through it.
s = make(0.24);
hiss(s, { low: 3500, high: 11000, decay: 0.004, gain: 1.2 });
ring(s, { base: 1480, decay: 0.07, gain: 0.8 });
save('Target_Hit', s, { peak: 0.9 });

// Target breaks: a thump, then glass raining down.
s = make(1.1);
hiss(s, { low: 250, high: 3500, decay: 0.05, gain: 3.4 });
tone(s, { from: 620, to: 70, slide: 0.05, decay: 0.14, gain: 1.1, square: 0.3 });
hiss(s, { at: 0.01, low: 3500, high: 11000, decay: 0.14, gain: 0.9 });
for (let i = 0; i < 26; i++) {
  const at = 0.01 + 0.6 * Math.pow(random(), 1.7);
  ring(s, { at, base: 1500 + random() * 3000, decay: 0.05 + random() * 0.07, gain: 0.3 * (1 - at), parts: [1, 1.63, 2.41] });
}
save('Target_Break', s, { drive: 1.3, peak: 0.95 });

// The target's own slow shot: a hollow "pyoo", nothing like your guns.
s = make(0.42);
tone(s, { from: 1150, to: 240, slide: 0.075, decay: 0.12, gain: 0.8, square: 0.25 });
tone(s, { from: 1165, to: 246, slide: 0.075, decay: 0.12, gain: 0.6 });
hiss(s, { low: 600, high: 2500, decay: 0.03, gain: 0.7 });
save('Target_Fire', s, { peak: 0.75 });

console.log('Sounds written to ' + OUT);
