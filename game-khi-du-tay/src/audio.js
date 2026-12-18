// Âm thanh và nhạc tự tổng hợp bằng WebAudio (không cần tệp ngoài, chơi offline được)
// Nhạc game soạn bằng code, chạy theo nhịp: menu có giai điệu hộp nhạc; trong ván là tiếng ù đèn tuýp và pad mờ,
// Mặt Cười càng gần thì thêm bè trầm, nhịp dồn, trống rượt và nhạc nhanh dần.
import { clamp, lerp } from './util.js';

let AC = null, MG = null, SG = null, MUS = null, ECHO = null, noiseBuf = null, vol = 0.8, music = 0.5;
let drone = null, droneG = null, humG = null, heart = 0, nextBeat = 0;
// tệp âm thanh thật (thư mục snd): tiếng gầm, tiếng hét của quái, chém, xé, tim đập, nhạc nền, bước chân trên thảm, cửa sắt
const SND = {}, SND_LIST = ['roar', 'scream', 'hit', 'draw', 'split', 'heart', 'music', 'steps', 'door', 'bell0', 'bell1'];
let trackSrc = null, trackG = null, heartSrc = null, heartG = null, loading = false;
// mỗi tiếng bước chân trong steps.mp3 dài 0.5 giây: 6 tiếng đi nhẹ rồi 3 tiếng chạy mạnh
const STEP_SOFT = 6, STEP_ALL = 9;
let seqT = 0, step = 0, lvlS = 0, menuS = 1, lastMenu = true, nextAmb = 0, nextGrowl = 0;
const mtof = m => 440 * Math.pow(2, (m - 69) / 12);
// Rê thứ: Dm  Bb  F  C | Dm  Gm  Bb  A
const PROG = [[50, 53, 57], [46, 50, 53], [53, 57, 60], [48, 52, 55], [50, 53, 57], [43, 46, 50], [46, 50, 53], [45, 49, 52]];
// giai điệu hộp nhạc của menu, mỗi ô một nốt móc đơn (0 = nghỉ)
const MEL = [
  74, 0, 77, 76, 74, 0, 69, 0, 70, 0, 74, 72, 70, 69, 0, 0,
  72, 0, 77, 0, 76, 74, 72, 0, 72, 0, 76, 0, 79, 0, 0, 0,
  74, 0, 77, 76, 74, 0, 81, 0, 79, 77, 79, 0, 74, 0, 0, 0,
  70, 0, 74, 0, 77, 0, 76, 74, 73, 0, 76, 0, 69, 0, 0, 0,
];
export const Audio = {
  listener: { x: 0, y: 0, z: 0 },
  get vol() { return vol; }, get music() { return music; },
  init() {
    if (AC) { if (AC.state === 'suspended') AC.resume(); return; }
    try { AC = new (window.AudioContext || window.webkitAudioContext)(); } catch (e) { AC = null; return; }
    MG = AC.createGain(); MG.gain.value = vol; MG.connect(AC.destination);
    SG = AC.createGain(); SG.gain.value = 0.8; SG.connect(MG);
    MUS = AC.createGain(); MUS.gain.value = music * 0.5; MUS.connect(MG);
    // tiếng vọng cho nhạc (hành lang rỗng)
    ECHO = AC.createDelay(1); ECHO.delayTime.value = 0.36; const fb = AC.createGain(); fb.gain.value = 0.32; const el = AC.createBiquadFilter(); el.type = 'lowpass'; el.frequency.value = 1800;
    ECHO.connect(el); el.connect(fb); fb.connect(ECHO); el.connect(MUS);
    noiseBuf = AC.createBuffer(1, AC.sampleRate * 2, AC.sampleRate); const d = noiseBuf.getChannelData(0); for (let i = 0; i < d.length; i++) d[i] = Math.random() * 2 - 1;
    // tiếng gió lùa nhẹ
    const s = AC.createBufferSource(); s.buffer = noiseBuf; s.loop = true; const f = AC.createBiquadFilter(); f.type = 'lowpass'; f.frequency.value = 380; const g = AC.createGain(); g.gain.value = 0.035; s.connect(f); f.connect(g); g.connect(MUS); s.start();
    // tiếng ù của đèn tuýp (120 Hz và hoạ âm)
    humG = AC.createGain(); humG.gain.value = 0; humG.connect(MUS);
    for (const [fr, a] of [[120, 1], [240, 0.5], [360, 0.22], [600, 0.08]]) { const o = AC.createOscillator(); o.type = 'sine'; o.frequency.value = fr + Math.random() * 0.3; const gg = AC.createGain(); gg.gain.value = a * 0.05; o.connect(gg); gg.connect(humG); o.start(); }
    // nền căng thẳng: hai dao động trầm lệch nhau
    droneG = AC.createGain(); droneG.gain.value = 0.0; droneG.connect(MUS);
    drone = [55, 55.7, 82.4].map(fr => { const o = AC.createOscillator(); o.type = 'sawtooth'; o.frequency.value = fr; const lp = AC.createBiquadFilter(); lp.type = 'lowpass'; lp.frequency.value = 240; o.connect(lp); lp.connect(droneG); o.start(); return o; });
    nextBeat = AC.currentTime + 0.5; seqT = AC.currentTime + 0.1; step = 0;
    loadSamples();
  },
  has(n) { return !!SND[n]; },
  setVol(v) { vol = v; if (MG) MG.gain.value = v; },
  setMusic(v) { music = v; if (MUS) MUS.gain.value = v * 0.5; },
  // mức nguy hiểm 0..1: quái càng gần càng to tiếng tim đập và nhạc rượt
  tension(level, inMenu) {
    if (!AC) return;
    const t = AC.currentTime;
    if (inMenu !== lastMenu) { lastMenu = inMenu; step = 0; seqT = Math.max(seqT, t + 0.05); }
    lvlS += ((inMenu ? 0 : level) - lvlS) * 0.04; menuS = inMenu ? 1 : 0;
    droneG.gain.setTargetAtTime(inMenu ? 0.006 : 0.012 + level * 0.04, t, 0.4);
    humG.gain.setTargetAtTime(inMenu ? 0 : 0.5, t, 0.8);
    heart = inMenu ? 0 : level;
    if (heartG) { heartG.gain.setTargetAtTime(heart > 0.3 ? 0.25 + (heart - 0.3) / 0.7 * 0.85 : 0, t, 0.3); heartSrc.playbackRate.setTargetAtTime(0.9 + heart * 0.45, t, 0.5); }
    else if (heart > 0.35 && t > nextBeat) {
      const per = 0.95 - heart * 0.5; nextBeat = t + per;
      tone(58, t, 0.12, 'sine', 0.35 * heart, MUS, 40); tone(52, t + 0.16, 0.12, 'sine', 0.25 * heart, MUS, 38);
    }
    if (music > 0.001 && !trackSrc) schedule();
    // tiếng động rùng rợn văng vẳng trong hành lang (không theo nhạc, tắt nhạc vẫn nghe)
    if (!inMenu) {
      if (!nextAmb) nextAmb = t + 4 + Math.random() * 5;
      if (t > nextAmb) { nextAmb = t + 7 + Math.random() * 11; ambient(t, 0.5 + Math.random() * 0.5); }
      if (level > 0.55 && t > nextGrowl) {
        nextGrowl = t + 3.5 + Math.random() * 4;
        // quái ở gần: một đoạn ngắn tiếng gầm thật vọng lại
        if (SND.roar && Math.random() < 0.6) play('roar', 0.18 + level * 0.25, { at: Math.random() * 3, dur: 1.6 + Math.random(), rate: 0.9 + Math.random() * 0.15 });
        else growl(t, 0.12 + level * 0.12);
      }
    } else nextAmb = 0;
  },
  sfx(n, x, y, z) {
    if (!AC) return; let v = 1;
    if (x != null) { const d = Math.hypot(x - this.listener.x, (y - this.listener.y) * 0.5, z - this.listener.z); v = clamp(1.15 - d / 30, 0, 1); if (v < 0.03) return; }
    const t = AC.currentTime;
    if (sample(n, v)) return;
    switch (n) {
      case 'push': nz(t, 0.06, 0.12 * v, 300, 1, 'lowpass'); tone(90, t, 0.07, 'sine', 0.12 * v, null, 60); break;
      case 'climb': nz(t, 0.05, 0.07 * v, 1800, 2, 'bandpass'); break;
      case 'bell': for (let i = 0; i < 3; i++) for (const [f, a] of [[880, 0.12], [2211, 0.05], [1320, 0.04]]) tone(f, t + i * 1.4, 1.6, 'sine', a, null, f * 0.995); break;
      case 'leap': nz(t, 0.2, 0.12 * v, 1400, 1.2, 'bandpass', 2400); tone(320, t, 0.15, 'triangle', 0.06 * v, null, 620); break;
      case 'grab': tone(140, t, 0.35, 'sawtooth', 0.18 * v, null, 70); nz(t, 0.1, 0.25 * v, 900, 1); tone(600, t + 0.02, 0.2, 'square', 0.05 * v, null, 300); break;
      case 'hit': tone(160, t, 0.12, 'sine', 0.35 * v, null, 60); nz(t, 0.06, 0.25 * v, 1200, 1); break;
      case 'free': [392, 523, 659].forEach((f, i) => tone(f, t + i * 0.05, 0.14, 'triangle', 0.13 * v)); nz(t, 0.15, 0.15 * v, 2000, 1, 'highpass'); break;
      case 'roar': // Quái Khỉ gầm rú: chuỗi "ha" cao rồi trượt xuống, kèm tiếng gầm trầm
        for (let i = 0; i < 7; i++) { const t0 = t + i * 0.12; tone(420 - i * 28, t0, 0.1, 'sawtooth', 0.09 * v, null, 330 - i * 26); nz(t0, 0.08, 0.1 * v, 1300 - i * 60, 3, 'bandpass'); }
        for (const f of [70, 74]) tone(f, t, 1.1, 'sawtooth', 0.1 * v, null, f * 0.7); break;
      case 'lunge': nz(t, 0.3, 0.22 * v, 700, 1, 'bandpass', 2000); tone(110, t, 0.3, 'sawtooth', 0.08 * v, null, 180); break;
      case 'swipe': nz(t, 0.16, 0.14 * v, 2200, 1.5, 'bandpass', 900); break;
      case 'shoot': tone(900, t, 0.12, 'triangle', 0.12 * v, null, 260); nz(t, 0.05, 0.1 * v, 3000, 1, 'highpass'); break;
      case 'stun': tone(800, t, 0.5, 'sine', 0.13 * v, null, 300); tone(1200, t + 0.05, 0.45, 'sine', 0.08 * v, null, 500); break;
      case 'pick': [660, 880, 1320].forEach((f, i) => tone(f, t + i * 0.06, 0.16, 'triangle', 0.12)); break;
      case 'bank': [784, 988, 1175, 1568].forEach((f, i) => tone(f, t + i * 0.06, 0.22, 'triangle', 0.12 * Math.max(v, 0.6))); nz(t, 0.08, 0.08, 5000, 1, 'highpass'); break;
      case 'hitcub': tone(70, t, 0.25, 'sine', 0.45 * v, null, 35); splat(t, 0.35 * v); break;
      case 'split': tear(t, 0.35, 0.35 * v); crack(t + 0.1, 0.3 * v); break;
      case 'coin': tone(1320, t, 0.08, 'square', 0.06); tone(1760, t + 0.07, 0.16, 'square', 0.06); break;
      case 'work': nz(t, 0.05, 0.05 * v, 4000, 3, 'bandpass'); break;
      case 'task': [523, 659, 784, 1047].forEach((f, i) => tone(f, t + i * 0.1, 0.4, 'triangle', 0.14)); break;
      case 'gate': for (let i = 0; i < 4; i++) tone(620, t + i * 0.5, 0.45, 'sawtooth', 0.07, null, 880); break;
      case 'escape': [523, 659, 784, 1047, 1319].forEach((f, i) => tone(f, t + i * 0.09, 0.5, 'triangle', 0.14 * Math.max(v, 0.5))); break;
      case 'out': tone(330, t, 0.4, 'sawtooth', 0.08 * v, null, 160); tone(220, t + 0.3, 0.6, 'sawtooth', 0.08 * v, null, 110); break;
      case 'infect': tone(200, t, 0.6, 'sawtooth', 0.1 * v, null, 400); tone(207, t, 0.6, 'sawtooth', 0.1 * v, null, 90); break;
      case 'break': nz(t, 0.12, 0.25 * v, 1500, 1); tone(240, t, 0.1, 'square', 0.08 * v, null, 120); break;
      case 'click': tone(700, t, 0.04, 'square', 0.05); break;
      case 'emote': [520, 700, 600, 820].forEach((f, i) => tone(f, t + i * 0.07, 0.1, 'triangle', 0.09 * v, null, f * 1.15)); break;
      case 'vote': tone(880, t, 0.06, 'triangle', 0.08); tone(1175, t + 0.05, 0.1, 'triangle', 0.07); break;
      case 'start': [262, 330, 392, 523].forEach((f, i) => tone(f, t + i * 0.12, 0.35, 'triangle', 0.13)); break;
      case 'win': [523, 659, 784, 1047, 784, 1047].forEach((f, i) => tone(f, t + i * 0.13, 0.45, 'triangle', 0.15)); break;
      case 'lose': [392, 349, 311, 262].forEach((f, i) => tone(f, t + i * 0.2, 0.5, 'sawtooth', 0.07)); break;
      // tiếng của Mặt Cười
      case 'step': tone(65, t, 0.14, 'sine', 0.22 * v, null, 40); nz(t, 0.07, 0.1 * v, 260, 1, 'lowpass'); break;
      case 'thud': tone(55, t, 0.35, 'sine', 0.4 * v, null, 30); nz(t, 0.25, 0.3 * v, 220, 0.8, 'lowpass'); break;
      case 'scrape': nz(t, 0.35, 0.16 * v, 3000, 4, 'bandpass', 1400); tone(1900, t, 0.25, 'sawtooth', 0.025 * v, null, 1100); break;
      case 'claw': nz(t, 0.08, 0.12 * v, 2600, 5, 'bandpass', 1800); tone(70, t, 0.08, 'sine', 0.1 * v, null, 50); break;
      // ---- tiếng kinh dị
      case 'rip': // xé xác: tiếng thịt rách kéo dài, xương gãy răng rắc, máu phụt, khỉ con thét
        scream(t, 0.22 * Math.max(v, 0.35), 820, 0.55);
        tear(t + 0.12, 0.95, 0.5 * Math.max(v, 0.3));
        for (let i = 0; i < 6; i++) crack(t + 0.25 + i * 0.07 + Math.random() * 0.04, 0.35 * Math.max(v, 0.3));
        splat(t + 0.5, 0.55 * Math.max(v, 0.3)); splat(t + 0.75, 0.35 * Math.max(v, 0.3));
        tone(48, t + 0.45, 0.6, 'sine', 0.5 * v, null, 30); break;
      case 'bite': tear(t, 0.35, 0.35 * v); crack(t + 0.1, 0.3 * v); scream(t, 0.15 * v, 900, 0.35); break;
      case 'splat': splat(t, 0.4 * v); break;
      // vòng 10: bóp nát trong nắm tay: xương vỡ vụn liên tiếp, thịt bẹp, tiếng thét tắt nghẹn
      case 'crush': { const w = Math.max(v, 0.3); scream(t, 0.2 * w, 900, 0.3); for (let i = 0; i < 9; i++) crack(t + 0.05 + i * 0.035 + Math.random() * 0.02, 0.32 * w); splat(t + 0.15, 0.6 * w); splat(t + 0.32, 0.4 * w); tone(55, t + 0.1, 0.4, 'sine', 0.4 * v, null, 30); break; }
      // vòng 10: nhổ tay: da thịt rách, khớp vai bật ra, khỉ con thét
      case 'armrip': { const w = Math.max(v, 0.3); scream(t, 0.22 * w, 880, 0.6); tear(t + 0.05, 0.45, 0.5 * w); crack(t + 0.3, 0.45 * w); crack(t + 0.36, 0.3 * w); splat(t + 0.4, 0.4 * w); break; }
      // vòng 10: ném: tiếng gió vụt
      case 'whoosh': nz(t, 0.35, 0.18 * v, 500, 1.2, 'bandpass', 1800); break;
      // vòng 10: đập vào tường: bịch nặng + vỡ
      case 'wallsplat': { const w = Math.max(v, 0.3); tone(60, t, 0.3, 'sine', 0.55 * v, null, 30); splat(t, 0.7 * w); crack(t + 0.02, 0.4 * w); crack(t + 0.06, 0.3 * w); splat(t + 0.12, 0.4 * w); break; }
      case 'thump': tone(70, t, 0.25, 'sine', 0.45 * v, null, 35); splat(t, 0.35 * v); break;
      case 'drip': tone(1500 + Math.random() * 500, t, 0.06, 'sine', 0.05 * v, null, 500); break;
      case 'crack': crack(t, 0.3 * v); break;
      case 'scream': scream(t, 0.2 * v, 760 + Math.random() * 160, 0.8); break;
      case 'growl': growl(t, 0.3 * v); break;
      case 'saw': // cưa đĩa rít lên
        { const o = AC.createOscillator(), o2 = AC.createOscillator(), g = AC.createGain(), bp = AC.createBiquadFilter();
          o.type = 'sawtooth'; o2.type = 'square'; o.frequency.setValueAtTime(520, t); o.frequency.linearRampToValueAtTime(980, t + 0.25); o.frequency.linearRampToValueAtTime(860, t + 0.7);
          o2.frequency.value = 37; const am = AC.createGain(); am.gain.value = 0.4; o2.connect(am); am.connect(g.gain);
          bp.type = 'bandpass'; bp.frequency.value = 2200; bp.Q.value = 1.2;
          g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(0.09 * v, t + 0.05); g.gain.exponentialRampToValueAtTime(0.0001, t + 0.75);
          o.connect(bp); bp.connect(g); g.connect(SG); o.start(t); o2.start(t); o.stop(t + 0.8); o2.stop(t + 0.8); }
        nz(t, 0.6, 0.06 * v, 5000, 2, 'bandpass'); break;
    }
  },
};
// ---------------- tệp âm thanh
async function loadSamples() {
  if (loading || typeof fetch !== 'function') return; loading = true;
  await Promise.all(SND_LIST.map(async n => {
    try {
      const r = await fetch('snd/' + n + '.mp3'); if (!r.ok) return;
      const ab = await r.arrayBuffer();
      SND[n] = await new Promise((ok, no) => { const p = AC.decodeAudioData(ab, ok, no); if (p && p.then) p.then(ok, no); });
    } catch (e) { /* thiếu tệp thì dùng tiếng tự tổng hợp */ }
  }));
  // nhạc nền chạy vòng, thay cho nhạc soạn bằng code
  if (SND.music) {
    trackG = AC.createGain(); trackG.gain.value = 1.5; trackG.connect(MUS);
    trackSrc = AC.createBufferSource(); trackSrc.buffer = SND.music; trackSrc.loop = true; trackSrc.connect(trackG); trackSrc.start();
  }
  // tiếng tim đập khi quái ở gần: chạy vòng, to nhỏ theo mức nguy hiểm
  if (SND.heart) {
    heartG = AC.createGain(); heartG.gain.value = 0; heartG.connect(SG);
    heartSrc = AC.createBufferSource(); heartSrc.buffer = SND.heart; heartSrc.loop = true; heartSrc.connect(heartG); heartSrc.start();
  }
}
// phát một tệp: at = giây bắt đầu, dur = độ dài (tự nhỏ dần ở cuối), rate = tốc độ phát
function play(n, v, o = {}) {
  const b = SND[n]; if (!b || !AC) return false;
  const t = AC.currentTime + (o.delay || 0), s = AC.createBufferSource(), g = AC.createGain();
  s.buffer = b; s.playbackRate.value = o.rate || 1;
  const at = o.at || 0, dur = Math.min(o.dur || b.duration - at, b.duration - at) / (o.rate || 1);
  g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(v, t + 0.012);
  const fo = Math.min(0.4, dur * 0.3); g.gain.setValueAtTime(v, t + Math.max(0.013, dur - fo)); g.gain.linearRampToValueAtTime(0.0001, t + dur);
  s.connect(g); g.connect(o.dest || SG); s.start(t, at); s.stop(t + dur + 0.02);
  return true;
}
const rnd = (a, b) => a + Math.random() * (b - a);
// các tiếng có tệp thật; trả về false để dùng tiếng tự tổng hợp
function sample(n, v) {
  switch (n) {
    case 'roar': return play('roar', 1.0 * Math.max(v, 0.25));
    case 'rip': // xé đôi: tiếng tách xác, tiếng đập, quái hét lên
      if (!SND.split) return false;
      play('split', 1.0 * Math.max(v, 0.4)); play('hit', 0.7 * Math.max(v, 0.3), { delay: 0.05, dur: 1.2 });
      play('scream', 0.75 * Math.max(v, 0.3), { delay: 0.35, dur: 3.2 });
      splat(AC.currentTime + 0.5, 0.35 * Math.max(v, 0.3)); return true;
    case 'hitcub': return play('hit', 1.0 * Math.max(v, 0.35), { dur: 1.6 });
    case 'split': if (!SND.split) return false; play('split', Math.max(v, 0.4)); play('scream', 0.6 * Math.max(v, 0.3), { delay: 0.3, dur: 2.6 }); return true;
    case 'slash': return play('draw', 0.9 * v, { rate: rnd(1.0, 1.15) }) || (nz(AC.currentTime, 0.2, 0.18 * v, 2800, 1.5, 'bandpass', 900), true);
    case 'gate': return play('door', 1.0);
    case 'bell': { // chuông lộ vị trí: chọn ngẫu nhiên 1 trong 2 tiếng chuông, kêu tối đa 5 giây
      const ok = ['bell0', 'bell1'].filter(k => SND[k]); if (!ok.length) return false;
      return play(ok[(Math.random() * ok.length) | 0], 0.95, { dur: 5 });
    }
    case 'push': return play('steps', 0.42 * v, { at: ((Math.random() * STEP_SOFT) | 0) * 0.5, dur: 0.32, rate: rnd(0.95, 1.12) });
    case 'step': return play('steps', 0.75 * v, { at: (STEP_SOFT + ((Math.random() * (STEP_ALL - STEP_SOFT)) | 0)) * 0.5, dur: 0.34, rate: rnd(0.68, 0.8) });
    case 'scream': return play('scream', 0.6 * v, { at: rnd(0, 4), dur: 2.4 });
  }
  return false;
}
// ---------------- bộ xếp nhịp nhạc: đặt trước các nốt khoảng 0.25 giây
function schedule() {
  const now = AC.currentTime;
  if (seqT < now) seqT = now + 0.03;
  while (seqT < now + 0.25) {
    const bpm = menuS ? 84 : lerp(90, 132, clamp((lvlS - 0.45) / 0.4, 0, 1));
    const st = 60 / bpm / 4;
    playStep(step, seqT, st);
    seqT += st; step = (step + 1) % 128;
  }
}
function playStep(s, t, st) {
  const bar = s >> 4, pos = s & 15, ch = PROG[bar], root = ch[0];
  if (menuS) {
    if (pos === 0) for (const n of ch) pad(mtof(n), t, st * 16, 0.045);
    if (pos === 0 || pos === 8) tone(mtof(root - 12), t, st * 7, 'sine', 0.09, MUS);
    if (!(pos & 1)) { const m = MEL[((bar & 3) << 4) + pos]; if (m) pluck(mtof(m - (bar >= 4 ? 12 : 0)), t, 0.6, 0.06); }
    if (pos % 4 === 2) pluck(mtof(ch[(pos >> 2) % 3] + 12), t, 0.35, 0.018);
    return;
  }
  const L = lvlS;
  // nền: pad mờ, càng sợ càng tối
  if (pos === 0) for (const n of ch) pad(mtof(n - (L > 0.6 ? 12 : 0)), t, st * 16, 0.028 + L * 0.01);
  // tiếng hộp nhạc lạc lõng khi yên ắng
  if (L < 0.5 && (pos === 0 || pos === 6 || pos === 11) && Math.random() < 0.45) pluck(mtof(ch[(Math.random() * 3) | 0] + 24), t, 0.9, 0.022 * (1 - L));
  // bè trầm dồn nhịp
  if (L > 0.22 && pos % 4 === 0) tone(mtof(root - 12), t, st * 3, 'triangle', 0.08 * Math.min(1, (L - 0.22) / 0.4), MUS);
  // ostinato căng thẳng
  if (L > 0.42) { const pat = [0, 0, 12, 0, 7, 0, 12, 10, 0, 0, 12, 0, 7, 3, 12, 7]; buzz(mtof(root + pat[pos]), t, st * 0.9, 0.032 * Math.min(1, (L - 0.42) / 0.35)); }
  // trống rượt đuổi
  if (L > 0.6) {
    const a = Math.min(1, (L - 0.6) / 0.3);
    if (pos % 4 === 0) kick(t, 0.35 * a);
    if (pos === 4 || pos === 12) snare(t, 0.16 * a);
    if (L > 0.75 && pos % 2 === 0) hat(t, 0.05 * a);
  }
}
function pad(f, t, d, a) {
  const lp = AC.createBiquadFilter(); lp.type = 'lowpass'; lp.frequency.value = 900; lp.Q.value = 0.5;
  const g = AC.createGain(); g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(a, t + d * 0.35); g.gain.linearRampToValueAtTime(a * 0.7, t + d * 0.8); g.gain.linearRampToValueAtTime(0.0001, t + d * 1.05);
  for (const det of [-6, 5]) { const o = AC.createOscillator(); o.type = 'sawtooth'; o.frequency.value = f; o.detune.value = det; o.connect(lp); o.start(t); o.stop(t + d * 1.1); }
  lp.connect(g); g.connect(MUS); g.connect(ECHO);
}
function pluck(f, t, d, a) {
  const o = AC.createOscillator(), o2 = AC.createOscillator(), g = AC.createGain();
  o.type = 'triangle'; o.frequency.value = f; o2.type = 'sine'; o2.frequency.value = f * 2.01;
  g.gain.setValueAtTime(0.0001, t); g.gain.exponentialRampToValueAtTime(a, t + 0.005); g.gain.exponentialRampToValueAtTime(0.0001, t + d);
  const g2 = AC.createGain(); g2.gain.value = 0.35; o2.connect(g2); g2.connect(g);
  o.connect(g); g.connect(MUS); g.connect(ECHO); o.start(t); o2.start(t); o.stop(t + d + 0.05); o2.stop(t + d + 0.05);
}
function buzz(f, t, d, a) {
  const o = AC.createOscillator(), lp = AC.createBiquadFilter(), g = AC.createGain();
  o.type = 'square'; o.frequency.value = f; lp.type = 'lowpass'; lp.frequency.setValueAtTime(1400, t); lp.frequency.exponentialRampToValueAtTime(300, t + d);
  g.gain.setValueAtTime(a, t); g.gain.exponentialRampToValueAtTime(0.0001, t + d);
  o.connect(lp); lp.connect(g); g.connect(MUS); o.start(t); o.stop(t + d + 0.02);
}
function kick(t, a) { tone(120, t, 0.22, 'sine', a, MUS, 40); }
function snare(t, a) { const s = AC.createBufferSource(); s.buffer = noiseBuf; const f = AC.createBiquadFilter(); f.type = 'highpass'; f.frequency.value = 1200; const g = AC.createGain(); g.gain.setValueAtTime(a, t); g.gain.exponentialRampToValueAtTime(0.0001, t + 0.14); s.connect(f); f.connect(g); g.connect(MUS); s.start(t, Math.random()); s.stop(t + 0.16); tone(190, t, 0.08, 'triangle', a * 0.5, MUS, 140); }
function hat(t, a) { const s = AC.createBufferSource(); s.buffer = noiseBuf; const f = AC.createBiquadFilter(); f.type = 'highpass'; f.frequency.value = 7000; const g = AC.createGain(); g.gain.setValueAtTime(a, t); g.gain.exponentialRampToValueAtTime(0.0001, t + 0.04); s.connect(f); f.connect(g); g.connect(MUS); s.start(t, Math.random()); s.stop(t + 0.05); }
function tone(f, t, d, type, a, dest, f2) {
  const o = AC.createOscillator(), g = AC.createGain(); o.type = type; o.frequency.setValueAtTime(f, t);
  if (f2) o.frequency.exponentialRampToValueAtTime(Math.max(20, f2), t + d);
  g.gain.setValueAtTime(0.0001, t); g.gain.exponentialRampToValueAtTime(Math.max(0.0002, a), t + 0.01); g.gain.exponentialRampToValueAtTime(0.0001, t + d);
  o.connect(g); g.connect(dest || SG); o.start(t); o.stop(t + d + 0.05);
}
function nz(t, d, a, f, q, type = 'bandpass', f2) {
  const s = AC.createBufferSource(); s.buffer = noiseBuf; const fl = AC.createBiquadFilter(); fl.type = type; fl.frequency.setValueAtTime(f, t); fl.Q.value = q;
  if (f2) fl.frequency.exponentialRampToValueAtTime(f2, t + d);
  const g = AC.createGain(); g.gain.setValueAtTime(a, t); g.gain.exponentialRampToValueAtTime(0.0001, t + d);
  s.connect(fl); fl.connect(g); g.connect(SG); s.start(t, Math.random() * 1.5); s.stop(t + d + 0.05);
}

