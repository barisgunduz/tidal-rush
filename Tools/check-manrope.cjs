// Run after staging. Only the index and HEAD matter for the next commit.
const { execFileSync } = require('node:child_process');

function git(...args) {
    return execFileSync('git', args, { encoding: 'utf8', maxBuffer: 32 * 1024 * 1024 });
}

function sections(text) {
    return text.replace(/\r\n/g, '\n').split(
        /^(?=    m_(?:LigatureSubstitutionRecords:|GlyphPairAdjustmentRecords:|MarkToBaseAdjustmentRecords: \[\])\n)/m
    );
}

function describe(before, after) {
    const a = sections(before);
    const b = sections(after);
    const other = 'Review the full staged font diff.';
    if (a.length !== 4 || b.length !== 4 || a[0] !== b[0] || a[3] !== b[3]) return other;
    if (!b[1].startsWith(a[1]) || !b[2].startsWith(a[2])) return other;

    const ligatures = b[1].slice(a[1].length);
    const pairs = b[2].slice(a[2].length);
    const ligature = /    - m_ComponentGlyphIDs: [0-9a-f]+\n      m_LigatureGlyphID: \d+\n/g;
    const glyph = /        m_GlyphIndex: \d+\n        m_GlyphValueRecord:\n          m_XPlacement: 0\n          m_YPlacement: 0\n          m_XAdvance: -?\d+(?:\.\d+)?\n          m_YAdvance: 0\n/;
    const pair = new RegExp('    - m_FirstAdjustmentRecord:\n' + glyph.source +
        '      m_SecondAdjustmentRecord:\n' + glyph.source + '      m_FeatureLookupFlags: 0\n', 'g');
    if ((!ligatures && !pairs) || ligatures.replace(ligature, '') || pairs.replace(pair, '')) return other;
    return 'Only appended font records detected. Pairs ' + (pairs.match(pair) || []).length +
        ', ligatures ' + (ligatures.match(ligature) || []).length + '.';
}

const paths = ['Regular', 'SemiBold'].map(w => 'Assets/Fonts/Manrope/Manrope-' + w + ' SDF.asset');
const staged = git('diff', '--cached', '--no-renames', '--name-only', '-z', '--', ...paths);
for (const path of staged.split('\0').filter(Boolean)) {
    process.exitCode = 1;
    const status = git('diff', '--cached', '--no-renames', '--name-status', '--', path);
    const message = status.startsWith('M\t')
        ? describe(git('show', 'HEAD:' + path), git('show', ':' + path))
        : 'Review the staged file change.';
    console.error(path + '\n' + message);
}
if (!staged) console.log('No staged Manrope SDF changes.');
