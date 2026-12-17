// Rebuild the original soundtrack and cues with Node. No sample libraries.
const fs = require('node:fs');
const assert = require('node:assert/strict');
const dir = 'Assets/Resources/Audio';
fs.mkdirSync(dir, { recursive: true });
const rate = 24000;
const tau = Math.PI * 2;
let seed = 92711;
function noise() {
    seed = (Math.imul(1664525, seed) + 1013904223) >>> 0;
    return seed / 2147483648 - 1;
}

function render(name, seconds, compose, stereo = false) {
    const length = Math.round(seconds * rate);
    const channels = stereo ? 2 : 1;
    const mix = new Float64Array(length * channels);
    // Fold tails into the beginning so sustained notes survive loop boundaries.
    function layer(start, duration, pan, sample) {
        const offset = Math.round(start * rate);
        const count = Math.round(duration * rate);
        if (!stereo) assert(offset + count <= length, name);
        for (let i = 0; i < count; i++) {
            const k = ((offset + i) % length) * channels;
            const x = sample(i / rate, i / count) * Math.min(1, i / 30, (count - i - 1) / 120);
            mix[k] += x * Math.sqrt(1 - pan);
            if (stereo) mix[k + 1] += x * Math.sqrt(1 + pan);
        }
    }
    function bell(at, hz, duration, gain, pan = 0, bend = 0) {
        layer(at, duration, pan, (t, u) => {
            const p = tau * hz * (t + bend * (1 - Math.exp(-28 * t)) / 28);
            return gain * (1 - Math.exp(-500*t)) * Math.exp(-5*u) *
                (Math.sin(p) + 0.28 * Math.sin(2.003*p) * Math.exp(-7*u) +
                 0.11 * Math.sin(3.98*p) * Math.exp(-15*u));
        });
    }
    function surf(at, duration, gain, pan) {
        let low = 0, high = 0;
        layer(at, duration, pan, (t, u) => {
            low += 0.13 * (noise() - low);
            high += 0.022 * (low - high);
            return (low - high) * gain * Math.sin(Math.PI*u) ** 2;
        });
    }
    compose(bell, layer, surf);
    let peak = 0, total = 0;
    for (const x of mix) { peak = Math.max(peak, Math.abs(x)); total += x*x; }
    assert(peak > 0.01 && peak < 1, name + ' peak ' + peak);
    const buf = Buffer.alloc(44 + mix.length * 2);
    buf.write('RIFF'); buf.writeUInt32LE(buf.length - 8, 4); buf.write('WAVEfmt ', 8);
    buf.writeUInt32LE(16, 16); buf.writeUInt16LE(1, 20); buf.writeUInt16LE(channels, 22);
    buf.writeUInt32LE(rate, 24); buf.writeUInt32LE(rate * channels * 2, 28);
    buf.writeUInt16LE(channels * 2, 32); buf.writeUInt16LE(16, 34);
    buf.write('data', 36); buf.writeUInt32LE(buf.length - 44, 40);
    mix.forEach((x, i) => buf.writeInt16LE(Math.round(x * 32767), 44 + i*2));
    const file = dir + '/' + name + '.wav';
    if (process.argv.includes('--check')) assert(fs.readFileSync(file).equals(buf), name);
    else fs.writeFileSync(file, buf);
    console.log(name, seconds, 'peak', peak.toFixed(3), 'rms', Math.sqrt(total/mix.length).toFixed(3));
}

render('Flip', 0.1, (b, l, s) => { b(0, 440, 0.075, 0.23, 0, 1.1); s(0, 0.055, 0.22, 0); });
render('Tap', 0.11, b => b(0, 620, 0.105, 0.22, 0, -0.45));
render('Match', 0.44, b => b(0, 880, 0.43, 0.29));
render('Miss', 0.23, b => b(0, 247, 0.22, 0.23, 0, 0.37));
render('Tick', 0.12, b => b(0, 330, 0.11, 0.15, 0, 0.75));
render('Hint', 0.48, b => { b(0, 587, 0.32, 0.19); b(0.09, 880, 0.38, 0.18); });
render('Rush', 0.9, (b, l, s) => {
    s(0, 0.74, 0.28, 0);
    [440, 659, 880, 1175].forEach((f,i) => b(0.08*i, f, 0.65, 0.19, 0, -0.09));
});
render('Win', 1.72, b => {
    [294, 440, 587, 740, 880, 1175].forEach((f,i) => b([0,.14,.28,.49,.49,.65][i], f, 1, 0.18));
});
render('Loss', 1.18, b => { b(0, 370, 0.68, 0.22); b(0.23, 294, 0.94, 0.21); });
render('Unlock', 0.89, b => [494, 740, 988].forEach((f,i) => b(i*0.12, f, 0.64, 0.17)));
render('Stamp', 1.1, b => [392, 494, 587, 784].forEach((f,i) => b(i*0.11, f, 0.74, 0.17)));
[392,494,587].forEach((f,i) => render('Lantern'+(i+1), 0.34, b => b(0, f, 0.33, 0.3)));

const hz = n => 440 * 2 ** ((n-69)/12);
const harmony = [
    [50,57,61,66], [47,54,62,69], [43,50,59,66], [45,52,59,62],
    [54,57,61,69], [43,50,57,62], [47,54,62,66], [45,52,61,64]
];
const melody = [[74,69,66],[71,73,74],[69,67,62],[64,69,0],
                [73,76,69],[71,69,67],[66,62,64],[69,73,0]];
for (const [name,beat] of [['Harbor',0.9],['Chart',0.75],['Current',0.625]]) {
    const bars = name === 'Chart' ? 2 : name === 'Current' ? 4 : 0;
    render(name, 32*beat, (bell,layer,surf) => {
        for (let i = 0; i < 8; i++) {
            const index = (i+bars)%8, chord = harmony[index], start = 4*i*beat;
            const game = name === 'Current';
            surf(start, 6*beat, game ? 0.012 : 0.037, i%2 ? 0.65 : -0.65);
            chord.forEach((n,j) => layer(start, 6*beat, (j-1.5)*0.37, (t,u) => {
                const p = tau * hz(n-12) * t;
                return (j ? 0.044 : 0.085) * Math.sin(Math.PI*u)**2 *
                    (Math.sin(p) + 0.32*Math.sin(2.002*p) + 0.19*Math.sin(3*p));
            }));
            const pattern = game ? [0,2,1,3,0,1,2,1] : [0,1,3,2];
            pattern.forEach((j,k) => {
                const at = start + beat * k * 4 / pattern.length;
                bell(at,hz(chord[j]),game ? 0.62 : 1.9,k%2 ? 0.05 : 0.09,k%2 ? 0.42 : -0.4);
                if (game && k%4===0) bell(at,98,0.28,0.12,0,0.82);
            });
            if (!game) melody[index].forEach((n,k) => {
                if (!n) return;
                const at = start + beat * [0.5,2,2.75][k];
                const pitch = hz(n - (name === 'Chart' ? 12 : 0));
                bell(at,pitch,2.25,0.115,0.16);
                bell(at+beat*0.75,pitch,1.5,0.024,-0.62);
            });
        }
    }, true);
}