// ---------------- tiếng kinh dị tự tổng hợp
// tiếng thịt bị xé: tiếng ồn lọc dải quét lên, nhịp rách lởm chởm
function tear(t, d, a) {
  const s = AC.createBufferSource(); s.buffer = noiseBuf; const f = AC.createBiquadFilter(); f.type = 'bandpass'; f.Q.value = 2.2;
  f.frequency.setValueAtTime(450, t); f.frequency.exponentialRampToValueAtTime(2600, t + d * 0.7); f.frequency.exponentialRampToValueAtTime(900, t + d);
  const g = AC.createGain(); g.gain.setValueAtTime(0.0001, t);
  let k = t; while (k < t + d) { const step = 0.02 + Math.random() * 0.045; g.gain.linearRampToValueAtTime(a * (0.35 + Math.random() * 0.65), k + step * 0.3); g.gain.linearRampToValueAtTime(a * 0.08, k + step); k += step; }
  g.gain.exponentialRampToValueAtTime(0.0001, t + d + 0.05);
  const lp = AC.createBiquadFilter(); lp.type = 'lowpass'; lp.frequency.value = 300; const g2 = AC.createGain(); g2.gain.value = 1.2;
  s.connect(f); f.connect(g); s.connect(lp); lp.connect(g2); g2.connect(g); g.connect(SG); s.start(t, Math.random()); s.stop(t + d + 0.1);
}
// xương gãy: tiếng tách ngắn, khô
function crack(t, a) {
  const s = AC.createBufferSource(); s.buffer = noiseBuf; const f = AC.createBiquadFilter(); f.type = 'highpass'; f.frequency.value = 1800 + Math.random() * 1500;
  const g = AC.createGain(); g.gain.setValueAtTime(a, t); g.gain.exponentialRampToValueAtTime(0.0001, t + 0.03 + Math.random() * 0.03);
  s.connect(f); f.connect(g); g.connect(SG); s.start(t, Math.random()); s.stop(t + 0.08);
  tone(180 + Math.random() * 120, t, 0.05, 'square', a * 0.3, null, 80);
}
// máu bắn tung toé: tiếng ướt trầm
function splat(t, a) {
  const s = AC.createBufferSource(); s.buffer = noiseBuf; const f = AC.createBiquadFilter(); f.type = 'lowpass'; f.frequency.setValueAtTime(1600, t); f.frequency.exponentialRampToValueAtTime(220, t + 0.25); f.Q.value = 4;
  const g = AC.createGain(); g.gain.setValueAtTime(a, t); g.gain.exponentialRampToValueAtTime(0.0001, t + 0.3);
  s.connect(f); f.connect(g); g.connect(SG); s.start(t, Math.random()); s.stop(t + 0.35);
  for (let i = 0; i < 5; i++) tone(900 + Math.random() * 900, t + 0.05 + Math.random() * 0.3, 0.05, 'sine', a * 0.12, null, 300);
}
// tiếng thét: dao động răng cưa rung, lọc qua hai khoang miệng "aaa"
function scream(t, a, f0, d, dest) {
  const o = AC.createOscillator(), lfo = AC.createOscillator(), lg = AC.createGain(), g = AC.createGain();
  o.type = 'sawtooth'; o.frequency.setValueAtTime(f0 * 0.8, t); o.frequency.linearRampToValueAtTime(f0 * 1.15, t + d * 0.25); o.frequency.linearRampToValueAtTime(f0 * 0.7, t + d);
  lfo.frequency.value = 7 + Math.random() * 3; lg.gain.value = f0 * 0.04; lfo.connect(lg); lg.connect(o.frequency);
  g.gain.setValueAtTime(0.0001, t); g.gain.exponentialRampToValueAtTime(a, t + 0.04); g.gain.setValueAtTime(a, t + d * 0.7); g.gain.exponentialRampToValueAtTime(0.0001, t + d);
  for (const [ff, q, k] of [[950, 6, 1], [1500, 8, 0.6], [2900, 10, 0.25]]) { const b = AC.createBiquadFilter(); b.type = 'bandpass'; b.frequency.value = ff; b.Q.value = q; const bg = AC.createGain(); bg.gain.value = k * 2.2; o.connect(b); b.connect(bg); bg.connect(g); }
  g.connect(dest || SG); if (ECHO && dest) g.connect(ECHO);
  o.start(t); lfo.start(t); o.stop(t + d + 0.05); lfo.stop(t + d + 0.05);
}
// quái gầm gừ trong cổ họng
function growl(t, a) {
  const d = 0.9 + Math.random() * 0.8, o = AC.createOscillator(), am = AC.createOscillator(), ag = AC.createGain(), g = AC.createGain(), lp = AC.createBiquadFilter();
  o.type = 'sawtooth'; o.frequency.setValueAtTime(62 + Math.random() * 14, t); o.frequency.linearRampToValueAtTime(50, t + d);
  am.frequency.value = 22 + Math.random() * 10; ag.gain.value = a * 0.6; am.connect(ag); ag.connect(g.gain);
  lp.type = 'lowpass'; lp.frequency.value = 520; lp.Q.value = 3;
  g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(a, t + 0.15); g.gain.linearRampToValueAtTime(0.0001, t + d);
  o.connect(lp); lp.connect(g); g.connect(SG); o.start(t); am.start(t); o.stop(t + d + 0.05); am.stop(t + d + 0.05);
  nz(t, d, a * 0.35, 420, 2, 'bandpass', 260);
}
// tiếng động văng vẳng: thét xa, thì thầm, sắt kẽo kẹt, gõ tường, tiếng khóc
function ambient(t, a) {
  const r = Math.random();
  const far = AC.createBiquadFilter(); far.type = 'lowpass'; far.frequency.value = 1300; const fg = AC.createGain(); fg.gain.value = a; far.connect(fg); fg.connect(MG); fg.connect(ECHO);
  if (r < 0.22) scream(t, 0.07, 600 + Math.random() * 300, 1.4, far);
  else if (r < 0.42) { // thì thầm: tiếng xì lọc qua khoang miệng, ngắt nhịp như nói
    for (let i = 0; i < 9; i++) { const t0 = t + i * (0.13 + Math.random() * 0.12); const s = AC.createBufferSource(); s.buffer = noiseBuf; const b = AC.createBiquadFilter(); b.type = 'bandpass'; b.frequency.value = 1800 + Math.random() * 1800; b.Q.value = 5; const g = AC.createGain(); g.gain.setValueAtTime(0.0001, t0); g.gain.linearRampToValueAtTime(0.06, t0 + 0.04); g.gain.exponentialRampToValueAtTime(0.0001, t0 + 0.15); s.connect(b); b.connect(g); g.connect(far); s.start(t0, Math.random()); s.stop(t0 + 0.2); }
  } else if (r < 0.62) { // sắt kẽo kẹt
    const o = AC.createOscillator(), fm = AC.createOscillator(), fg2 = AC.createGain(), g = AC.createGain(), b = AC.createBiquadFilter();
    o.type = 'sawtooth'; o.frequency.setValueAtTime(160 + Math.random() * 80, t); o.frequency.linearRampToValueAtTime(110 + Math.random() * 60, t + 2.2);
    fm.frequency.value = 13; fg2.gain.value = 25; fm.connect(fg2); fg2.connect(o.frequency); b.type = 'bandpass'; b.frequency.value = 900; b.Q.value = 9;
    g.gain.setValueAtTime(0.0001, t); g.gain.linearRampToValueAtTime(0.09, t + 0.5); g.gain.linearRampToValueAtTime(0.0001, t + 2.3);
    o.connect(b); b.connect(g); g.connect(far); o.start(t); fm.start(t); o.stop(t + 2.4); fm.stop(t + 2.4);
  } else if (r < 0.8) { // ai đó gõ tường ba lần
    for (let i = 0; i < 3; i++) { tone(90, t + i * 0.42, 0.18, 'sine', 0.35, far, 55); const s = AC.createBufferSource(); s.buffer = noiseBuf; const b = AC.createBiquadFilter(); b.type = 'lowpass'; b.frequency.value = 500; const g = AC.createGain(); g.gain.setValueAtTime(0.25, t + i * 0.42); g.gain.exponentialRampToValueAtTime(0.0001, t + i * 0.42 + 0.12); s.connect(b); b.connect(g); g.connect(far); s.start(t + i * 0.42, Math.random()); s.stop(t + i * 0.42 + 0.15); }
  } else { // tiếng khóc thút thít
    for (let i = 0; i < 4; i++) scream(t + i * 0.55, 0.035, 520 + Math.random() * 60, 0.35, far);
  }
  setTimeout(() => { try { far.disconnect(); fg.disconnect(); } catch (e) { } }, 4000);
}
