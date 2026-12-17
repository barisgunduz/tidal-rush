// Run with node Tools/round-balance.cjs from the project root.
// Synthetic discovery and recall trials. These are not player observations.
const fs = require('node:fs');
const assert = require('node:assert/strict');
const old = [60, 50, 45, 38, 32, 27, 23, 20, 17, 15, 15, 15, 15, 15, 15];
const budgets = {8:[28,35], 10:[45,55], 12:[45,55], 15:[60,75], 18:[60,75], 21:[80,95]};
const trials = 1000;
let seed = 612345;
function pick(list) {
    seed = (Math.imul(seed, 1664525) + 1013904223) >>> 0;
    return list[Math.floor(seed / 4294967296 * list.length)];
}

// Track recently seen positions. Prefer a known pair, otherwise explore a
// position outside memory. The model cannot see a hidden identity in advance.
function deal(pairs, tap, capacity) {
    const positions = Array.from({length:pairs * 2}, (_, i) => i);
    const memory = new Set();
    const log = [];
    let elapsed = 0, found = 0;
    function remember(i) {
        memory.delete(i);
        memory.add(i);
        if (memory.size > capacity) memory.delete(memory.values().next().value);
    }
    while (positions.length) {
        const seen = [...memory];
        const first = seen.find(i => memory.has(i ^ 1)) ??
            pick(positions.filter(i => !memory.has(i)));
        const second = memory.has(first ^ 1) ? first ^ 1 :
            pick(positions.filter(i => i !== first && !memory.has(i)));
        assert(first !== undefined && second !== undefined);
        if ((first ^ 1) === second) {
            found++;
            for (const i of [first, second]) {
                positions.splice(positions.indexOf(i), 1);
                memory.delete(i);
            }
        } else {
            remember(first);
            remember(second);
        }
        elapsed += tap;
        log.push({found, elapsed, moves:log.length + 1});
        elapsed += (first ^ 1) === second ? tap : Math.max(tap, 0.7) + 0.15;
    }
    return log;
}

function report(runs, limit, delay, pairs) {
    let wins = 0, moves = 0, found = 0, left = 0, waits = 0;
    for (const log of runs) {
        const last = log.findLast(r => r.elapsed + delay < limit);
        if (!last) continue;
        moves += last.moves;
        found += last.found;
        waits += last.moves - last.found;
        if (last.found === pairs) {
            wins++;
            left += limit - last.elapsed - delay;
        }
    }
    const avg = x => (x / runs.length).toFixed(1);
    return [avg(found), avg(moves), avg(waits), wins ? (left / wins).toFixed(1) : '-', avg(100 * wins)];
}

// Reuse each exact sequence of discoveries and input times for both clocks.
function rushTrial(log, limit, pairs) {
    let found = 0, streak = 0, bonus = 0;
    for (const move of log) {
        if (move.elapsed >= limit + bonus) break;
        streak = move.found > found ? streak + 1 : 0;
        found = move.found;
        if (found === pairs) break;
        if (streak === 3 && bonus < 4) {
            bonus += 2;
            streak = 0;
        }
    }
    return {won:found === pairs, bonus};
}

console.log('level profile pairs oldFound oldMoves oldMisses oldWinLeft oldWin% A B A% B% current currentWin% threeStar% rushWin% bonusSeconds');
for (let level = 1; level <= old.length; level++) {
    const path = 'Assets/ScriptableObjects/Level_' + String(level).padStart(2, '0') + '.asset';
    const asset = fs.readFileSync(path, 'utf8');
    const value = name => Number(asset.split(name + ': ')[1].split('\n')[0]);
    const pairs = value('columns') * value('rows') / 2;
    const current = value('timeLimitSeconds');
    const [a,b] = level <= 3 ? [50,60] : budgets[pairs];
    for (const [profile, tap, capacity, delay] of [['first',0.8,10,2],['replay',0.55,14,0.5],['slow',0.95,6,2]]) {
        const runs = Array.from({length:trials}, () => deal(pairs, tap, capacity));
        const rate = limit => report(runs, limit, 0, pairs).at(-1);
        const mastery = runs.filter(log => log.length <= Math.ceil(pairs * 1.9)
            && log.at(-1).elapsed <= Math.floor(current * 0.7)).length;
        const rush = runs.map(log => rushTrial(log, current, pairs));
        const rushRate = 100 * rush.filter(r => r.won).length / trials;
        assert(rushRate >= Number(rate(current)));
        console.log(level, profile, pairs, ...report(runs, old[level - 1], delay, pairs),
            a, b, rate(a), rate(b), current, rate(current), (100 * mastery / trials).toFixed(1),
            rushRate.toFixed(1), (rush.reduce((sum, r) => sum + r.bonus, 0) / trials).toFixed(2));
    }
}
